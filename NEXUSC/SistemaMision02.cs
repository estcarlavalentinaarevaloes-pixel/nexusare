namespace NEXUS;

/// <summary>Coordina la misión y trabaja sobre el Cadete recibido por constructor.</summary>
public class SistemaMision02
{
    private readonly Cadete cadete;
    private readonly List<RegistroEscaneo> registros = new();
    private readonly string[] sectores =
    {
        "Distrito de Ruinas",
        "Laboratorio Sellado",
        "Cementerio Olvidado"
    };
    private bool misionCompletada;
    private bool inmersionActiva = true;

    public Cadete CadeteActual => cadete;
    public IReadOnlyList<RegistroEscaneo> Registros => registros.AsReadOnly();
    public bool MisionCompletada => misionCompletada;
    public bool InmersionActiva => inmersionActiva;

    public SistemaMision02(Cadete cadete)
    {
        this.cadete = cadete ?? throw new ArgumentNullException(nameof(cadete));
    }

    public string ProcesarComando(string comando)
    {
        string cmd = (comando ?? "").Trim().ToUpperInvariant();
        if (string.IsNullOrWhiteSpace(cmd))
            return "IRIS: escribe un comando. Usa AYUDA para consultar las operaciones.";

        if (!inmersionActiva && cmd != "ESTADO")
            return "La inmersión está cerrada. No se aceptan más operaciones.";

        return cmd switch
        {
            "AYUDA" => "Comandos disponibles: ESCANEAR, REGISTROS, ANALIZAR, RECUPERAR, ESTADO, ABORTAR.",
            "ESCANEAR" => Escanear(),
            "REGISTROS" => registros.Count == 0
                ? "IRIS: todavía no existen registros de escaneo."
                : "REGISTROS:\n" + string.Join("\n", registros),
            "ANALIZAR" => Analizar(),
            "RECUPERAR" => Recuperar(),
            "ESTADO" => ObtenerEstadoMision(),
            "ABORTAR" => Abortar(),
            _ => "Comando no reconocido. Escribe AYUDA para consultar las operaciones."
        };
    }

    private string Escanear()
    {
        if (registros.Count >= sectores.Length)
            return "IRIS: los tres sectores ya fueron escaneados.";
        if (!cadete.IntentarConsumirEnergia(12))
            return "IRIS: energía insuficiente. Ejecuta RECUPERAR.";

        string sector = sectores[registros.Count];
        cadete.ModificarEstabilidad(-4);
        string lectura = registros.Count switch
        {
            0 => "Interferencia electromagnética leve.",
            1 => "Señal irregular detectada en los equipos.",
            _ => "Patrón energético desconocido; posible anomalía."
        };

        RegistroEscaneo registro = new(registros.Count + 1, sector, lectura);
        registros.Add(registro);
        return $"IRIS: escaneo completado en {sector}.\n{registro.Lectura}\n" +
               $"Energía restante: {cadete.Energia}. Estabilidad: {cadete.Estabilidad}.";
    }

    private string Analizar()
    {
        if (registros.Count < sectores.Length)
            return $"IRIS: análisis bloqueado. Se requieren 3 escaneos; llevas {registros.Count}.";
        if (misionCompletada)
            return "IRIS: la anomalía ya fue aislada y reportada.";
        if (!cadete.IntentarConsumirEnergia(10))
            return "IRIS: energía insuficiente para analizar la anomalía. Ejecuta RECUPERAR.";

        misionCompletada = true;
        cadete.ModificarEstabilidad(8);
        return "IRIS: anomalía identificada. Protocolo recomendado: AISLAR Y REPORTAR.\n" +
               "Señal aislada correctamente. Informe transmitido a IRIS.\nMISIÓN 02 COMPLETADA.";
    }

    private string Recuperar()
    {
        if (cadete.Energia >= 100)
            return "IRIS: la energía ya se encuentra al máximo.";
        cadete.RecuperarEnergia(20);
        cadete.ModificarEstabilidad(-3);
        return $"Recuperación completada. Energía: {cadete.Energia}/100. " +
               $"Estabilidad: {cadete.Estabilidad}/100.";
    }

    private string ObtenerEstadoMision() => cadete.ObtenerEstado() +
        $"\nSectores escaneados: {registros.Count}/{sectores.Length}" +
        $"\nMisión: {(misionCompletada ? "COMPLETADA" : "EN CURSO")}";

    private string Abortar()
    {
        inmersionActiva = false;
        return "IRIS: inmersión abortada por solicitud del cadete.";
    }
}
