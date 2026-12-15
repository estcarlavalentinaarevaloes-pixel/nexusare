using System.Net.Sockets;
using System.Text;

namespace NEXUS_Red_IP;

public static class NexusClient
{
    public static async Task RunAsync(string ip, int port)
    {
        if (string.IsNullOrWhiteSpace(ip))
        {
            Console.WriteLine("Debes introducir una dirección IP.");
            return;
        }

        using var client = new TcpClient();
        Console.WriteLine($"Conectando con NEXUS A en {ip}:{port}...");
        await client.ConnectAsync(ip, port);
        Console.WriteLine("Conexión TCP establecida.");

        using NetworkStream stream = client.GetStream();
        using var reader = new StreamReader(stream, Encoding.UTF8);
        using var writer = new StreamWriter(stream, new UTF8Encoding(false)) { AutoFlush = true };

        string? greeting = await reader.ReadLineAsync();
        Console.WriteLine($"\n{greeting}");
        Console.WriteLine("Escribe AYUDA para consultar comandos o DESCONECTAR para terminar.");

        while (true)
        {
            Console.Write("\nNEXUS B > ");
            string command = Console.ReadLine() ?? "";

            await writer.WriteLineAsync(command);
            string? response = await reader.ReadLineAsync();

            if (response == null)
            {
                Console.WriteLine("El servidor cerró la conexión.");
                break;
            }

            Console.WriteLine($"\n{response}");

            if (command.Trim().Equals("DESCONECTAR", StringComparison.OrdinalIgnoreCase))
                break;
        }
    }
}
