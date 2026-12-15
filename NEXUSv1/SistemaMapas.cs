namespace NEXUS;

public static class SistemaMapas
{
    // Arreglo de realidades; cada territorio se representa con una matriz 2D.
    private static readonly RealidadMapa[] realidades =
    {
        new() { Codigo="IRIS-07", Nombre="Valle de Cristal", Descripcion="Territorio montañoso con cristales energéticos y una base de observación.", Territorio=new char[,] {
            { '?','?','·','·','≈','≈','?','?' }, { '?','▓','▓','·','≈','◆','≈','?' },
            { '·','▓','⌂','·','·','≈','≈','?' }, { '·','▓','▓','·','◆','·','⚠','?' },
            { '·','·','·','·','·','·','·','?' }, { '?','?','·','●','·','▓','▓','?' } } },
        new() { Codigo="IRIS-12", Nombre="Sector Abisal", Descripcion="Región submarina con ruinas sumergidas y corrientes de alta presión.", Territorio=new char[,] {
            { '≈','≈','≈','?','?','≈','≈','≈' }, { '≈','·','·','·','?','≈','◆','≈' },
            { '≈','·','▓','▓','·','·','·','≈' }, { '?','·','▓','⌂','▓','·','⚠','≈' },
            { '?','·','·','●','·','·','·','≈' }, { '?','?','≈','≈','≈','≈','≈','≈' } } },
        new() { Codigo="IRIS-21", Nombre="Zona de Interferencia", Descripcion="Realidad inestable con anomalías y sectores parcialmente cartografiados.", Territorio=new char[,] {
            { '?','·','·','⚠','?','?','·','?' }, { '·','▓','·','·','·','⚠','·','?' },
            { '·','▓','⌂','·','◆','·','·','?' }, { '?','·','·','·','▓','▓','·','?' },
            { '?','●','·','⚠','·','·','·','?' }, { '?','?','·','·','?','?','?','?' } } }
    };

    public static void MostrarMenu()
    {
        while (true)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("╔══════════════════════════════════════════════════════╗");
            Console.WriteLine("║              NEXUS // MAPAS DE REALIDADES            ║");
            Console.WriteLine("╠══════════════════════════════════════════════════════╣");
            Console.ResetColor();
            for (int i=0; i<realidades.Length; i++)
                Console.WriteLine($"║ [{i+1}] {realidades[i].Codigo,-9} // {realidades[i].Nombre,-31}║");
            Console.WriteLine("║ [0] Volver al menú principal                         ║");
            Console.ForegroundColor=ConsoleColor.Cyan; Console.WriteLine("╚══════════════════════════════════════════════════════╝"); Console.ResetColor();
            Console.Write("\nSeleccione una realidad: ");
            string opcion=Console.ReadLine()?.Trim() ?? "";
            if (opcion=="0") return;
            if (int.TryParse(opcion,out int seleccion) && seleccion>=1 && seleccion<=realidades.Length)
            { MostrarMapa(realidades[seleccion-1]); Console.WriteLine("\nPresiona ENTER para volver..."); Console.ReadLine(); }
            else { Console.ForegroundColor=ConsoleColor.Red; Console.WriteLine("Selección no válida."); Console.ResetColor(); Console.ReadKey(true); }
        }
    }

    private static void MostrarMapa(RealidadMapa realidad)
    {
        Console.Clear(); Console.ForegroundColor=ConsoleColor.Cyan;
        Console.WriteLine($"╔══════════════════════════════════════════════════════╗\n║ {realidad.Codigo} // {realidad.Nombre,-39}║\n╚══════════════════════════════════════════════════════╝");
        Console.ResetColor(); Console.WriteLine(realidad.Descripcion+"\n\nMAPA TERRITORIAL\n");
        // Ciclos anidados recorren todas las posiciones de la matriz.
        for (int fila=0; fila<realidad.Filas; fila++)
        {
            Console.Write($"{fila,2}  ");
            for (int columna=0; columna<realidad.Columnas; columna++)
            {
                char s=realidad.Territorio[fila,columna];
                // Las condiciones interpretan cada tipo de terreno y asignan color.
                Console.ForegroundColor = s switch
                {
                    '⌂'=>ConsoleColor.Green, '◆'=>ConsoleColor.Yellow, '⚠'=>ConsoleColor.Red,
                    '●'=>ConsoleColor.Magenta, '?'=>ConsoleColor.DarkGray, '▓'=>ConsoleColor.DarkYellow,
                    '≈'=>ConsoleColor.Blue, _=>ConsoleColor.Gray
                };
                Console.Write($" {s} "); Console.ResetColor();
            }
            Console.WriteLine();
        }
        Console.WriteLine("\n     "+string.Join("  ",Enumerable.Range(0,realidad.Columnas)));
        Console.WriteLine("\nLEYENDA: ⌂ Base | ◆ Recurso | ⚠ Anomalía | ● Punto de interés");
        Console.WriteLine("? Desconocido | · Registrado | ▓ Ruinas | ≈ Agua");
        int conocidas=realidad.ContarPosicionesRegistradas(), total=realidad.Filas*realidad.Columnas;
        Console.WriteLine($"\nESTADO: {conocidas}/{total} posiciones registradas");
        Console.WriteLine($"COBERTURA CARTOGRÁFICA: {realidad.ObtenerPorcentajeCartografia():F1}%");
        Console.WriteLine("COORDENADAS: [fila, columna], origen en la esquina superior izquierda.");
    }
}
