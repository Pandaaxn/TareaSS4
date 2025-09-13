using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;

namespace TareaSS4
{
    internal class Acciones
    {
        private List<int> edades;

        public Acciones(List<int> edades)
        {
            this.edades = edades;
        }

        public void AgregarEdad()
        {
            Console.Write("Ingrese la edad a agregar: ");
            if (int.TryParse(Console.ReadLine(), out int edad) && edad >= 0)
            {
                edades.Add(edad);
                Console.WriteLine("Edad agregada correctamente.");
            }
            else
            {
                Console.WriteLine("Edad inválida.");
            }
        }

        public void EliminarEdadPorIndice()
        {
            ConsultarEdades();
            Console.Write("Ingrese el índice de la edad a eliminar: ");
            if (int.TryParse(Console.ReadLine(), out int indice) && indice >= 0 && indice < edades.Count)
            {
                edades.RemoveAt(indice);
                Console.WriteLine("Edad eliminada correctamente.");
            }
            else
            {
                Console.WriteLine("Índice inválido.");
            }
        }

        public void EliminarEdadPorValor()
        {
            Console.Write("Ingrese la edad a eliminar: ");
            if (int.TryParse(Console.ReadLine(), out int valor))
            {
                if (edades.Remove(valor))
                    Console.WriteLine("Edad eliminada correctamente.");
                else
                    Console.WriteLine("Edad no encontrada.");
            }
            else
            {
                Console.WriteLine("Valor inválido.");
            }
        }

        public void ActualizarEdad()
        {
            ConsultarEdades();
            Console.Write("Ingrese el índice de la edad a actualizar: ");
            if (int.TryParse(Console.ReadLine(), out int indice) && indice >= 0 && indice < edades.Count)
            {
                Console.Write("Ingrese la nueva edad: ");
                if (int.TryParse(Console.ReadLine(), out int nuevaEdad) && nuevaEdad >= 0)
                {
                    edades[indice] = nuevaEdad;
                    Console.WriteLine("Edad actualizada correctamente.");
                }
                else
                {
                    Console.WriteLine("Edad inválida.");
                }
            }
            else
            {
                Console.WriteLine("Índice inválido.");
            }
        }

        public void ConsultarEdades()
        {
            Console.WriteLine("\nEdades registradas:");
            for (int i = 0; i < edades.Count; i++)
            {
                Console.WriteLine($"{i}: {edades[i]}");
            }
            if (edades.Count == 0)
                Console.WriteLine("No hay edades registradas.");
        }

        public void OrdenarEdades()
        {
            edades.Sort();
            Console.WriteLine("Lista ordenada de menor a mayor:");
            ConsultarEdades();
        }

        public int CalcularSuma()   
        {
            return edades.Sum();
        }

        public double CalcularPromedio()
        {
            if (edades.Count == 0)
                return 0;
            return edades.Average();
        }

        public void ExportarEdades()
        {
            string ruta = "edades.txt";
            try
            {
                File.WriteAllLines(ruta, edades.ConvertAll(e => e.ToString()));
                Console.WriteLine($"Lista exportada correctamente a {ruta}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al exportar: {ex.Message}");
            }
        }
    }
}
