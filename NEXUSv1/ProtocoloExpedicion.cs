namespace NEXUS;

/// <summary>Coordina una expedición con dos objetos Cadete independientes.</summary>
public class ProtocoloExpedicion
{
    public void Ejecutar()
    {
        Console.Clear();
        Console.WriteLine("╔════════════════════════════════════════════════════════════╗");
        Console.WriteLine("║           IRIS // PROTOCOLO DE EXPEDICIÓN DOBLE            ║");
        Console.WriteLine("╚════════════════════════════════════════════════════════════╝");
        Console.WriteLine("IRIS: Dos exploradores han sido asignados a realidades inestables.");
        Console.WriteLine("La travesía consume energía y reduce la estabilidad del cadete.\n");

        Cadete exploradora = new("Ariadna", 24, "Valle de Cristal", 85, 90);
        Cadete explorador = new("Kael", 27, "Sector Abisal", 70, 82);

        MostrarEstado(exploradora);
        MostrarEstado(explorador);

        Console.WriteLine("\nIRIS: Iniciando cruce de las realidades...");
        AtravesarRealidad(exploradora, 25, 12);
        AtravesarRealidad(explorador, 30, 18);

        Console.WriteLine("\nIRIS: Se habilita una estación de recuperación.");
        exploradora.RecuperarEnergia(15);
        exploradora.ModificarEstabilidad(5);
        explorador.RecuperarEnergia(20);
        explorador.ModificarEstabilidad(5);

        Console.WriteLine("\nIRIS: Estado final de la expedición:");
        MostrarEstado(exploradora);
        MostrarEstado(explorador);
        Console.WriteLine("\nLos dos objetos conservaron estados independientes.");
        Console.WriteLine("Presiona ENTER para regresar al menú principal.");
        Console.ReadLine();
    }

    private static void AtravesarRealidad(Cadete cadete, int costoEnergia, int perdidaEstabilidad)
    {
        Console.WriteLine($"\n{cadete.Nombre} intenta atravesar {cadete.RealidadAsignada}...");
        if (!cadete.IntentarConsumirEnergia(costoEnergia))
        {
            Console.WriteLine($"IRIS: {cadete.Nombre} no tiene energía suficiente para continuar.");
            return;
        }
        cadete.ModificarEstabilidad(-perdidaEstabilidad);
        Console.WriteLine("Cruce completado. La realidad ha afectado al explorador.");
        Console.WriteLine(cadete.ObtenerEstado());
    }

    private static void MostrarEstado(Cadete cadete) => Console.WriteLine(cadete.ObtenerEstado());
}
