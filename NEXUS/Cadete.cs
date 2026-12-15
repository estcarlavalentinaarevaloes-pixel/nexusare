namespace NEXUS;

/// <summary>
/// Representa a un explorador/cadete dentro del universo NEXUS.
/// Sus datos internos se modifican únicamente mediante métodos controlados.
/// </summary>
public class Cadete
{
    // Atributos encapsulados: no pueden modificarse directamente desde otras clases.
    public string Nombre { get; private set; }
    public int Edad { get; private set; }
    public string RealidadAsignada { get; private set; }
    public int Energia { get; private set; }
    public int Estabilidad { get; private set; }

    // Constructor: establece el estado inicial de cada objeto Cadete.
    public Cadete(
        string nombre = "Cadete NEXUS",
        int edad = 21,
        string realidadAsignada = "Laboratorio Sellado",
        int energiaInicial = 100,
        int estabilidadInicial = 100)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            throw new ArgumentException("El nombre del cadete no puede estar vacío.", nameof(nombre));
        if (edad < 16 || edad > 100)
            throw new ArgumentOutOfRangeException(nameof(edad), "La edad debe estar entre 16 y 100.");
        if (string.IsNullOrWhiteSpace(realidadAsignada))
            throw new ArgumentException("Debe asignarse una realidad.", nameof(realidadAsignada));
        if (energiaInicial is < 0 or > 100)
            throw new ArgumentOutOfRangeException(nameof(energiaInicial), "La energía debe estar entre 0 y 100.");
        if (estabilidadInicial is < 0 or > 100)
            throw new ArgumentOutOfRangeException(nameof(estabilidadInicial), "La estabilidad debe estar entre 0 y 100.");

        Nombre = nombre.Trim();
        Edad = edad;
        RealidadAsignada = realidadAsignada.Trim();
        Energia = energiaInicial;
        Estabilidad = estabilidadInicial;
    }

    // Método: descuenta energía solo si el cadete dispone de suficiente cantidad.
    public bool IntentarConsumirEnergia(int cantidad)
    {
        if (cantidad <= 0)
            throw new ArgumentOutOfRangeException(nameof(cantidad), "La cantidad debe ser positiva.");
        if (Energia < cantidad)
            return false;

        Energia -= cantidad;
        return true;
    }

    // Método: drena energía sin permitir valores negativos.
    public void DrenarEnergia(int cantidad)
    {
        if (cantidad <= 0)
            throw new ArgumentOutOfRangeException(nameof(cantidad), "La cantidad debe ser positiva.");

        Energia = Math.Max(0, Energia - cantidad);
    }

    // Método: recupera energía sin superar el máximo permitido.
    public void RecuperarEnergia(int cantidad)
    {
        if (cantidad <= 0)
            throw new ArgumentOutOfRangeException(nameof(cantidad), "La cantidad debe ser positiva.");

        Energia = Math.Min(100, Energia + cantidad);
    }

    // Método: modifica la estabilidad y mantiene el valor entre 0 y 100.
    public void ModificarEstabilidad(int variacion)
    {
        Estabilidad = Math.Clamp(Estabilidad + variacion, 0, 100);
    }

    // Método: cambia la realidad asignada validando que exista un nombre.
    public void AsignarRealidad(string realidad)
    {
        if (string.IsNullOrWhiteSpace(realidad))
            throw new ArgumentException("La realidad no puede estar vacía.", nameof(realidad));

        RealidadAsignada = realidad.Trim();
    }

    public string ObtenerEstado() =>
        $"Cadete: {Nombre} | Edad: {Edad} | Realidad: {RealidadAsignada} | " +
        $"Energía: {Energia}/100 | Estabilidad: {Estabilidad}/100";
}
