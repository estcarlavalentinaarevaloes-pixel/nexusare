namespace NEXUS;

/// <summary>Gestiona el protocolo inicial y registra al cadete como objeto del sistema.</summary>
public class Mision01
{
    public Cadete? CadeteRegistrado { get; private set; }

    public void Ejecutar()
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("╔══════════════════════════════════════════════════════╗");
        Console.WriteLine("║       NEXUS // MISIÓN 01: PROTOCOLO DE INMERSIÓN     ║");
        Console.WriteLine("╚══════════════════════════════════════════════════════╝");
        Console.ResetColor();

        Console.WriteLine("\nAÑO 2297. La estación NEXUS despierta tras detectar una señal");
        Console.WriteLine("procedente de una realidad no catalogada.");
        Console.WriteLine("\nIRIS: Cadete, confirma tu identidad para iniciar el protocolo.");
        Console.Write("Nombre del cadete: ");
        string nombre = Console.ReadLine()?.Trim() ?? "";
        if (string.IsNullOrWhiteSpace(nombre)) nombre = "Cadete";

        // La misión crea una instancia real de Cadete y conserva su referencia.
        CadeteRegistrado = new Cadete(nombre, 21, "Laboratorio Sellado");
        Console.WriteLine($"\nIRIS: Identidad registrada: {CadeteRegistrado.Nombre.ToUpperInvariant()}.");
        Console.WriteLine("IRIS: Se ha establecido el enlace de inmersión.");
        Console.WriteLine("IRIS: Debes mantener la estabilidad y reportar cualquier anomalía.");
        Console.WriteLine("\nSelecciona una respuesta:");
        Console.WriteLine("[1] Confirmar protocolo y continuar.");
        Console.WriteLine("[2] Solicitar diagnóstico del sistema.");
        Console.Write("[NEXUS] > ");

        string decision = Console.ReadLine()?.Trim() ?? "";
        if (decision == "2")
        {
            Console.WriteLine("\nIRIS: Diagnóstico completado. Núcleo estable. Sensores operativos.");
            Console.WriteLine("IRIS: No se detectan fallos críticos en la estación.");
        }
        else if (decision == "1")
            Console.WriteLine("\nIRIS: Protocolo confirmado. Preparando inmersión.");
        else
            Console.WriteLine("\nIRIS: Entrada no reconocida. Se aplicará el protocolo estándar.");

        Console.WriteLine("\nIRIS: Misión 01 completada. La Misión 02 está disponible.");
        Console.WriteLine("\nPresiona ENTER para volver al menú.");
        Console.ReadLine();
    }
}
