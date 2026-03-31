using System;
using System.Collections.Generic;

public class GrafoVuelos
{
    // Usamos un diccionario de diccionarios para representar la lista de adyacencia.
    // Esto nos permite acceder a los vecinos de cada ciudad rápidamente y almacenar el costo.
    private Dictionary<string, Dictionary<string, int>> grafo;

    public GrafoVuelos()
    {
        grafo = new Dictionary<string, Dictionary<string, int>>();
    }

    public void AgregarVuelo(string origen, string destino, int costo)
    {
        // Agrega un vuelo directo (arista ponderada) al grafo.
        if (!grafo.ContainsKey(origen))
        {
            grafo[origen] = new Dictionary<string, int>();
        }
        // Asignamos el costo. Si el vuelo ya existe, se sobrescribirá (lo cual puede ser deseado para el vuelo más barato).
        grafo[origen][destino] = costo;
    }

    public void MostrarTodosLosVuelos()
    {
        // Muestra una lista legible de todos los vuelos cargados.
        Console.WriteLine("\n--- Base de Datos de Vuelos ---");
        if (grafo.Count == 0)
        {
            Console.WriteLine("No hay vuelos cargados en la base de datos.");
            return;
        }

        Console.WriteLine($"{"Origen",-15} -> {"Destino",-15} : Costo");
        Console.WriteLine(new string('-', 40));
        
        foreach (var origen in grafo)
        {
            foreach (var destinoInfo in origen.Value)
            {
                Console.WriteLine($"{origen.Key,-15} -> {destinoInfo.Key,-15} : ${destinoInfo.Value}");
            }
        }
        Console.WriteLine(new string('-', 40) + "\n");
    }

    public (List<string> ruta, int costo, string error) EncontrarRutaMasBarata(string origen, string destino)
    {
        // Implementa el algoritmo de Dijkstra para encontrar la ruta más barata.
        if (!grafo.ContainsKey(origen))
        {
            return (null, int.MaxValue, $"La ciudad de origen '{origen}' no está en la base de datos.");
        }

        // Verificaremos si el destino existe como clave o destino en alguna lista de adyacencia.
        HashSet<string> allDestinos = new HashSet<string>();
        foreach (var neighbors in grafo.Values)
        {
            foreach (var dest in neighbors.Keys)
            {
                allDestinos.Add(dest);
            }
        }
        
        if (!grafo.ContainsKey(destino) && !allDestinos.Contains(destino))
        {
            return (null, int.MaxValue, $"La ciudad de destino '{destino}' no está en la base de datos.");
        }

        // Cola de prioridad: almacena elementos con su prioridad (costo acumulado). Disponible a partir de .NET 6.
        PriorityQueue<string, int> colaPrioridad = new PriorityQueue<string, int>();
        colaPrioridad.Enqueue(origen, 0);

        // Diccionario para almacenar el costo mínimo a cada ciudad
        Dictionary<string, int> costosMinimos = new Dictionary<string, int>();
        // Diccionario para rastrear el camino (nodo padre)
        Dictionary<string, string> padres = new Dictionary<string, string>();

        costosMinimos[origen] = 0;

        while (colaPrioridad.Count > 0)
        {
            // Extrae la ciudad con el costo mínimo acumulado
            if (!colaPrioridad.TryDequeue(out string ciudadActual, out int costoActual))
                break;

            int costoMinimoConocido = costosMinimos.ContainsKey(ciudadActual) ? costosMinimos[ciudadActual] : int.MaxValue;

            // Si ya encontramos un camino más corto a esta ciudad, ignoramos
            if (costoActual > costoMinimoConocido)
                continue;

            // Si llegamos al destino, podemos detenernos
            if (ciudadActual == destino)
                break;

            // Explora los vecinos de la ciudad actual
            if (grafo.ContainsKey(ciudadActual))
            {
                foreach (var vecinoInfo in grafo[ciudadActual])
                {
                    string vecino = vecinoInfo.Key;
                    int costoVuelo = vecinoInfo.Value;
                    int nuevoCosto = costoActual + costoVuelo;

                    int costoVecinoConocido = costosMinimos.ContainsKey(vecino) ? costosMinimos[vecino] : int.MaxValue;

                    // Si el nuevo costo es menor que el costo mínimo conocido, actualizamos
                    if (nuevoCosto < costoVecinoConocido)
                    {
                        costosMinimos[vecino] = nuevoCosto;
                        padres[vecino] = ciudadActual;
                        colaPrioridad.Enqueue(vecino, nuevoCosto);
                    }
                }
            }
        }

        // Reconstrucción del camino
        int costoTotal = costosMinimos.ContainsKey(destino) ? costosMinimos[destino] : int.MaxValue;
        if (costoTotal == int.MaxValue)
        {
            return (null, int.MaxValue, $"No se encontró ruta de '{origen}' a '{destino}'.");
        }

        List<string> ruta = new List<string>();
        string nodoActual = destino;
        
        while (nodoActual != null)
        {
            ruta.Add(nodoActual);
            padres.TryGetValue(nodoActual, out nodoActual);
        }
        
        ruta.Reverse(); // Invertimos el camino de destino a origen

        return (ruta, costoTotal, null);
    }
}

// --- Main/Programa Principal para Demostración ---
class Program
{
    static void Main(string[] args)
    {
        // 1. Crear el grafo
        GrafoVuelos miGrafoVuelos = new GrafoVuelos();

        // 2. Cargar datos simulados (la "base de datos")
        var vuelosData = new List<(string origen, string destino, int costo)>
        {
            ("Quito", "Guayaquil", 70),
            ("Quito", "Cuenca", 120),
            ("Quito", "Manta", 90),
            ("Guayaquil", "Cuenca", 60),
            ("Guayaquil", "Manta", 80),
            ("Guayaquil", "Loja", 150),
            ("Cuenca", "Loja", 80),
            ("Manta", "Galápagos", 250),
            ("Galápagos", "Quito", 220),
            ("Galápagos", "Guayaquil", 190),
            ("Coca", "Quito", 110)
        };

        foreach (var (origen, destino, costo) in vuelosData)
        {
            miGrafoVuelos.AgregarVuelo(origen, destino, costo);
        }

        // 3. Funciones de reportería: Visualizar base de datos
        miGrafoVuelos.MostrarTodosLosVuelos();

        // 4. Funciones de reportería: Consultar vuelo más barato
        Console.WriteLine("--- Consultas de Vuelos Más Baratos ---");

        void EjecutarConsulta(string origen, string destino)
        {
            Console.WriteLine($"Buscando ruta más barata de '{origen}' a '{destino}'...");
            var resultado = miGrafoVuelos.EncontrarRutaMasBarata(origen, destino);
            
            if (resultado.error != null)
            {
                Console.WriteLine($"Error: {resultado.error}\n");
            }
            else
            {
                Console.WriteLine("Vuelo más barato encontrado:");
                Console.WriteLine($"  Ruta: {string.Join(" -> ", resultado.ruta)}");
                Console.WriteLine($"  Costo Total: ${resultado.costo}\n");
            }
        }

        // Ejemplo 1: Ruta con una escala
        EjecutarConsulta("Quito", "Loja"); // Debería ser Quito -> Guayaquil -> Loja o Quito -> Guayaquil -> Cuenca -> Loja
        
        // Ejemplo 2: Ruta directa es más barata
        EjecutarConsulta("Quito", "Manta");
        
        // Ejemplo 3: No hay ruta
        EjecutarConsulta("Manta", "Loja");
        
        // Ejemplo 4: Origen o destino no existe
        EjecutarConsulta("Zamora", "Quito");
        
        // Ejemplo 5: Ruta de ida y vuelta con varias escalas
        EjecutarConsulta("Galápagos", "Cuenca"); // Debería ser Galápagos -> Guayaquil -> Cuenca
    }
}