namespace NEXUS;

/// <summary>Enemigo no jugador que persigue al explorador dentro de una realidad.</summary>
public class Zombie
{
    public string Nombre { get; }
    public int Vida { get; private set; }
    public int Fila { get; private set; }
    public int Columna { get; private set; }
    public bool EstaVivo => Vida > 0;

    public Zombie(string nombre, int fila, int columna, int vida = 60)
    {
        if (string.IsNullOrWhiteSpace(nombre)) throw new ArgumentException("El zombie necesita un nombre.", nameof(nombre));
        if (fila < 0 || columna < 0) throw new ArgumentOutOfRangeException("La posición no puede ser negativa.");
        if (vida <= 0 || vida > 100) throw new ArgumentOutOfRangeException(nameof(vida));
        Nombre = nombre.Trim(); Fila = fila; Columna = columna; Vida = vida;
    }

    public void RecibirDanio(int cantidad)
    {
        if (cantidad <= 0) throw new ArgumentOutOfRangeException(nameof(cantidad));
        Vida = Math.Max(0, Vida - cantidad);
    }

    public void MoverA(int fila, int columna)
    {
        Fila = fila; Columna = columna;
    }
}
