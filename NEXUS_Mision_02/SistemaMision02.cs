namespace NEXUSMision02;

public class SistemaMision02
{
    private Cadete? cadete;
    private readonly List<RegistroEscaneo> registros = new();
    private bool sesionActiva = true;
    private bool misionCompletada;

    public void Iniciar()
    {
        MostrarEncabezado();
        RegistrarCadete();

        if (cadete is null || !AutorizarIngreso())
        {
            Console.WriteLine("\nIRIS: Inmersión denegada. Verifique las condiciones del cadete.");
            return;
        }

        Console.WriteLine("\nIRIS: Identidad validada. Se reanuda el protocolo de entrenamiento.");
        Console.WriteLine($"Cadete: {cadete.Nombre} | Realidad: {cadete.RealidadAsignada}");
        Console.WriteLine("\nOBJETIVO: explorar tres sectores, registrar lecturas y localizar una anomalía.");
        EjecutarMenu();
        MostrarResultadoFinal();
    }

    private void MostrarEncabezado()
    {
        Console.Clear();
        Console.WriteLine("==================================================");
        Console.WriteLine("             NEXUS // OPERACIÓN IRIS");
        Console.WriteLine("          MISIÓN 02: RASTRO ANÓMALO");
        Console.WriteLine("                  AÑO 2297");
        Console.WriteLine("==================================================");
        Console.WriteLine("PROTOCOLO DE CONTINUIDAD DE INMERSIÓN");
        Console.WriteLine("La misión continúa el entrenamiento iniciado en la Misión 01.\n");
    }

    private void RegistrarCadete()
    {
        Console.Write("Nombre del cadete: ");
        string nombre = (Console.ReadLine() ?? "").Trim();
        while (nombre.Length < 2)
        {
            Console.Write("Nombre no válido. Intente nuevamente: ");
            nombre = (Console.ReadLine() ?? "").Trim();
        }

        int edad = LeerEntero("Edad: ", 1, 100);
        Console.WriteLine("\nRealidad asignada:");
        Console.WriteLine("1. Ciudad en Ruinas");
        Console.WriteLine("2. Laboratorio Sellado");
        Console.WriteLine("3. Cementerio Olvidado");
        int opcion = LeerEntero("Seleccione (1-3): ", 1, 3);

        string realidad = opcion switch
        {
            1 => "Ciudad en Ruinas",
            2 => "Laboratorio Sellado",
            _ => "Cementerio Olvidado"
        };

        int energia = LeerEntero("Nivel de energía (0-100): ", 0, 100);
        int estabilidad = LeerEntero("Estabilidad de conexión (0-100): ", 0, 100);
        cadete = new Cadete(nombre, edad, realidad, energia, estabilidad);
    }

    private bool AutorizarIngreso()
    {
        if (cadete is null) return false;
        return cadete.Edad >= 16 && cadete.Energia >= 30 && cadete.Estabilidad >= 60;
    }

    private void EjecutarMenu()
    {
        while (sesionActiva && !misionCompletada && cadete is not null)
        {
            Console.WriteLine("\n---------------- MENÚ DE MISIÓN 02 ----------------");
            Console.WriteLine("1. Explorar siguiente sector");
            Console.WriteLine("2. Consultar registros");
            Console.WriteLine("3. Analizar señal anómala");
            Console.WriteLine("4. Recuperar energía");
            Console.WriteLine("5. Consultar estado del cadete");
            Console.WriteLine("6. Abortar inmersión");
            int opcion = LeerEntero("Seleccione una operación: ", 1, 6);

            switch (opcion)
            {
                case 1: ExplorarSector(); break;
                case 2: ConsultarRegistros(); break;
                case 3: AnalizarAnomalia(); break;
                case 4: RecuperarEnergia(); break;
                case 5: ConsultarEstado(); break;
                case 6: AbortarMision(); break;
            }

            if (cadete.EstaEnCondicionCritica)
            {
                Console.WriteLine("\nIRIS: ALERTA CRÍTICA. La inmersión será interrumpida.");
                sesionActiva = false;
            }

            if (sesionActiva && !misionCompletada)
            {
                Console.WriteLine("\nPresione ENTER para continuar...");
                Console.ReadLine();
            }
        }
    }

    private void ExplorarSector()
    {
        if (cadete is null) return;
        if (registros.Count >= 3)
        {
            Console.WriteLine("IRIS: Los tres sectores ya fueron escaneados. Consulte los registros.");
            return;
        }

        if (!cadete.ConsumirEnergia(12))
        {
            Console.WriteLine("Energía insuficiente para realizar el escaneo.");
            return;
        }

        int numero = registros.Count + 1;
        string[] sectores = { "Perímetro exterior", "Zona de interferencia", "Núcleo de señal" };
        string[] lecturas =
        {
            "Actividad ambiental estable. Sin variaciones relevantes.",
            "Frecuencia irregular detectada. Patrón distinto al entorno.",
            "Pulso repetitivo no reconocido. Coincide con la señal anterior."
        };

        var registro = new RegistroEscaneo(numero, sectores[numero - 1], lecturas[numero - 1], numero >= 2);
        registros.Add(registro);
        cadete.ModificarEstabilidad(-4);

        Console.WriteLine("\nIRIS: Escaneo completado.");
        Console.WriteLine(registro);
        Console.WriteLine($"Registros obtenidos: {registros.Count}/3");
    }

    private void ConsultarRegistros()
    {
        Console.WriteLine("\n========== REGISTROS DE EXPLORACIÓN ==========");
        if (registros.Count == 0)
        {
            Console.WriteLine("Todavía no existen registros. Explore un sector primero.");
            return;
        }

        foreach (var registro in registros)
            Console.WriteLine(registro);

        Console.WriteLine("==============================================");
    }

    private void AnalizarAnomalia()
    {
        if (cadete is null) return;
        if (registros.Count < 3)
        {
            Console.WriteLine("IRIS: Datos insuficientes. Debe escanear los tres sectores.");
            return;
        }

        if (!cadete.ConsumirEnergia(10))
        {
            Console.WriteLine("Energía insuficiente para ejecutar el análisis.");
            return;
        }

        Console.WriteLine("\nIRIS: Analizando correlación de lecturas...");
        Console.WriteLine("Se detectó un pulso repetitivo que no pertenece a la realidad asignada.");
        Console.WriteLine("La señal presenta una frecuencia estable dentro de una conexión irregular.");
        Console.WriteLine("\nSeleccione el protocolo de respuesta:");
        Console.WriteLine("1. Forzar la señal para obtener más energía.");
        Console.WriteLine("2. Aislar la señal y enviar el patrón a IRIS.");
        Console.WriteLine("3. Ignorar la señal y continuar explorando.");
        int respuesta = LeerEntero("Respuesta (1-3): ", 1, 3);

        if (respuesta == 2)
        {
            Console.WriteLine("\nIRIS: Protocolo correcto. Señal aislada y datos enviados.");
            cadete.ModificarEstabilidad(8);
            misionCompletada = true;
        }
        else if (respuesta == 1)
        {
            Console.WriteLine("\nIRIS: Protocolo incorrecto. La señal provoca una sobrecarga.");
            cadete.ModificarEstabilidad(-18);
        }
        else
        {
            Console.WriteLine("\nIRIS: Protocolo incompleto. La anomalía permanece activa.");
            cadete.ModificarEstabilidad(-8);
        }
    }

    private void RecuperarEnergia()
    {
        if (cadete is null) return;
        cadete.RecuperarEnergia(20);
        cadete.ModificarEstabilidad(-3);
        Console.WriteLine("IRIS: Recuperación aplicada. +20 energía, -3 estabilidad de conexión.");
    }

    private void ConsultarEstado()
    {
        if (cadete is null) return;
        Console.WriteLine("\n========== ESTADO DEL CADETE ==========");
        Console.WriteLine($"Nombre: {cadete.Nombre}");
        Console.WriteLine($"Realidad: {cadete.RealidadAsignada}");
        Console.WriteLine($"Energía: {cadete.Energia}/100");
        Console.WriteLine($"Estabilidad: {cadete.Estabilidad}/100");
        Console.WriteLine($"Escaneos: {registros.Count}/3");
        Console.WriteLine("=======================================");
    }

    private void AbortarMision()
    {
        Console.Write("¿Confirma la interrupción? (S/N): ");
        string respuesta = (Console.ReadLine() ?? "").Trim().ToUpperInvariant();
        if (respuesta == "S")
        {
            sesionActiva = false;
            Console.WriteLine("IRIS: Inmersión abortada por solicitud del cadete.");
        }
        else
        {
            Console.WriteLine("IRIS: La misión continúa.");
        }
    }

    private void MostrarResultadoFinal()
    {
        Console.WriteLine("\n==================================================");
        if (misionCompletada)
        {
            Console.WriteLine("MISIÓN 02 COMPLETADA");
            Console.WriteLine("La anomalía fue identificada, aislada y reportada a IRIS.");
        }
        else
        {
            Console.WriteLine("MISIÓN 02 INTERRUMPIDA");
            Console.WriteLine("El protocolo de rastreo no llegó a completarse.");
        }

        if (cadete is not null)
            Console.WriteLine($"Estado final: Energía {cadete.Energia}/100 | Estabilidad {cadete.Estabilidad}/100");
        Console.WriteLine("NEXUS // Fin del registro de sesión");
        Console.WriteLine("==================================================");
    }

    private static int LeerEntero(string mensaje, int minimo, int maximo)
    {
        while (true)
        {
            Console.Write(mensaje);
            if (int.TryParse(Console.ReadLine(), out int valor) && valor >= minimo && valor <= maximo)
                return valor;

            Console.WriteLine($"Entrada inválida. Ingrese un número entre {minimo} y {maximo}.");
        }
    }
}
