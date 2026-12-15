namespace Mision01Nexus;

public class SistemaNexus
{
    private Cadete? cadete;
    private bool sesionActiva;
    private readonly Random aleatorio = new Random();

    // Evento opcional: IRIS notifica al sistema cuando detecta una anomalía.
    public event Action<string>? AlertaIris;

    public void Iniciar()
    {
        MostrarBienvenida();
        RegistrarCadete();

        if (!AutorizarInmersion())
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("\n[NEXUS] INMERSIÓN RECHAZADA.");
            Console.ResetColor();
            Console.WriteLine("[IRIS] Corrige las condiciones requeridas antes de intentarlo nuevamente.");
            Pausa();
            return;
        }

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("\n[NEXUS] INMERSIÓN AUTORIZADA.");
        Console.ResetColor();
        Console.WriteLine($"[IRIS] Bienvenida, {cadete!.Nombre}. La sesión de entrenamiento está lista.");
        AlertaIris += MostrarAlerta;
        sesionActiva = true;
        EjecutarMenu();
        AlertaIris -= MostrarAlerta;
    }

    private void MostrarBienvenida()
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("====================================================");
        Console.WriteLine("                  N E X U S");
        Console.WriteLine("             PROTOCOLO DE INMERSIÓN");
        Console.WriteLine("                    AÑO 2297");
        Console.WriteLine("====================================================");
        Console.ResetColor();
        Console.WriteLine("IRIS: Inteligencia de supervisión en línea.");
        Console.WriteLine("Cadete, complete su registro para iniciar la simulación.\n");
    }

    private void RegistrarCadete()
    {
        string nombre = LeerTexto("Nombre del cadete: ");
        int edad = LeerEntero("Edad: ", 1, 100);

        Console.WriteLine("\nREALIDADES DISPONIBLES:");
        Console.WriteLine("1. Ciudad en Ruinas");
        Console.WriteLine("2. Laboratorio Sellado");
        Console.WriteLine("3. Cementerio Olvidado");
        int opcionRealidad = LeerEntero("Seleccione su realidad asignada (1-3): ", 1, 3);

        string realidad = opcionRealidad switch
        {
            1 => "Ciudad en Ruinas",
            2 => "Laboratorio Sellado",
            _ => "Cementerio Olvidado"
        };

        int energia = LeerEntero("Nivel de energía (0-100): ", 0, 100);
        int estabilidad = LeerEntero("Estabilidad de conexión (0-100): ", 0, 100);

        cadete = new Cadete(nombre, edad, realidad, energia, estabilidad);
    }

    private bool AutorizarInmersion()
    {
        Console.WriteLine("\n[IRIS] Verificando credenciales y parámetros...");
        bool edadValida = cadete!.Edad >= 16;
        bool energiaValida = cadete.Energia >= 30;
        bool estabilidadValida = cadete.Estabilidad >= 60;

        Console.WriteLine($"Edad mínima (16): {(edadValida ? "APROBADA" : "RECHAZADA")}");
        Console.WriteLine($"Energía mínima (30): {(energiaValida ? "APROBADA" : "RECHAZADA")}");
        Console.WriteLine($"Estabilidad mínima (60): {(estabilidadValida ? "APROBADA" : "RECHAZADA")}");

        return edadValida && energiaValida && estabilidadValida;
    }

    private void EjecutarMenu()
    {
        while (sesionActiva)
        {
            MostrarMenu();
            string? opcion = Console.ReadLine();

            switch (opcion)
            {
                case "1":
                    ExplorarRealidad();
                    break;
                case "2":
                    AnalizarAnomalia();
                    break;
                case "3":
                    ConsultarEstado();
                    break;
                case "4":
                    RecuperarEnergia();
                    break;
                case "5":
                    Desconectar();
                    break;
                default:
                    Console.WriteLine("[NEXUS] Operación inválida. Seleccione una opción del 1 al 5.");
                    break;
            }

            VerificarCondicionCritica();
            if (sesionActiva)
                Console.WriteLine("\nPresione ENTER para continuar...");
            if (sesionActiva)
                Console.ReadLine();
        }
    }

    private void MostrarMenu()
    {
        Console.WriteLine("\n====================================================");
        Console.WriteLine("               NEXUS TRAINING SYSTEM");
        Console.WriteLine("====================================================");
        Console.WriteLine($"EXPLORADOR:  {cadete!.Nombre}");
        Console.WriteLine($"REALIDAD:    {cadete.RealidadAsignada}");
        Console.WriteLine($"ENERGÍA:     {cadete.Energia}/100");
        Console.WriteLine($"ESTABILIDAD: {cadete.Estabilidad}/100");
        Console.WriteLine("----------------------------------------------------");
        Console.WriteLine("1. Explorar realidad");
        Console.WriteLine("2. Analizar anomalía");
        Console.WriteLine("3. Consultar estado");
        Console.WriteLine("4. Recuperar energía");
        Console.WriteLine("5. Intentar desconexión");
        Console.WriteLine("----------------------------------------------------");
        Console.Write("Seleccione una operación: ");
    }

    private void ExplorarRealidad()
    {
        if (cadete!.Energia < 15)
        {
            Console.WriteLine("[NEXUS] Energía insuficiente. Se necesitan 15 unidades para explorar.");
            return;
        }

        cadete.Energia -= 15;
        int perdidaEstabilidad = aleatorio.Next(5, 13);
        cadete.Estabilidad = Math.Max(0, cadete.Estabilidad - perdidaEstabilidad);

        Console.WriteLine($"[NEXUS] Exploración completada en {cadete.RealidadAsignada}.");
        Console.WriteLine($"Se consumieron 15 unidades de energía y {perdidaEstabilidad}% de estabilidad.");
        if (cadete.Estabilidad <= 30)
            AlertaIris?.Invoke("ANOMALÍA IRIS: la estabilidad de la realidad es inferior o igual al 30%.");
    }

    private void AnalizarAnomalia()
    {
        if (cadete!.Energia < 10)
        {
            Console.WriteLine("[NEXUS] Energía insuficiente. Se necesitan 10 unidades para analizar.");
            return;
        }

        cadete.Energia -= 10;
        Console.WriteLine("[IRIS] Análisis completado. Se ha detectado una señal desconocida.");
        Console.WriteLine("Fragmento recuperado: «La anomalía no pertenece a esta realidad».");

        if (cadete.Estabilidad <= 50)
        {
            cadete.Estabilidad = Math.Max(0, cadete.Estabilidad - 5);
            Console.WriteLine("[IRIS] El análisis provocó una interferencia adicional de 5 puntos.");
        }
        else
        {
            Console.WriteLine("[IRIS] No se detectaron alteraciones adicionales en la conexión.");
        }
    }

    private void ConsultarEstado()
    {
        Console.WriteLine("\n--------------- ESTADO DEL CADETE ---------------");
        Console.WriteLine($"Nombre: {cadete!.Nombre}");
        Console.WriteLine($"Edad: {cadete.Edad}");
        Console.WriteLine($"Realidad asignada: {cadete.RealidadAsignada}");
        Console.WriteLine($"Energía: {cadete.Energia}/100");
        Console.WriteLine($"Estabilidad: {cadete.Estabilidad}/100");
        Console.WriteLine("-------------------------------------------------");
    }

    private void RecuperarEnergia()
    {
        if (cadete!.Energia == 100)
        {
            Console.WriteLine("[NEXUS] La energía ya se encuentra al máximo.");
            return;
        }

        int energiaAnterior = cadete.Energia;
        cadete.Energia = Math.Min(100, cadete.Energia + 25);
        cadete.Estabilidad = Math.Max(0, cadete.Estabilidad - 3);

        Console.WriteLine($"[NEXUS] Recuperación completada: +{cadete.Energia - energiaAnterior} de energía.");
        Console.WriteLine("[IRIS] La recarga genera una pequeña interferencia: -3 de estabilidad.");
    }

    private void Desconectar()
    {
        Console.Write("¿Confirma la desconexión? (S/N): ");
        string? confirmacion = Console.ReadLine();

        if (string.Equals(confirmacion, "S", StringComparison.OrdinalIgnoreCase))
        {
            sesionActiva = false;
            Console.WriteLine("[NEXUS] Desconectando...");
            Console.WriteLine("[IRIS] Sesión finalizada correctamente. Gracias, explorador.");
        }
        else
        {
            Console.WriteLine("[NEXUS] Desconexión cancelada. La sesión continúa.");
        }
    }

    private void VerificarCondicionCritica()
    {
        if (!sesionActiva)
            return;

        if (cadete!.Estabilidad <= 10)
        {
            AlertaIris?.Invoke("EMERGENCIA: estabilidad igual o inferior al 10%. Se ejecutará la desconexión de seguridad.");
            sesionActiva = false;
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("[NEXUS] SESIÓN INTERRUMPIDA POR SEGURIDAD.");
            Console.ResetColor();
        }
        else if (cadete.Energia <= 10 && cadete.Estabilidad <= 30)
        {
            AlertaIris?.Invoke("RIESGO CRÍTICO: energía y estabilidad están en niveles bajos simultáneamente.");
        }
    }

    private void MostrarAlerta(string mensaje)
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("\n====================================================");
        Console.WriteLine("             ALERTA DE INTERFERENCIA IRIS");
        Console.WriteLine("====================================================");
        Console.WriteLine(mensaje);
        Console.WriteLine("IRIS recomienda recuperar energía o desconectarse.");
        Console.WriteLine("====================================================");
        Console.ResetColor();
    }

    private static string LeerTexto(string mensaje)
    {
        while (true)
        {
            Console.Write(mensaje);
            string? texto = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(texto))
                return texto.Trim();

            Console.WriteLine("[NEXUS] El nombre no puede estar vacío.");
        }
    }

    private static int LeerEntero(string mensaje, int minimo, int maximo)
    {
        while (true)
        {
            Console.Write(mensaje);
            string? entrada = Console.ReadLine();

            if (int.TryParse(entrada, out int valor) && valor >= minimo && valor <= maximo)
                return valor;

            Console.WriteLine($"[NEXUS] Dato inválido. Ingrese un número entre {minimo} y {maximo}.");
        }
    }

    private static void Pausa()
    {
        Console.WriteLine("\nPresione ENTER para finalizar...");
        Console.ReadLine();
    }
}
