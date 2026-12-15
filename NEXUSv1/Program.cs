using NEXUS;

Console.OutputEncoding = System.Text.Encoding.UTF8;

bool ejecutando = true;
while (ejecutando)
{
    Console.Clear();
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine("╔════════════════════════════════════════════════════════════╗");
    Console.WriteLine("║                     N E X U S   v1.0                       ║");
    Console.WriteLine("║             SISTEMA DE EXPLORACIÓN DE REALIDADES           ║");
    Console.WriteLine("╠════════════════════════════════════════════════════════════╣");
    Console.ResetColor();
    Console.WriteLine("║ [1] INICIAR NEXUS // MISIÓN 01 — PROTOCOLO DE INMERSIÓN    ║");
    Console.WriteLine("║ [2] INICIAR NEXUS // MISIÓN 02 — RASTRO ANÓMALO           ║");
    Console.WriteLine("║ [3] IRIS // COMUNICACIÓN ENTRE INSTANCIAS TCP/IP          ║");
    Console.WriteLine("║ [4] MAPAS DE REALIDADES                                    ║");
    Console.WriteLine("║ [0] CERRAR SISTEMA                                         ║");
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine("╚════════════════════════════════════════════════════════════╝");
    Console.ResetColor();
    Console.Write("\nSelecciona un módulo: ");

    string? opcion = Console.ReadLine()?.Trim();
    try
    {
        switch (opcion)
        {
            case "1":
                Mision01.Ejecutar();
                break;
            case "2":
                EjecutarMision02Local();
                break;
            case "3":
                await EjecutarComunicacion();
                break;
            case "4":
                SistemaMapas.MostrarMenu();
                break;
            case "0":
                ejecutando = false;
                break;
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

static void EjecutarMision02Local()
{
    var sistema = new SistemaMision02();
    Console.Clear();
    Console.WriteLine("╔══════════════════════════════════════════════════════╗");
    Console.WriteLine("║          NEXUS // MISIÓN 02: RASTRO ANÓMALO         ║");
    Console.WriteLine("╚══════════════════════════════════════════════════════╝");
    Console.WriteLine("IRIS: Inmersión iniciada. Escribe AYUDA para ver comandos.");
    Console.WriteLine("Escribe VOLVER para regresar al menú principal.");

    while (true)
    {
        Console.Write("\nCADETE > ");
        string comando = Console.ReadLine()?.Trim() ?? "";
        if (comando.Equals("VOLVER", StringComparison.OrdinalIgnoreCase))
            break;

        string respuesta = sistema.ProcesarComando(comando);
        Console.WriteLine("\n" + respuesta);

        if (comando.Equals("ABORTAR", StringComparison.OrdinalIgnoreCase))
            break;
    }

    Console.WriteLine("\nPresiona ENTER para continuar.");
    Console.ReadLine();
}

static async Task EjecutarComunicacion()
{
    Console.Clear();
    Console.WriteLine("╔══════════════════════════════════════════════════════╗");
    Console.WriteLine("║             IRIS // ENLACE TCP/IP                   ║");
    Console.WriteLine("╚══════════════════════════════════════════════════════╝");
    Console.WriteLine("[1] Iniciar NEXUS A (servidor)");
    Console.WriteLine("[2] Iniciar NEXUS B (cliente)");
    Console.WriteLine("[0] Volver al menú principal");
    Console.Write("\nSelecciona el modo: ");

    string? opcion = Console.ReadLine()?.Trim();
    if (opcion == "1")
    {
        Console.Write("Puerto de escucha [5050]: ");
        string? textoPuerto = Console.ReadLine();
        int puerto = int.TryParse(textoPuerto, out int p) && p is > 0 and <= 65535 ? p : 5050;
        await NexusServer.RunAsync(puerto);
    }
    else if (opcion == "2")
    {
        Console.Write("IP del NEXUS servidor [127.0.0.1]: ");
        string? ip = Console.ReadLine()?.Trim();
        if (string.IsNullOrWhiteSpace(ip)) ip = "127.0.0.1";
        Console.Write("Puerto [5050]: ");
        string? textoPuerto = Console.ReadLine();
        int puerto = int.TryParse(textoPuerto, out int p) && p is > 0 and <= 65535 ? p : 5050;
        await NexusClient.RunAsync(ip, puerto);
    }
}
