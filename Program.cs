using System;
using System.Collections.Generic;

namespace PracticaOrdenamientos
{
    // Modelo para el Ejercicio 1
    public class Libro
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = "";
        public string Autor { get; set; } = "";
    }

    // Estructura para recolectar métricas
    public struct Metrics
    {
        public long Comparisons;   // Comparaciones
        public long SwapsOrMoves;  // Intercambios (Bubble/Selection) o Movimientos (Insertion)

        public void Reset()
        {
            Comparisons = 0;
            SwapsOrMoves = 0;
        }

        public override string ToString()
        {
            return $"Comparaciones: {Comparisons}, Intercambios/Movimientos: {SwapsOrMoves}";
        }
    }

    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            
            // EJERCICIO 1: Bubble Sort (Libros por Título)
            
            Console.WriteLine("EJERCICIO 1: Bubble Sort - Ordenar Libros por Título\n");

            var libros = new List<Libro>
            {
                new Libro { Id = 1, Titulo = "El señor de los anillos", Autor = "J. R. R. Tolkien" },
                new Libro { Id = 2, Titulo = "Cien años de soledad", Autor = "Gabriel García Márquez" },
                new Libro { Id = 3, Titulo = "Don Quijote de la Mancha", Autor = "Miguel de Cervantes" },
                new Libro { Id = 4, Titulo = "Rayuela", Autor = "Julio Cortázar" },
                new Libro { Id = 5, Titulo = "La sombra del viento", Autor = "Carlos Ruiz Zafón" }
            };

            var mBubble = new Metrics();
            BubbleSortLibrosPorTitulo(libros, ref mBubble, mostrarCadaPasada: true);

            Console.WriteLine("\nResultado final de Bubble Sort:");
            PrintLibros(libros);
            Console.WriteLine($"Métricas Bubble Sort -> {mBubble}\n");

            
            // EJERCICIO 2: Selection Sort (Precios)
            
            Console.WriteLine("EJERCICIO 2: Selection Sort - Inventario por Precio (RD$)\n");

            int[] precios = { 250, 120, 75, 300, 100, 180, 90, 220 };
            var mSelection = new Metrics();
            SelectionSort(precios, ref mSelection, imprimirMinIndex: true);

            Console.WriteLine("\nResultado final de Selection Sort:");
            PrintArray(precios);
            Console.WriteLine($"Métricas Selection Sort -> {mSelection}\n");
          
            // EJERCICIO 3: Insertion Sort (Tiempos de llegada)
            
            Console.WriteLine("EJERCICIO 3: Insertion Sort - Lista de Llegadas (segundos)\n");

            int[] tiemposLlegada = { 58, 54, 60, 52, 57, 56, 59 };
            var mInsertion = new Metrics();
            InsertionSort(tiemposLlegada, ref mInsertion, mostrarCadaInsercion: true);

            Console.WriteLine("\nResultado final de Insertion Sort:");
            PrintArray(tiemposLlegada);
            Console.WriteLine($"Metricas Insertion Sort -> {mInsertion}\n");          
            Console.ReadKey();
        }

        
        // EJERCICIO 1: Bubble Sort para libros (comparando títulos)
        
        static void BubbleSortLibrosPorTitulo(List<Libro> libros, ref Metrics metrics, bool mostrarCadaPasada = true)
        {
            metrics.Reset();
            int n = libros.Count;
            Console.WriteLine("Lista original:");
            PrintLibros(libros);
            Console.WriteLine();

            for (int i = 0; i < n - 1; i++)
            {
                bool huboIntercambio = false;

                for (int j = 0; j < n - 1 - i; j++)
                {
                    // Comparación de cadenas (títulos)
                    metrics.Comparisons++;
                    int cmp = string.Compare(libros[j].Titulo, libros[j + 1].Titulo, StringComparison.CurrentCultureIgnoreCase);
                    if (cmp > 0)
                    {
                        // Intercambio
                        var temp = libros[j];
                        libros[j] = libros[j + 1];
                        libros[j + 1] = temp;

                        metrics.SwapsOrMoves++;
                        huboIntercambio = true;
                    }
                }

                if (mostrarCadaPasada)
                {
                    Console.WriteLine($"Pasada {i + 1}:");
                    PrintLibros(libros);
                    Console.WriteLine();
                }

                // Optimización: si no hubo intercambio, ya está ordenado
                if (!huboIntercambio) break;
            }
        }

        
        // EJERCICIO 2: Selection Sort (enteros)
        
        static void SelectionSort(int[] arr, ref Metrics metrics, bool imprimirMinIndex = true)
        {
            metrics.Reset();
            Console.WriteLine("Arreglo original:");
            PrintArray(arr);
            Console.WriteLine();

            int n = arr.Length;
            for (int i = 0; i < n - 1; i++)
            {
                int minIndex = i;

                // Buscar el mínimo en arr[i..n-1]
                for (int j = i + 1; j < n; j++)
                {
                    metrics.Comparisons++;
                    if (arr[j] < arr[minIndex])
                        minIndex = j;
                }

                if (imprimirMinIndex)
                {
                    Console.WriteLine($"Iteracion {i + 1}: indice mínimo encontrado = {minIndex}, valor = {arr[minIndex]}");
                }

                // Intercambiar si corresponde
                if (minIndex != i)
                {
                    Swap(arr, i, minIndex);
                    metrics.SwapsOrMoves++;
                }

                // Mostrar estado del arreglo tras la iteración
                PrintArray(arr);
                Console.WriteLine();
            }
        }

        
        // EJERCICIO 3: Insertion Sort (enteros)
        
        static void InsertionSort(int[] arr, ref Metrics metrics, bool mostrarCadaInsercion = true)
        {
            metrics.Reset();
            Console.WriteLine("Secuencia de llegadas (entrada):");
            PrintArray(arr);
            Console.WriteLine();

            for (int i = 1; i < arr.Length; i++)
            {
                int key = arr[i];
                int j = i - 1;

                // Mover elementos mayores que key una posición adelante
                while (j >= 0)
                {
                    metrics.Comparisons++;
                    if (arr[j] > key)
                    {
                        arr[j + 1] = arr[j];  // desplazamiento
                        metrics.SwapsOrMoves++;
                        j--;
                    }
                    else
                    {
                        break;
                    }
                }

                // Colocar la key en su posición
                if (arr[j + 1] != key)
                {
                    arr[j + 1] = key;
                    metrics.SwapsOrMoves++; // cuenta la inserción/colocación final como un movimiento
                }

                if (mostrarCadaInsercion)
                {
                    Console.WriteLine($"Inserción #{i} (key = {key}):");
                    PrintArray(arr);
                    Console.WriteLine();
                }
            }
        }

        
        // Utilidades
        
        static void Swap(int[] arr, int i, int j)
        {
            int t = arr[i]; arr[i] = arr[j]; arr[j] = t;
        }

        static void PrintArray(int[] arr)
        {
            Console.WriteLine($"[{string.Join(", ", arr)}]");
        }

        static void PrintLibros(List<Libro> libros)
        {
            foreach (var l in libros)
            {
                Console.WriteLine($"Id={l.Id}, Título=\"{l.Titulo}\", Autor={l.Autor}");
            }
        }
    }
}
