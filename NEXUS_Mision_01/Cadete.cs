namespace Mision01Nexus;

public class Cadete
{
    public string Nombre { get; set; }
    public int Edad { get; set; }
    public string RealidadAsignada { get; set; }
    public int Energia { get; set; }
    public int Estabilidad { get; set; }

    public Cadete(string nombre, int edad, string realidad, int energia, int estabilidad)
    {
        Nombre = nombre;
        Edad = edad;
        RealidadAsignada = realidad;
        Energia = energia;
        Estabilidad = estabilidad;
    }
}
