using System;
using System.Collections.Generic;
using System.Diagnostics;

class Program
{
    static void Main()
    {
        // Número de procesos hijos que vamos a ejecutar
        int numProcesos = 2;

        // Número de canicas que cada proceso hijo procesará
        int canicasPorProceso = 3;

        // Lista para almacenar los resultados de todos los procesos:
        // Tupla con pista (proceso), número de canica y tiempo de procesamiento
        var clasificacion = new List<(string pista, int canica, long tiempo)>();

        // Bucle para crear y ejecutar cada proceso hijo
        for (int i = 0; i < numProcesos; i++)
        {
            Process p = new Process();

            // Configuración del proceso hijo
            p.StartInfo.FileName = "C:\\Users\\CAMPUSFP\\Downloads\\Sergio_Gonzalez_1ªPracticaEvaluacion\\Sergio_Gonzalez_1ªPracticaEvaluacion\\PruebaObjetiva\\ProcesoHijo\\bin\\Debug\\ProcesoHijo.exe";  // Ruta del ejecutable hijo
            p.StartInfo.Arguments = canicasPorProceso.ToString(); // Pasar número de canicas como argumento
            p.StartInfo.RedirectStandardOutput = true; // Redirigir salida estándar para leerla desde aquí
            p.StartInfo.UseShellExecute = false; // Necesario para poder redirigir salida

            p.Start();           // Iniciar el proceso hijo
            p.WaitForExit();     // Esperar a que termine (similar a join en hilos)

            // Leer toda la salida del proceso hijo
            string salida = p.StandardOutput.ReadToEnd();

            // Procesar la salida y agregar resultados a la clasificación
            ProcesarSalida(i, salida, clasificacion);
        }

        // Ordenar la clasificación por tiempo ascendente
        clasificacion.Sort((a, b) => a.tiempo.CompareTo(b.tiempo));

        Console.WriteLine("\n===== CLASIFICACIÓN FINAL =====");

        // Imprimir la clasificación final
        int pos = 1;
        foreach (var item in clasificacion)
        {
            Console.WriteLine($"{pos}. Pista {item.pista} – Canica {item.canica} – {item.tiempo} ms");
            pos++;
        }

        Console.WriteLine("===============================");
    }

    // Función para procesar la salida de cada proceso hijo
    static void ProcesarSalida(int numPista, string salida,
        List<(string pista, int canica, long tiempo)> clasificacion)
    {
        // Asignar nombre de pista basado en el número de proceso
        string pista = "P" + (numPista + 1);

        // Dividir la salida en líneas y analizar solo las que contienen información de canica
        foreach (var linea in salida.Split('\n'))
        {
            if (linea.StartsWith("CANICA"))
            {
                // Extraer número de canica y tiempo de la línea
                var partes = linea.Replace("CANICA ", "").Split('=');
                int canica = int.Parse(partes[0]);
                long tiempo = long.Parse(partes[1]);

                // Agregar resultado a la clasificación
                clasificacion.Add((pista, canica, tiempo));
            }
        }
    }
}
