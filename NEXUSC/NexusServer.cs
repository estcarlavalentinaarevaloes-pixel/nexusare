using System.Net;
using System.Net.Sockets;
using System.Text;

namespace NEXUS;

/// <summary>Representa el servidor TCP que recibe comandos para una misión.</summary>
public class NexusServer
{
    private readonly int puerto;
    private readonly SistemaMision02 sistemaMision;

    public NexusServer(int puerto, SistemaMision02 sistemaMision)
    {
        if (puerto is < 1 or > 65535)
            throw new ArgumentOutOfRangeException(nameof(puerto), "El puerto debe estar entre 1 y 65535.");
        this.puerto = puerto;
        this.sistemaMision = sistemaMision ?? throw new ArgumentNullException(nameof(sistemaMision));
    }

    public async Task RunAsync()
    {
        var listener = new TcpListener(IPAddress.Any, puerto);
        listener.Start();
        Console.WriteLine($"\nNEXUS A está escuchando en el puerto {puerto}.");
        Console.WriteLine("Para una prueba en el mismo equipo, conecta NEXUS B a 127.0.0.1.");
        Console.WriteLine("Para otra computadora, usa la IPv4 de este equipo (ipconfig).");
        Console.WriteLine("Esperando conexión...");

        try
        {
            using TcpClient client = await listener.AcceptTcpClientAsync();
            Console.WriteLine($"Conexión establecida desde {client.Client.RemoteEndPoint}.");

            using NetworkStream stream = client.GetStream();
            using var reader = new StreamReader(stream, Encoding.UTF8);
            using var writer = new StreamWriter(stream, new UTF8Encoding(false)) { AutoFlush = true };
            await writer.WriteLineAsync("IRIS: conexión establecida. Escribe AYUDA para ver comandos.");

            string? line;
            while ((line = await reader.ReadLineAsync()) != null)
            {
                Console.WriteLine($"\nNEXUS B -> {line}");
                if (line.Trim().Equals("DESCONECTAR", StringComparison.OrdinalIgnoreCase))
                {
                    await writer.WriteLineAsync("IRIS: sesión desconectada correctamente.");
                    Console.WriteLine("NEXUS B cerró la sesión.");
                    break;
                }

                string response = sistemaMision.ProcesarComando(line);
                string responseLine = response.Replace("\r", "").Replace("\n", " | ");
                await writer.WriteLineAsync(responseLine);
                Console.WriteLine($"IRIS -> NEXUS B: {responseLine}");
            }
        }
        finally
        {
            listener.Stop();
            Console.WriteLine("Sesión finalizada.");
        }
    }
}
