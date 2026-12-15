namespace NEXUSMision02;

public class Cadete
{
    public string Nombre { get; }
    public int Edad { get; }
    public string RealidadAsignada { get; }
    public int Energia { get; private set; }
    public int Estabilidad { get; private set; }

    public Cadete(string nombre, int edad, string realidad, int energia, int estabilidad)
    {
        Nombre = nombre;
        Edad = edad;
        RealidadAsignada = realidad;
        Energia = Math.Clamp(energia, 0, 100);
        Estabilidad = Math.Clamp(estabilidad, 0, 100);
    }

    public bool ConsumirEnergia(int cantidad)
    {
        if (cantidad <= 0 || Energia < cantidad) return false;
        Energia -= cantidad;
        return true;
    }

    public void RecuperarEnergia(int cantidad) =>
        Energia = Math.Clamp(Energia + cantidad, 0, 100);

    public void ModificarEstabilidad(int cantidad) =>
        Estabilidad = Math.Clamp(Estabilidad + cantidad, 0, 100);

    public bool EstaEnCondicionCritica =>
        Energia <= 0 || Estabilidad <= 10;
}
