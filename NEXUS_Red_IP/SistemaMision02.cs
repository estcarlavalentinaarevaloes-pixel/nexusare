namespace NEXUS_Red_IP;

public class SistemaMision02
{
    private readonly Cadete cadete = new();
    private readonly List<RegistroEscaneo> registros = new();
    private readonly string[] sectores =
    {
        "Distrito de Ruinas",
        "Laboratorio Sellado",
        "Cementerio Olvidado"
    };
    private bool misionCompletada;
    private bool inmersionActiva = true;

    public string ProcesarComando(string comando)
    {
        string cmd = comando.Trim().ToUpperInvariant();

        if (!inmersionActiva && cmd != "ESTADO")
            return "La inmersión está cerrada. No se aceptan más operaciones.";

        switch (cmd)
        {
            case "AYUDA":
                return "Comandos disponibles: ESCANEAR, REGISTROS, ANALIZAR, RECUPERAR, ESTADO, DESCONECTAR.";
            case "ESCANEAR":
                return Escanear();
            case "REGISTROS":
                return registros.Count == 0
                    ? "IRIS: todavía no existen registros de escaneo."
                    : "REGISTROS:\n" + string.Join("\n", registros);
            case "ANALIZAR":
                return Analizar();
            case "RECUPERAR":
                return Recuperar();
            case "ESTADO":
                return cadete.ObtenerEstado() +
                       $"\nSectores escaneados: {registros.Count}/3" +
                       $"\nMisión: {(misionCompletada ? "COMPLETADA" : "EN CURSO")}";
            case "ABORTAR":
                inmersionActiva = false;
                return "IRIS: inmersión abortada por solicitud del cadete.";
            default:
                return "Comando no reconocido. Escribe AYUDA para consultar las operaciones.";
        }
    }

    private string Escanear()
    {
        if (registros.Count >= sectores.Length)
            return "IRIS: los tres sectores ya fueron escaneados.";
        if (cadete.Energia < 12)
            return "IRIS: energía insuficiente. Ejecuta RECUPERAR.";

        string sector = sectores[registros.Count];
        cadete.Energia -= 12;
        cadete.Estabilidad = Math.Max(0, cadete.Estabilidad - 4);

        var registro = new RegistroEscaneo
        {
            Numero = registros.Count + 1,
            Sector = sector,
            Lectura = registros.Count == 1
                ? "Interferencia electromagnética leve."
                : registros.Count == 2
                    ? "Señal irregular detectada en los equipos."
                    : "Patrón energético desconocido; posible anomalía."
        };
        registros.Add(registro);

        return $"IRIS: escaneo completado en {sector}.\n{registro.Lectura}\n" +
               $"Energía restante: {cadete.Energia}. Estabilidad: {cadete.Estabilidad}.";
    }

    private string Analizar()
    {
        if (registros.Count < 3)
            return $"IRIS: análisis bloqueado. Se requieren 3 escaneos; llevas {registros.Count}.";
        if (misionCompletada)
            return "IRIS: la anomalía ya fue aislada y reportada.";
        if (cadete.Energia < 10)
            return "IRIS: energía insuficiente para analizar la anomalía. Ejecuta RECUPERAR.";

        cadete.Energia -= 10;
        misionCompletada = true;
        cadete.Estabilidad = Math.Min(100, cadete.Estabilidad + 8);
        return "IRIS: anomalía identificada. Protocolo recomendado: AISLAR Y REPORTAR.\n" +
               "Señal aislada correctamente. Informe transmitido a IRIS.\nMISIÓN 02 COMPLETADA.";
    }

    private string Recuperar()
    {
        if (cadete.Energia >= 100)
            return "IRIS: la energía ya se encuentra al máximo.";
        cadete.Energia = Math.Min(100, cadete.Energia + 20);
        cadete.Estabilidad = Math.Max(0, cadete.Estabilidad - 3);
        return $"Recuperación completada. Energía: {cadete.Energia}/100. " +
               $"Estabilidad: {cadete.Estabilidad}/100.";
    }
}
