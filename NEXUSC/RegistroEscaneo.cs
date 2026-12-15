namespace NEXUS;

/// <summary>Representa un resultado individual generado por un escaneo.</summary>
public class RegistroEscaneo
{
    public int Numero { get; private set; }
    public string Sector { get; private set; }
    public string Lectura { get; private set; }
    public DateTime Fecha { get; private set; }

    // El constructor garantiza que cada registro nazca con datos válidos.
    public RegistroEscaneo(int numero, string sector, string lectura)
    {
        if (numero <= 0) throw new ArgumentOutOfRangeException(nameof(numero));
        if (string.IsNullOrWhiteSpace(sector)) throw new ArgumentException("El sector es obligatorio.", nameof(sector));
        if (string.IsNullOrWhiteSpace(lectura)) throw new ArgumentException("La lectura es obligatoria.", nameof(lectura));

        Numero = numero;
        Sector = sector.Trim();
        Lectura = lectura.Trim();
        Fecha = DateTime.Now;
    }

    public override string ToString() =>
        $"#{Numero} — {Sector}: {Lectura} ({Fecha:dd/MM/yyyy HH:mm:ss})";
}
