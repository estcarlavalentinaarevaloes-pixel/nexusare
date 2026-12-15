namespace NEXUS;

/// <summary>Administra el catálogo de realidades y sus sesiones de exploración.</summary>
public class SistemaMapas
{
    private readonly List<RealidadMapa> realidades;

    public SistemaMapas()
    {
        realidades = new List<RealidadMapa>
        {
            new("IRIS-07", "Valle de Cristal", "Territorio montañoso con cristales energéticos y una base de observación.", new char[,] {
                { '?','?','·','·','≈','≈','?','?' }, { '?','▓','▓','·','≈','◆','≈','?' },
                { '·','▓','⌂','·','·','≈','≈','?' }, { '·','▓','▓','·','◆','·','⚠','?' },
                { '·','·','·','·','·','·','·','?' }, { '?','?','·','●','·','▓','▓','?' } }),
            new("IRIS-12", "Sector Abisal", "Región submarina con ruinas sumergidas y corrientes de alta presión.", new char[,] {
                { '≈','≈','≈','?','?','≈','≈','≈' }, { '≈','·','·','·','?','≈','◆','≈' },
                { '≈','·','▓','▓','·','·','·','≈' }, { '?','·','▓','⌂','▓','·','⚠','≈' },
                { '?','·','·','●','·','·','·','≈' }, { '?','?','≈','≈','≈','≈','≈','≈' } }),
            new("IRIS-21", "Zona de Interferencia", "Realidad inestable con anomalías y sectores parcialmente cartografiados.", new char[,] {
                { '?','·','·','⚠','?','?','·','?' }, { '·','▓','·','·','·','⚠','·','?' },
                { '·','▓','⌂','·','◆','·','·','?' }, { '?','·','·','·','▓','▓','·','?' },
                { '?','●','·','⚠','·','·','·','?' }, { '?','?','·','·','?','?','?','?' } })
        };

        // Cada realidad incorpora enemigos como objetos independientes.
        realidades[0].AgregarZombie(new Zombie("Errante del Valle", 0, 0, 55));
        realidades[0].AgregarZombie(new Zombie("Acechador de Cristal", 5, 7, 70));
        realidades[1].AgregarZombie(new Zombie("Ahogado Abisal", 0, 3, 60));
        realidades[1].AgregarZombie(new Zombie("Infectado Sumergido", 4, 6, 65));
        realidades[2].AgregarZombie(new Zombie("Mutante de Interferencia", 0, 0, 75));
        realidades[2].AgregarZombie(new Zombie("Devorador IRIS", 5, 7, 85));
    }

    public void MostrarMenu()
    {
        while (true)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("╔══════════════════════════════════════════════════════════╗");
            Console.WriteLine("║              NEXUS // MAPAS DE REALIDADES                ║");
            Console.WriteLine("╠══════════════════════════════════════════════════════════╣");
            Console.ResetColor();
            for (int i = 0; i < realidades.Count; i++)
                Console.WriteLine($"║ [{i + 1}] {realidades[i].Codigo,-9} // {realidades[i].Nombre,-35}║");
            Console.WriteLine("║ [0] Volver al menú principal                             ║");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("╚══════════════════════════════════════════════════════════╝");
            Console.ResetColor();
            Console.Write("\nSeleccione una realidad para explorar: ");
            string opcion = Console.ReadLine()?.Trim() ?? "";
            if (opcion == "0") return;
            if (int.TryParse(opcion, out int seleccion) && seleccion >= 1 && seleccion <= realidades.Count)
                Explorar(realidades[seleccion - 1]);
            else
            {
                Console.WriteLine("Selección no válida. Presiona una tecla.");
                Console.ReadKey(true);
            }
        }
    }

    private static void Explorar(RealidadMapa realidad)
    {
        while (true)
        {
            Console.Clear();
            MostrarMapa(realidad);
            Console.WriteLine($"\nESTADO: Vida {realidad.VidaExplorador}/100 | Zombies activos: {realidad.ZombiesRestantes}");
            Console.WriteLine("CONTROLES: W/A/S/D mover | E escanear | F atacar | H ayuda | 0 salir");
            Console.Write("Explorador > ");
            string accion = (Console.ReadLine() ?? "").Trim().ToUpperInvariant();
            bool movimiento = accion switch
            {
                "W" => realidad.MoverExplorador(-1, 0),
                "S" => realidad.MoverExplorador(1, 0),
                "A" => realidad.MoverExplorador(0, -1),
                "D" => realidad.MoverExplorador(0, 1),
                "E" or "F" => false,
                "H" => false,
                "0" or "SALIR" => false,
                _ => false
            };

            if (accion is "0" or "SALIR") return;
            if (accion == "F")
            {
                bool golpe = realidad.AtacarZombieCercano();
                Console.WriteLine(golpe ? "\n¡Ataque realizado! Has golpeado al zombie cercano." : "\nNo hay zombies a distancia de ataque.");
                Console.WriteLine("Los zombies pueden acercarse durante la exploración. Presiona ENTER.");
                Console.ReadLine();
            }
            else if (accion == "E")
            {
                Console.WriteLine("\n" + realidad.EscanearPosicionActual());
                Console.WriteLine("Presiona ENTER para continuar...");
                Console.ReadLine();
            }
            else if (accion == "H")
            {
                Console.WriteLine("\nExplora con W/A/S/D. El mapa revela automáticamente las casillas cercanas.");
                Console.WriteLine("Las ruinas (▓) bloquean el movimiento. Usa E para analizar y F para atacar zombies cercanos.");
                Console.WriteLine("Los zombies (Z) persiguen al explorador. Si te alcanzan, pierdes 15 puntos de vida.");
                Console.WriteLine("Presiona ENTER para continuar...");
                Console.ReadLine();
            }
            else if (accion is "W" or "A" or "S" or "D")
            {
                if (!movimiento)
                {
                    Console.WriteLine("\nMovimiento bloqueado: límite del mapa o ruinas. Presiona ENTER.");
                    Console.ReadLine();
                }
            }
            else
            {
                Console.WriteLine("\nComando no reconocido. Presiona ENTER.");
                Console.ReadLine();
            }
        }
    }

    private static void MostrarMapa(RealidadMapa realidad)
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine($"╔══════════════════════════════════════════════════════════╗\n║ {realidad.Codigo} // {realidad.Nombre,-45}║\n╚══════════════════════════════════════════════════════════╝");
        Console.ResetColor();
        Console.WriteLine(realidad.Descripcion + "\n\nMAPA DE EXPLORACIÓN ( @ = tu posición )\n");

        for (int fila = 0; fila < realidad.Filas; fila++)
        {
            Console.Write($"{fila,2}  ");
            for (int columna = 0; columna < realidad.Columnas; columna++)
            {
                char simbolo = fila == realidad.PosicionFila && columna == realidad.PosicionColumna
                    ? '@' : realidad.ObtenerSimboloVisible(fila, columna);
                Console.ForegroundColor = simbolo switch
                {
                    '@' => ConsoleColor.White, 'Z' => ConsoleColor.DarkRed, '◆' => ConsoleColor.Yellow, '⚠' => ConsoleColor.Red,
                    '●' => ConsoleColor.Magenta, '?' => ConsoleColor.DarkGray, '▓' => ConsoleColor.DarkYellow,
                    '≈' => ConsoleColor.Blue, _ => ConsoleColor.Green
                };
                Console.Write($" {simbolo} ");
                Console.ResetColor();
            }
            Console.WriteLine();
        }

        Console.WriteLine("\nLEYENDA: @ Explorador | Z Zombie | ◆ Recurso | ⚠ Anomalía | ● Interés | ? No explorado");
        Console.WriteLine("▓ Ruinas (bloqueo) | ≈ Agua/corriente | · Sector cartografiado");
        int conocidas = realidad.ContarPosicionesRegistradas();
        int total = realidad.Filas * realidad.Columnas;
        Console.WriteLine($"\nPOSICIÓN: [{realidad.PosicionFila}, {realidad.PosicionColumna}] | SECTORES DESCUBIERTOS: {realidad.SectoresExplorados}");
        Console.WriteLine($"VIDA: {realidad.VidaExplorador}/100 | AMENAZAS ACTIVAS: {realidad.ZombiesRestantes}");
        if (!realidad.ExploradorVivo) Console.WriteLine("☠ IRIS: el explorador ha sido superado por los infectados. Sal del mapa y vuelve a intentarlo.");
        Console.WriteLine($"COBERTURA: {conocidas}/{total} posiciones ({realidad.ObtenerPorcentajeCartografia():F1}%)");
    }
}
