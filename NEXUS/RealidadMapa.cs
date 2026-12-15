namespace NEXUS;

/// <summary>Representa una realidad explorable y administra su territorio.</summary>
public class RealidadMapa
{
    private readonly char[,] territorio;
    private int posicionFila;
    private int posicionColumna;
    private readonly List<Zombie> zombies = new();
    private int vidaExplorador = 100;
    private int turnos;

    public string Codigo { get; }
    public string Nombre { get; }
    public string Descripcion { get; }
    public int Filas => territorio.GetLength(0);
    public int Columnas => territorio.GetLength(1);
    public int PosicionFila => posicionFila;
    public int PosicionColumna => posicionColumna;
    public int SectoresExplorados { get; private set; }
    public int VidaExplorador => vidaExplorador;
    public int ZombiesRestantes => zombies.Count(z => z.EstaVivo);
    public bool ExploradorVivo => vidaExplorador > 0;
    public IReadOnlyList<Zombie> Zombies => zombies.AsReadOnly();

    public RealidadMapa(string codigo, string nombre, string descripcion, char[,] territorioInicial)
    {
        if (string.IsNullOrWhiteSpace(codigo))
            throw new ArgumentException("El código de la realidad es obligatorio.", nameof(codigo));
        if (string.IsNullOrWhiteSpace(nombre))
            throw new ArgumentException("El nombre de la realidad es obligatorio.", nameof(nombre));
        if (string.IsNullOrWhiteSpace(descripcion))
            throw new ArgumentException("La descripción de la realidad es obligatoria.", nameof(descripcion));
        if (territorioInicial is null || territorioInicial.Length == 0)
            throw new ArgumentException("El territorio debe contener posiciones.", nameof(territorioInicial));

        Codigo = codigo.Trim();
        Nombre = nombre.Trim();
        Descripcion = descripcion.Trim();
        territorio = (char[,])territorioInicial.Clone();

        // El explorador comienza en la base si existe; de lo contrario, en la primera casilla accesible.
        posicionFila = 0;
        posicionColumna = 0;
        bool encontrado = false;
        for (int f = 0; f < Filas && !encontrado; f++)
            for (int c = 0; c < Columnas && !encontrado; c++)
                if (territorio[f, c] == '⌂')
                {
                    posicionFila = f;
                    posicionColumna = c;
                    encontrado = true;
                }
        territorio[posicionFila, posicionColumna] = '·';
        RevelarAlrededor();
    }

    public char ObtenerSimbolo(int fila, int columna)
    {
        ValidarCoordenadas(fila, columna);
        return territorio[fila, columna];
    }

    public void AgregarZombie(Zombie zombie)
    {
        if (zombie is null) throw new ArgumentNullException(nameof(zombie));
        if (zombie.Fila >= Filas || zombie.Columna >= Columnas) throw new ArgumentException("El zombie está fuera del mapa.", nameof(zombie));
        if (territorio[zombie.Fila, zombie.Columna] == '▓' || (zombie.Fila == posicionFila && zombie.Columna == posicionColumna))
            throw new ArgumentException("El zombie debe ubicarse en una casilla libre.", nameof(zombie));
        zombies.Add(zombie);
    }

    public bool MoverExplorador(int desplazamientoFila, int desplazamientoColumna)
    {
        if (!ExploradorVivo) return false;
        int nuevaFila = posicionFila + desplazamientoFila;
        int nuevaColumna = posicionColumna + desplazamientoColumna;
        if (nuevaFila < 0 || nuevaFila >= Filas || nuevaColumna < 0 || nuevaColumna >= Columnas)
            return false;

        char destino = territorio[nuevaFila, nuevaColumna];
        if (destino == '▓') return false; // Las ruinas bloquean el paso.

        posicionFila = nuevaFila;
        posicionColumna = nuevaColumna;
        RevelarAlrededor();
        AvanzarZombies();
        return true;
    }

    public bool AtacarZombieCercano()
    {
        if (!ExploradorVivo) return false;
        Zombie? objetivo = zombies.FirstOrDefault(z => z.EstaVivo &&
            Math.Abs(z.Fila - posicionFila) + Math.Abs(z.Columna - posicionColumna) <= 1);
        if (objetivo is null) return false;
        objetivo.RecibirDanio(35);
        AvanzarZombies();
        return true;
    }

    public string EscanearPosicionActual()
    {
        char simbolo = territorio[posicionFila, posicionColumna];
        return simbolo switch
        {
            '◆' => "IRIS: depósito de recursos detectado. Sector registrado.",
            '⚠' => "ALERTA: anomalía energética detectada. Mantén distancia.",
            '●' => "IRIS: punto de interés identificado. Datos añadidos al registro.",
            '≈' => "IRIS: cuerpo de agua o corriente de energía. Paso no recomendado.",
            _ => "IRIS: sector estable. No se detectan anomalías relevantes."
        };
    }

    public int ContarPosicionesRegistradas()
    {
        int registradas = 0;
        for (int fila = 0; fila < Filas; fila++)
            for (int columna = 0; columna < Columnas; columna++)
                if (territorio[fila, columna] != '?') registradas++;
        return registradas;
    }

    public double ObtenerPorcentajeCartografia()
    {
        int total = Filas * Columnas;
        return total == 0 ? 0 : (double)ContarPosicionesRegistradas() / total * 100;
    }

    public char ObtenerSimboloVisible(int fila, int columna)
    {
        ValidarCoordenadas(fila, columna);
        if (territorio[fila, columna] != '?' && zombies.Any(z => z.EstaVivo && z.Fila == fila && z.Columna == columna)) return 'Z';
        return territorio[fila, columna];
    }

    private void AvanzarZombies()
    {
        turnos++;
        // Los zombies avanzan un turno sí y otro no para permitir reaccionar al jugador.
        if (turnos % 2 != 0) return;
        foreach (Zombie zombie in zombies.Where(z => z.EstaVivo))
        {
            int df = Math.Sign(posicionFila - zombie.Fila);
            int dc = Math.Sign(posicionColumna - zombie.Columna);
            var candidatos = new List<(int f, int c)>();
            if (df != 0) candidatos.Add((zombie.Fila + df, zombie.Columna));
            if (dc != 0) candidatos.Add((zombie.Fila, zombie.Columna + dc));
            foreach (var (f, c) in candidatos)
            {
                if (f < 0 || f >= Filas || c < 0 || c >= Columnas || territorio[f, c] == '▓') continue;
                if (zombies.Any(otro => otro != zombie && otro.EstaVivo && otro.Fila == f && otro.Columna == c)) continue;
                zombie.MoverA(f, c);
                break;
            }
            if (Math.Abs(zombie.Fila - posicionFila) + Math.Abs(zombie.Columna - posicionColumna) == 0)
                vidaExplorador = Math.Max(0, vidaExplorador - 15);
        }
    }

    private void RevelarAlrededor()
    {
        for (int f = posicionFila - 1; f <= posicionFila + 1; f++)
        {
            for (int c = posicionColumna - 1; c <= posicionColumna + 1; c++)
            {
                if (f < 0 || f >= Filas || c < 0 || c >= Columnas) continue;
                if (territorio[f, c] == '?')
                {
                    territorio[f, c] = '·';
                    SectoresExplorados++;
                }
            }
        }
    }

    private void ValidarCoordenadas(int fila, int columna)
    {
        if (fila < 0 || fila >= Filas) throw new ArgumentOutOfRangeException(nameof(fila));
        if (columna < 0 || columna >= Columnas) throw new ArgumentOutOfRangeException(nameof(columna));
    }
}
