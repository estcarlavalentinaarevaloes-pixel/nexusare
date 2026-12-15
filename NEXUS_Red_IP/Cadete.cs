namespace NEXUS_Red_IP;

public class Cadete
{
    public string Nombre { get; set; } = "Cadete NEXUS";
    public int Edad { get; set; } = 21;
    public string RealidadAsignada { get; set; } = "Laboratorio Sellado";
    public int Energia { get; set; } = 100;
    public int Estabilidad { get; set; } = 100;

    public string ObtenerEstado() =>
        $"Cadete: {Nombre} | Edad: {Edad} | Realidad: {RealidadAsignada} | " +
        $"Energía: {Energia}/100 | Estabilidad: {Estabilidad}/100";
}
