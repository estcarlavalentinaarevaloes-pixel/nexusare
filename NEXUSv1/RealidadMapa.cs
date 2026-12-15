namespace NEXUS;

public class RealidadMapa
{
    public string Codigo { get; set; } = "";
    public string Nombre { get; set; } = "";
    public string Descripcion { get; set; } = "";
    public char[,] Territorio { get; set; } = new char[0, 0];
    public int Filas => Territorio.GetLength(0);
    public int Columnas => Territorio.GetLength(1);

    public int ContarPosicionesRegistradas()
    {
        int registradas = 0;
        for (int fila = 0; fila < Filas; fila++)
            for (int columna = 0; columna < Columnas; columna++)
                if (Territorio[fila, columna] != '?') registradas++;
        return registradas;
    }

    public double ObtenerPorcentajeCartografia()
    {
        int total = Filas * Columnas;
        return total == 0 ? 0 : (double)ContarPosicionesRegistradas() / total * 100;
    }
}
