namespace NEXUS;

/// <summary>Tipos de entidades que pueden aparecer durante una expedición.</summary>
public enum TipoEntidad { Robot, Enemigo }

public sealed class Entidad
{
    public string Nombre { get; }
    public TipoEntidad Tipo { get; }
    public int Vida { get; private set; }
    public bool Activa => Vida > 0;

    public Entidad(string nombre, TipoEntidad tipo, int vida)
    {
        if (string.IsNullOrWhiteSpace(nombre)) throw new ArgumentException("La entidad necesita un nombre.");
        if (vida <= 0) throw new ArgumentOutOfRangeException(nameof(vida));
        Nombre = nombre.Trim(); Tipo = tipo; Vida = vida;
    }

    public void RecibirDanio(int danio)
    {
        if (danio <= 0) throw new ArgumentOutOfRangeException(nameof(danio));
        Vida = Math.Max(0, Vida - danio);
    }
}

public sealed class ObjetoInventario
{
    public string Nombre { get; }
    public string Tipo { get; }
    public int Cantidad { get; private set; }
    public int Valor { get; }
    public ObjetoInventario(string nombre, string tipo, int cantidad, int valor)
    {
        if (string.IsNullOrWhiteSpace(nombre) || string.IsNullOrWhiteSpace(tipo)) throw new ArgumentException("Datos del objeto incompletos.");
        if (cantidad <= 0 || valor < 0) throw new ArgumentOutOfRangeException(nameof(cantidad));
        Nombre = nombre; Tipo = tipo; Cantidad = cantidad; Valor = valor;
    }
    public void Agregar(int cantidad) { if (cantidad <= 0) throw new ArgumentOutOfRangeException(nameof(cantidad)); Cantidad += cantidad; }
    public bool Quitar(int cantidad) { if (cantidad <= 0 || Cantidad < cantidad) return false; Cantidad -= cantidad; return true; }
}

/// <summary>Inventario con operaciones controladas de agregar, consultar, utilizar y eliminar.</summary>
public sealed class Inventario
{
    private readonly List<ObjetoInventario> objetos = new();
    public IReadOnlyList<ObjetoInventario> Objetos => objetos.AsReadOnly();
    public void Agregar(string nombre, string tipo, int cantidad, int valor)
    {
        var existente = objetos.FirstOrDefault(o => o.Nombre.Equals(nombre, StringComparison.OrdinalIgnoreCase));
        if (existente is null) objetos.Add(new ObjetoInventario(nombre, tipo, cantidad, valor)); else existente.Agregar(cantidad);
    }
    public ObjetoInventario? Buscar(string nombre) => objetos.FirstOrDefault(o => o.Nombre.Equals(nombre, StringComparison.OrdinalIgnoreCase) && o.Cantidad > 0);
    public bool Consumir(string nombre)
    {
        var objeto = Buscar(nombre);
        if (objeto is null || !objeto.Quitar(1)) return false;
        if (objeto.Cantidad == 0) objetos.Remove(objeto);
        return true;
    }
    public bool Eliminar(string nombre)
    {
        var objeto = Buscar(nombre);
        return objeto is not null && objetos.Remove(objeto);
    }
}

/// <summary>Flujo jugable de la Misión 02: exploración, inventario, encuentros y extracción.</summary>
public sealed class SistemaSupervivencia
{
    private readonly Cadete cadete;
    private readonly Inventario inventario = new();
    private readonly Random azar = new();
    private readonly string[] zonas = { "Base de extracción", "Distrito de ruinas", "Laboratorio sellado", "Zona de anomalía" };
    private readonly HashSet<string> visitadas = new(StringComparer.OrdinalIgnoreCase);
    private string zonaActual = "Base de extracción";
    private Entidad? entidadActual;
    private int vida = 100;
    private bool tieneNucleo;
    private bool encuentroSuperado;
    private bool completada;
    private bool activa = true;
    private bool escudoActivo;
    private int experiencia;

    public SistemaSupervivencia(Cadete cadete)
    {
        this.cadete = cadete ?? throw new ArgumentNullException(nameof(cadete));
        inventario.Agregar("Célula de energía", "energia", 1, 25);
        inventario.Agregar("Analizador", "analizador", 1, 0);
        inventario.Agregar("Módulo de ataque", "ataque", 2, 35);
        inventario.Agregar("Escudo", "escudo", 1, 0);
        visitadas.Add(zonaActual);
    }

    public string Procesar(string entrada)
    {
        string[] partes = (entrada ?? "").Trim().Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
        if (partes.Length == 0) return "Escribe AYUDA para consultar los comandos.";
        string comando = partes[0].ToUpperInvariant();
        string argumento = partes.Length > 1 ? partes[1].Trim() : "";
        if (!activa && comando != "ESTADO") return "La misión está cerrada. Regresa al menú principal.";
        if (completada) return comando == "ESTADO" ? Estado() : "La misión ya fue completada. No hay más operaciones.";
        return comando switch
        {
            "AYUDA" => "EXPLORAR | MOVER [1-4] | INVENTARIO | USAR [objeto] | ELIMINAR [objeto] | ANALIZAR | ATACAR | ESCAPAR | ESTADO | EXTRAER | VOLVER",
            "EXPLORAR" => Explorar(),
            "MOVER" => Mover(argumento),
            "INVENTARIO" => MostrarInventario(),
            "USAR" => Usar(argumento),
            "ELIMINAR" => Eliminar(argumento),
            "ANALIZAR" => Analizar(),
            "ATACAR" => Atacar(),
            "ESCAPAR" => Escapar(),
            "ESTADO" => Estado(),
            "EXTRAER" => Extraer(),
            "VOLVER" => "SALIR_MENU",
            _ => "Comando no válido. Escribe AYUDA."
        };
    }

    private string Explorar()
    {
        if (entidadActual?.Activa == true) return "Hay una entidad activa. Primero debes analizarla, atacarla o escapar.";
        if (!cadete.IntentarConsumirEnergia(5)) return "Energía insuficiente. Usa una Célula de energía.";
        visitadas.Add(zonaActual);
        int evento = azar.Next(100);
        if (zonaActual == "Zona de anomalía" && !tieneNucleo && evento < 55)
        {
            tieneNucleo = true; inventario.Agregar("Núcleo energético", "objetivo", 1, 0);
            return "⚡ ANOMALÍA DETECTADA. Has recuperado el NÚCLEO ENERGÉTICO. Objetivo actualizado.";
        }
        if (evento < 28)
        {
            string[] nombres = { "Célula de energía", "Escudo", "Módulo de ataque", "Analizador" };
            string nombre = nombres[azar.Next(nombres.Length)];
            string tipo = nombre.Contains("energía") ? "energia" : nombre.Contains("Escudo") ? "escudo" : nombre.Contains("ataque") ? "ataque" : "analizador";
            inventario.Agregar(nombre, tipo, 1, tipo == "energia" ? 25 : tipo == "ataque" ? 35 : 0);
            return $"🎁 OBJETO ENCONTRADO: {nombre}. Añadido al inventario.";
        }
        if (evento < 53)
        {
            entidadActual = new Entidad(zonaActual == "Laboratorio sellado" ? "Robot centinela" : "Infectado errante", zonaActual == "Laboratorio sellado" ? TipoEntidad.Robot : TipoEntidad.Enemigo, 60);
            if (entidadActual.Tipo == TipoEntidad.Robot)
            {
                RecibirDanio(8);
                return $"🤖 ROBOT DETECTADO: {entidadActual.Nombre}. Su sistema defensivo se activa y causa 8 puntos de daño. Usa ANALIZAR para desactivarlo o ESCAPAR.";
            }
            return $"👾 ENEMIGO DETECTADO: {entidadActual.Nombre}. Se inicia un encuentro hostil. Usa ANALIZAR, ATACAR o ESCAPAR.";
        }
        if (evento < 68) { cadete.ModificarEstabilidad(-8); return "🚨 SISTEMA DAÑADO: interferencia detectada. Estabilidad -8."; }
        if (evento < 82) { cadete.ModificarEstabilidad(4); return "📡 INFORMACIÓN RECUPERADA: ruta de extracción confirmada. Estabilidad +4."; }
        if (evento < 92) { cadete.DrenarEnergia(12); return $"⚡ PÉRDIDA DE ENERGÍA: una descarga drena 12 unidades. Energía: {cadete.Energia}/100."; }
        return "IRIS: sector explorado. No se encontraron elementos relevantes.";
    }

    private string Mover(string argumento)
    {
        if (entidadActual?.Activa == true) return "No puedes desplazarte mientras una entidad te bloquea.";
        if (!int.TryParse(argumento, out int n) || n < 1 || n > zonas.Length) return "Zona inválida. Usa MOVER 1, 2, 3 o 4.";
        if (n == 1 && zonaActual != "Base de extracción" && !tieneNucleo) { zonaActual = zonas[0]; visitadas.Add(zonaActual); return "Regreso a la base. Aún debes recuperar el núcleo antes de completar la misión."; }
        zonaActual = zonas[n - 1]; visitadas.Add(zonaActual);
        return $"Traslado completado: {zonaActual}. Usa EXPLORAR para investigar el sector.";
    }

    private string Analizar()
    {
        if (entidadActual?.Activa == true)
        {
            if (inventario.Buscar("Analizador") is null) return "No tienes un Analizador. Busca uno explorando.";
            if (entidadActual.Tipo == TipoEntidad.Robot) { entidadActual.RecibirDanio(60); encuentroSuperado = true; return "ANÁLISIS COMPLETADO: robot desactivado. El sistema defensivo ha sido neutralizado."; }
            return $"ANÁLISIS: {entidadActual.Nombre}, entidad hostil con {entidadActual.Vida} puntos de resistencia. Puedes atacar o escapar.";
        }
        if (zonaActual != "Zona de anomalía") return "No hay anomalías en esta zona.";
        return tieneNucleo ? "El núcleo energético está asegurado." : "ANOMALÍA DETECTADA: sigue explorando esta zona para localizar el núcleo.";
    }

    private string Atacar()
    {
        if (entidadActual?.Activa != true || entidadActual.Tipo != TipoEntidad.Enemigo) return "No existe un enemigo activo al que puedas atacar.";
        if (!inventario.Consumir("Módulo de ataque")) return "No tienes módulos de ataque disponibles.";
        entidadActual.RecibirDanio(35);
        if (!entidadActual.Activa) { encuentroSuperado = true; experiencia += 25; return "ENEMIGO ELIMINADO. +25 XP. El sector vuelve a estar despejado."; }
        RecibirDanio(10);
        return $"Impacto confirmado. Resistencia enemiga: {entidadActual.Vida}. La entidad contraataca. Vida: {vida}/100.";
    }

    private string Escapar()
    {
        if (entidadActual?.Activa != true) return "No hay ninguna entidad de la que escapar.";
        entidadActual = null; encuentroSuperado = true; zonaActual = "Distrito de ruinas";
        return "Retirada táctica completada. Has escapado al Distrito de ruinas.";
    }

    private string Usar(string nombre)
    {
        if (string.IsNullOrWhiteSpace(nombre)) return "Indica el objeto. Ejemplo: USAR Célula de energía";
        var objeto = nombre.ToLowerInvariant();
        if (inventario.Buscar(nombre) is null) return "Objeto inexistente o no disponible en el inventario.";
        if (objeto.Contains("analizador")) return "Analizador calibrado. Puedes usar ANALIZAR durante la misión; no se consume.";
        if (objeto.Contains("módulo")) return "Los módulos de ataque se consumen automáticamente al ejecutar ATACAR.";
        if (objeto.Contains("núcleo")) return "El núcleo es un objetivo de misión y no puede eliminarse mediante USAR.";
        if (!inventario.Consumir(nombre)) return "No fue posible utilizar el objeto.";
        if (objeto.Contains("célula")) { cadete.RecuperarEnergia(25); return $"Célula utilizada. Energía del traje: {cadete.Energia}/100."; }
        if (objeto.Contains("escudo")) { escudoActivo = true; return "Escudo activado. Bloqueará el siguiente daño recibido."; }
        return "Objeto utilizado.";
    }

    private string Eliminar(string nombre) => string.IsNullOrWhiteSpace(nombre) ? "Indica el nombre del objeto que deseas eliminar." : inventario.Eliminar(nombre) ? $"{nombre} eliminado del inventario." : "No posees ese objeto.";
    private string MostrarInventario() => inventario.Objetos.Count == 0 ? "Inventario vacío." : "INVENTARIO:\n" + string.Join("\n", inventario.Objetos.Select(o => $"- {o.Nombre} x{o.Cantidad}"));

    private void RecibirDanio(int cantidad)
    {
        if (escudoActivo) { escudoActivo = false; return; }
        vida = Math.Max(0, vida - cantidad);
        if (vida == 0) activa = false;
    }

    private string Extraer()
    {
        if (zonaActual != "Base de extracción") return "No estás en el punto de extracción. Usa MOVER 1.";
        if (!tieneNucleo) return "Misión incompleta: debes recuperar el núcleo energético en la Zona de anomalía.";
        if (vida <= 0) return "No puedes completar la extracción sin vida.";
        if (!encuentroSuperado) return "Objetivo pendiente: debes sobrevivir al encuentro con una entidad. Explora y resuelve el encuentro.";
        completada = true; activa = false; experiencia += 100;
        inventario.Agregar("Módulo desconocido", "recompensa", 1, 0);
        return "🟢 MISIÓN COMPLETADA: extracción confirmada. +100 XP | +1 Módulo desconocido. Has regresado con vida.";
    }

    private string Estado() => $"CADETE: {cadete.Nombre}\nZONA: {zonaActual}\nVIDA: {vida}/100 | ENERGÍA: {cadete.Energia}/100 | ESTABILIDAD: {cadete.Estabilidad}/100\nNÚCLEO: {(tieneNucleo ? "RECUPERADO" : "PENDIENTE")} | ZONAS VISITADAS: {visitadas.Count}/4\nXP: {experiencia} | MISIÓN: {(completada ? "COMPLETADA" : activa ? "EN CURSO" : "FALLIDA/CERRADA")}";
}
