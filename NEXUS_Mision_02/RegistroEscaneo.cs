namespace NEXUSMision02;

public class RegistroEscaneo
{
    public int Numero { get; }
    public string Sector { get; }
    public string Lectura { get; }
    public bool EsAnomalo { get; }

    public RegistroEscaneo(int numero, string sector, string lectura, bool esAnomalo)
    {
        Numero = numero;
        Sector = sector;
        Lectura = lectura;
        EsAnomalo = esAnomalo;
    }

    public override string ToString() =>
        $"ESCANEO {Numero} | {Sector}: {Lectura}";
}
