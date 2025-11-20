using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;

class Program
{
    static void Main(string[] args)
    {
        // Determina el número de "canicas" a procesar. 
        // Si se pasa un argumento, se usa ese número; si no, se usan 3 por defecto.
        int numCanicas = args.Length > 0 ? int.Parse(args[0]) : 3;

        // Lista para almacenar los hilos creados
        List<Thread> hilos = new List<Thread>();

        // Lista para almacenar los resultados: tupla con ID de la canica y tiempo en milisegundos
        List<(int id, long tiempo)> resultados = new List<(int, long)>();

        // Stopwatch para medir el tiempo total del proceso
        Stopwatch tiempoProceso = Stopwatch.StartNew();

        // Objeto para asegurar exclusión mutua al acceder a la lista de resultados
        object lockObj = new object();

        // Crear un hilo por cada canica
        for (int i = 1; i <= numCanicas; i++)
        {
            int id = i; // Necesario para capturar correctamente el valor de i dentro del lambda
            Thread t = new Thread(() =>
            {
                // Stopwatch para medir el tiempo individual de cada hilo
                Stopwatch sw = Stopwatch.StartNew();

                // Simulación de trabajo de cada canica: 50 pasos
                for (int k = 0; k < 50; k++)
                {
                    Thread.Sleep(10); // Simula tiempo de espera
                    // Simulación de cálculo ligero en CPU
                    double x = Math.Sqrt(k * 123.45);
                }

                sw.Stop(); // Detener el cronómetro del hilo individual

                // Bloqueo para evitar conflictos al agregar resultados a la lista compartida
                lock (lockObj)
                {
                    resultados.Add((id, sw.ElapsedMilliseconds));
                }
            });

            t.Start(); // Inicia el hilo
            hilos.Add(t); // Guarda el hilo en la lista
        }

        // Esperar a que todos los hilos terminen (join obligatorio)
        foreach (var t in hilos)
            t.Join();

        tiempoProceso.Stop(); // Detener cronómetro del proceso total

        // Salida de información para que el proceso padre la lea
        Console.WriteLine("PROCESO " + Process.GetCurrentProcess().Id);
        Console.WriteLine("TIEMPO_PROCESO=" + tiempoProceso.ElapsedMilliseconds);

        // Mostrar tiempo individual de cada canica/hilo
        foreach (var r in resultados)
        {
            Console.WriteLine($"CANICA {r.id}={r.tiempo}");
        }
    }
}
