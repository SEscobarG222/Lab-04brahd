using System;

class ProgramaNaveEspacial
{
    static void Main(string[] args)
    {
        // ============================
        // Ejercicio 1: Registro de Nave Espacial
        // ============================
        string modelo = "X-Wing";
        int capacidadCarga = 500;
        float nivelCombustible = 75.5f;
        bool motorSaltoActivo = true;

        Console.WriteLine("=== Ficha Técnica de la Nave ===");
        Console.WriteLine("Modelo: " + modelo);
        Console.WriteLine("Capacidad de carga: " + capacidadCarga);
        Console.WriteLine("Nivel de combustible: " + nivelCombustible);
        Console.WriteLine("Motor de salto activo: " + motorSaltoActivo);
        Console.WriteLine();

        // ============================
        // Ejercicio 2: Expansión de Memoria (Conversión Implícita)
        // ============================
        short sensoresActivos = 128;
        int registroProcesador = sensoresActivos;
        double precisionTotal = registroProcesador;

        Console.WriteLine("Precision total: " + precisionTotal);
        Console.WriteLine();

        // ============================
        // Ejercicio 3: Ajuste de Energía (Casting Explícito)
        // ============================
        double energiaGenerada = 987.65;
        int energiaLimitada = (int)energiaGenerada;

        Console.WriteLine("Energía generada: " + energiaGenerada);
        Console.WriteLine("Energía limitada: " + energiaLimitada);
        Console.WriteLine();

        // ============================
        // Ejercicio 4: Recepción de Coordenadas (Parse)
        // ============================
        Console.WriteLine("Ingrese la distancia al planeta más cercano:");
        string entradaRadar = Console.ReadLine();
        int distancia = int.Parse(entradaRadar);
        distancia += 100;

        Console.WriteLine("Distancia final con margen: " + distancia);
        Console.WriteLine();

        // ============================
        // Ejercicio 5: Panel de Control (Clase Convert)
        // ============================
        string señalOxigeno = "true";
        bool oxigenoActivo = Convert.ToBoolean(señalOxigeno);

        string temperaturaCabina = "22.8";
        double tempCabina = Convert.ToDouble(temperaturaCabina);

        Console.WriteLine("Oxígeno activo: " + oxigenoActivo);
        Console.WriteLine("Temperatura cabina: " + tempCabina);
        Console.WriteLine();

        // ============================
        // Ejercicio 6: Reporte de Misión (ToString y Formato)
        // ============================
        double velocidadLuz = 299792.458;

        Console.WriteLine("Velocidad (string): " + velocidadLuz.ToString());
        Console.WriteLine("Velocidad formateada: " + velocidadLuz.ToString("N3"));
        Console.WriteLine();

        // ============================
        // Ejercicio 7: Reto Final - Calculadora de Suministros
        // ============================
        Console.WriteLine("Ingrese el precio por galón de Litio:");
        string precioTexto = Console.ReadLine();

        double precio = Convert.ToDouble(precioTexto);
        double impuesto = precio * 0.12;
        double costoTotal = precio + impuesto;

        int costoFinal = (int)costoTotal;

        Console.WriteLine("El costo final de suministro es: " + costoFinal);
        Console.WriteLine();

        // ============================
        // Ejercicio 8 (BONUS): Trifuerza de Zelda
        // ============================
        Console.WriteLine("⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀");
        Console.WriteLine("⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⢀⣀⣀⣀⣀⡀⠀⠀⠀⠀⠀⠀⠀");
        Console.WriteLine("⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⣰⣿⣿⣿⣿⣿⣿⣆⠀⠀⠀⠀⠀⠀⠀");
        Console.WriteLine("⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⢰⣿⣿⣿⣿⣿⣿⣿⣿⡆⠀⠀⠀⠀⠀⠀");
        Console.WriteLine("⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⠀⠀⠀⠀⠀⠀");
        Console.WriteLine("⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠉⠉⠉⠉⠉⠉⠉⠉⠉⠉⠀⠀⠀⠀⠀⠀");
        Console.WriteLine("⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⣀⣀⣀⣀⣀⠀⠀⠀⠀⠀⠀⠀⠀⠀");
        Console.WriteLine("⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⣼⣿⣿⣿⣿⣿⣧⠀⠀⠀⠀⠀⠀⠀⠀");
        Console.WriteLine("⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⢰⣿⣿⣿⣿⣿⣿⣿⡆⠀⠀⠀⠀⠀⠀⠀");
        Console.WriteLine("⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⣿⣿⣿⣿⣿⣿⣿⣿⣿⠀⠀⠀⠀⠀⠀⠀");
        Console.WriteLine("using System;

class ProgramaNaveEspacial
{
    static void Main(string[] args)
    {
        // ============================
        // Ejercicio 1: Registro de Nave Espacial
        // ============================
        string modelo = "X-Wing";
        int capacidadCarga = 500;
        float nivelCombustible = 75.5f;
        bool motorSaltoActivo = true;

        Console.WriteLine("=== Ficha Técnica de la Nave ===");
        Console.WriteLine("Modelo: " + modelo);
        Console.WriteLine("Capacidad de carga: " + capacidadCarga);
        Console.WriteLine("Nivel de combustible: " + nivelCombustible);
        Console.WriteLine("Motor de salto activo: " + motorSaltoActivo);
        Console.WriteLine();

        // ============================
        // Ejercicio 2: Expansión de Memoria (Conversión Implícita)
        // ============================
        short sensoresActivos = 128;
        int registroProcesador = sensoresActivos;
        double precisionTotal = registroProcesador;

        Console.WriteLine("Precision total: " + precisionTotal);
        Console.WriteLine();

        // ============================
        // Ejercicio 3: Ajuste de Energía (Casting Explícito)
        // ============================
        double energiaGenerada = 987.65;
        int energiaLimitada = (int)energiaGenerada;

        Console.WriteLine("Energía generada: " + energiaGenerada);
        Console.WriteLine("Energía limitada: " + energiaLimitada);
        Console.WriteLine();

        // ============================
        // Ejercicio 4: Recepción de Coordenadas (Parse)
        // ============================
        Console.WriteLine("Ingrese la distancia al planeta más cercano:");
        string entradaRadar = Console.ReadLine();
        int distancia = int.Parse(entradaRadar);
        distancia += 100;

        Console.WriteLine("Distancia final con margen: " + distancia);
        Console.WriteLine();

        // ============================
        // Ejercicio 5: Panel de Control (Clase Convert)
        // ============================
        string señalOxigeno = "true";
        bool oxigenoActivo = Convert.ToBoolean(señalOxigeno);

        string temperaturaCabina = "22.8";
        double tempCabina = Convert.ToDouble(temperaturaCabina);

        Console.WriteLine("Oxígeno activo: " + oxigenoActivo);
        Console.WriteLine("Temperatura cabina: " + tempCabina);
        Console.WriteLine();

        // ============================
        // Ejercicio 6: Reporte de Misión (ToString y Formato)
        // ============================
        double velocidadLuz = 299792.458;

        Console.WriteLine("Velocidad (string): " + velocidadLuz.ToString());
        Console.WriteLine("Velocidad formateada: " + velocidadLuz.ToString("N3"));
        Console.WriteLine();

        // ============================
        // Ejercicio 7: Reto Final - Calculadora de Suministros
        // ============================
        Console.WriteLine("Ingrese el precio por galón de Litio:");
        string precioTexto = Console.ReadLine();

        double precio = Convert.ToDouble(precioTexto);
        double impuesto = precio * 0.12;
        double costoTotal = precio + impuesto;

        int costoFinal = (int)costoTotal;

        Console.WriteLine("El costo final de suministro es: " + costoFinal);
        Console.WriteLine();

        // ============================
        // Ejercicio 8 (BONUS): Trifuerza de Zelda
        // ============================
        Console.WriteLine("⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀");
        Console.WriteLine("⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⢀⣀⣀⣀⣀⡀⠀⠀⠀⠀⠀⠀⠀");
        Console.WriteLine("⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⣰⣿⣿⣿⣿⣿⣿⣆⠀⠀⠀⠀⠀⠀⠀");
        Console.WriteLine("⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⢰⣿⣿⣿⣿⣿⣿⣿⣿⡆⠀⠀⠀⠀⠀⠀");
        Console.WriteLine("⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⠀⠀⠀⠀⠀⠀");
        Console.WriteLine("⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠉⠉⠉⠉⠉⠉⠉⠉⠉⠉⠀⠀⠀⠀⠀⠀");
        Console.WriteLine("⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⣀⣀⣀⣀⣀⠀⠀⠀⠀⠀⠀⠀⠀⠀");
        Console.WriteLine("⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⣼⣿⣿⣿⣿⣿⣧⠀⠀⠀⠀⠀⠀⠀⠀");
        Console.WriteLine("⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⢰⣿⣿⣿⣿⣿⣿⣿⡆⠀⠀⠀⠀⠀⠀⠀");
        Console.WriteLine("⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⣿⣿⣿⣿⣿⣿⣿⣿⣿⠀⠀⠀⠀⠀⠀⠀");
        Console.WriteLine("⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠉⠉⠉⠉⠉⠉⠉⠉⠉⠀⠀⠀⠀⠀⠀⠀");

        Console.WriteLine("\n✨ La Trifuerza ilumina tu camino: Poder para luchar, Sabiduría para aprender y Valor para nunca rendirte. ¡Tú eres el héroe de tu propia historia! ✨");

        Console.WriteLine("¿Qué te gustaría o qué harás el 14 de febrero?");
        string respuesta = Console.ReadLine();

        Console.WriteLine("Mensaje de misión: " + respuesta);
    }
}
");

        Console.WriteLine("\n✨ La Trifuerza ilumina tu camino: Poder para luchar, Sabiduría para aprender y Valor para nunca rendirte. ¡Tú eres el héroe de tu propia historia! ✨");

        Console.WriteLine("¿");
        string respuesta = Console.ReadLine();

        Console.WriteLine("Mensaje de misión: " + respuesta);
    }
}
