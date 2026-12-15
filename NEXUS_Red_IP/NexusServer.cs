using System.Net;
using System.Net.Sockets;
using System.Text;

namespace NEXUS_Red_IP;

public static class NexusServer
{
    public static async Task RunAsync(int port)
    {
        var listener = new TcpListener(IPAddress.Any, port);
        listener.Start();
        Console.WriteLine($"\nNEXUS A está escuchando en el puerto {port}.");
        Console.WriteLine("Para una prueba en el mismo equipo, conecta NEXUS B a 127.0.0.1.");
        Console.WriteLine("Para otra computadora, usa la IPv4 de este equipo (ipconfig).");
        Console.WriteLine("Esperando conexión...");

        using TcpClient client = await listener.AcceptTcpClientAsync();
        listener.Stop();

        Console.WriteLine($"Conexión establecida desde {client.Client.RemoteEndPoint}.");
        var mission = new SistemaMision02();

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

            string response = mission.ProcesarComando(line);
            await writer.WriteLineAsync(response.Replace("\r", "").Replace("\n", " | "));
            Console.WriteLine($"IRIS -> NEXUS B: {response.Replace("\n", " | ")}");
        }

        Console.WriteLine("Sesión finalizada.");
    }
}
