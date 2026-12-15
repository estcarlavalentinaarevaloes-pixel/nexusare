using System.Net.Sockets;
using System.Text;

namespace NEXUS;

/// <summary>Representa al cliente TCP que envía comandos al servidor NEXUS.</summary>
public class NexusClient
{
    private readonly string ip;
    private readonly int puerto;

    public NexusClient(string ip, int puerto)
    {
        if (string.IsNullOrWhiteSpace(ip))
            throw new ArgumentException("Debes introducir una dirección IP o nombre de host.", nameof(ip));
        if (puerto is < 1 or > 65535)
            throw new ArgumentOutOfRangeException(nameof(puerto), "El puerto debe estar entre 1 y 65535.");

        this.ip = ip.Trim();
        this.puerto = puerto;
    }

    public async Task RunAsync()
    {
        using var client = new TcpClient();
        Console.WriteLine($"Conectando con NEXUS A en {ip}:{puerto}...");
        await client.ConnectAsync(ip, puerto);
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
            string command = Console.ReadLine() ?? "DESCONECTAR";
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
