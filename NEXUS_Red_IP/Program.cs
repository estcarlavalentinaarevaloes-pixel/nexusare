using NEXUS_Red_IP;

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.WriteLine("==============================================");
Console.WriteLine(" NEXUS — MISIÓN 02: RASTRO ANÓMALO");
Console.WriteLine(" MÓDULO DE COMUNICACIÓN POR RED TCP/IP");
Console.WriteLine("==============================================");
Console.WriteLine("1. Iniciar NEXUS A (servidor)");
Console.WriteLine("2. Iniciar NEXUS B (cliente)");
Console.Write("Selecciona el modo: ");

string? option = Console.ReadLine()?.Trim();

try
{
    if (option == "1")
    {
        Console.Write("Puerto de escucha [5050]: ");
        string? portText = Console.ReadLine();
        int port = int.TryParse(portText, out int parsedPort) && parsedPort is > 0 and <= 65535
            ? parsedPort : 5050;

        await NexusServer.RunAsync(port);
    }
    else if (option == "2")
    {
        Console.Write("Dirección IP de NEXUS A (ej. 127.0.0.1): ");
        string? ip = Console.ReadLine()?.Trim();
        Console.Write("Puerto [5050]: ");
        string? portText = Console.ReadLine();
        int port = int.TryParse(portText, out int parsedPort) && parsedPort is > 0 and <= 65535
            ? parsedPort : 5050;

        await NexusClient.RunAsync(ip ?? "", port);
    }
    else
    {
        Console.WriteLine("Opción no válida.");
    }
}
catch (Exception ex)
{
    Console.WriteLine($"Error de comunicación: {ex.Message}");
}

Console.WriteLine("\nPrograma finalizado. Presiona ENTER para cerrar.");
Console.ReadLine();
