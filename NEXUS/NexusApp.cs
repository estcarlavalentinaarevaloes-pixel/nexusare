namespace NEXUS;

/// <summary>Clase principal de aplicación: coordina el menú y los módulos de NEXUS.</summary>
public class NexusApp
{
    private readonly Mision01 mision01 = new();
    private readonly SistemaMapas sistemaMapas = new();
    private readonly ProtocoloExpedicion protocoloExpedicion = new();
    private bool ejecutando = true;

    public async Task EjecutarAsync()
    {
        while (ejecutando)
        {
            MostrarMenu();
            string opcion = Console.ReadLine()?.Trim() ?? "";
            try
            {
                switch (opcion)
                {
                    case "1": mision01.Ejecutar(); break;
                    case "2": EjecutarMision02Local(); break;
                    case "3": await EjecutarComunicacionAsync(); break;
                    case "4": sistemaMapas.MostrarMenu(); break;
                    case "5": protocoloExpedicion.Ejecutar(); break;
                    case "0": ejecutando = false; break;
                    default:
                        Console.WriteLine("Opción no válida. Presiona una tecla para continuar.");
                        Console.ReadKey(true);
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"\nIRIS // ERROR: {ex.Message}");
                Console.ResetColor();
                Console.WriteLine("Presiona ENTER para regresar al menú principal.");
                Console.ReadLine();
            }
        }

        Console.Clear();
        Console.WriteLine("IRIS: Sesión NEXUS cerrada de forma controlada.");
        Console.WriteLine("Gracias por explorar las realidades.");
    }

    private static void MostrarMenu()
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("╔════════════════════════════════════════════════════════════╗");
        Console.WriteLine("║                     N E X U S   v2.0                       ║");
        Console.WriteLine("║             SISTEMA DE EXPLORACIÓN DE REALIDADES           ║");
        Console.WriteLine("╠════════════════════════════════════════════════════════════╣");
        Console.ResetColor();
        Console.WriteLine("║ [1] INICIAR NEXUS // MISIÓN 01 — PROTOCOLO DE INMERSIÓN    ║");
        Console.WriteLine("║ [2] INICIAR NEXUS // MISIÓN 02 — LA ANOMALÍA PERDIDA     ║");
        Console.WriteLine("║ [3] IRIS // COMUNICACIÓN ENTRE INSTANCIAS TCP/IP          ║");
        Console.WriteLine("║ [4] MAPAS DE REALIDADES                                    ║");
        Console.WriteLine("║ [5] IRIS // PROTOCOLO DE EXPEDICIÓN DOBLE                  ║");
        Console.WriteLine("║ [0] CERRAR SISTEMA                                         ║");
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("╚════════════════════════════════════════════════════════════╝");
        Console.ResetColor();
        Console.Write("\nSelecciona un módulo: ");
    }

    private void EjecutarMision02Local()
    {
        // Reutiliza el cadete registrado en Misión 01; si se entra directamente, crea uno nuevo.
        Cadete cadete = mision01.CadeteRegistrado ?? new Cadete();
        SistemaSupervivencia sistema = new(cadete);
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("╔══════════════════════════════════════════════════════╗");
        Console.WriteLine("║       NEXUS // MISIÓN 02: LA ANOMALÍA PERDIDA       ║");
        Console.WriteLine("╚══════════════════════════════════════════════════════╝");
        Console.ResetColor();
        Console.WriteLine($"AÑO 2297 // Cadete: {cadete.Nombre}");
        Console.WriteLine("IRIS: Recupera el núcleo energético, sobrevive a una entidad y regresa a extracción.");
        Console.WriteLine("Escribe AYUDA para consultar comandos o VOLVER para salir al menú.\n");
        Console.WriteLine("ZONAS: 1 Base | 2 Ruinas | 3 Laboratorio | 4 Anomalía");

        while (true)
        {
            Console.Write("\nCADETE > ");
            string comando = Console.ReadLine()?.Trim() ?? "";
            if (comando.Equals("VOLVER", StringComparison.OrdinalIgnoreCase)) break;
            string respuesta = sistema.Procesar(comando);
            if (respuesta == "SALIR_MENU") break;
            Console.WriteLine("\n" + respuesta);
            if (respuesta.Contains("MISIÓN COMPLETADA", StringComparison.OrdinalIgnoreCase) || respuesta.Contains("cerrada", StringComparison.OrdinalIgnoreCase)) break;
        }
        Console.WriteLine("\nPresiona ENTER para regresar al menú principal.");
        Console.ReadLine();
    }

    private static async Task EjecutarComunicacionAsync()
    {
        Console.Clear();
        Console.WriteLine("╔══════════════════════════════════════════════════════╗");
        Console.WriteLine("║             IRIS // ENLACE TCP/IP                   ║");
        Console.WriteLine("╚══════════════════════════════════════════════════════╝");
        Console.WriteLine("[1] Iniciar NEXUS A (servidor)");
        Console.WriteLine("[2] Iniciar NEXUS B (cliente)");
        Console.WriteLine("[0] Volver al menú principal");
        Console.Write("\nSelecciona el modo: ");

        string opcion = Console.ReadLine()?.Trim() ?? "";
        if (opcion == "1")
        {
            int puerto = LeerPuerto();
            Cadete cadeteServidor = new("Cadete remoto", 21, "Laboratorio Sellado");
            SistemaMision02 misionRemota = new(cadeteServidor);
            NexusServer servidor = new(puerto, misionRemota);
            await servidor.RunAsync();
        }
        else if (opcion == "2")
        {
            Console.Write("IP del NEXUS servidor [127.0.0.1]: ");
            string ip = Console.ReadLine()?.Trim() ?? "";
            if (string.IsNullOrWhiteSpace(ip)) ip = "127.0.0.1";
            int puerto = LeerPuerto();
            NexusClient cliente = new(ip, puerto);
            await cliente.RunAsync();
        }
    }

    private static int LeerPuerto()
    {
        Console.Write("Puerto [5050]: ");
        string texto = Console.ReadLine() ?? "";
        return int.TryParse(texto, out int puerto) && puerto is > 0 and <= 65535 ? puerto : 5050;
    }
}
