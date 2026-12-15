namespace NEXUS_Red_IP;

public class RegistroEscaneo
{
    public int Numero { get; set; }
    public string Sector { get; set; } = "";
    public string Lectura { get; set; } = "";
    public DateTime Fecha { get; set; } = DateTime.Now;

    public override string ToString() =>
        $"#{Numero} — {Sector}: {Lectura} ({Fecha:dd/MM/yyyy HH:mm:ss})";
}
