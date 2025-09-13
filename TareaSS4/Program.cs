using System;
using System.Collections.Generic;

namespace TareaSS4
{
    internal class Program
    {   
        static List<int> edades = new List<int>();

        static void Main(string[] args)
        {
            Acciones acciones = new Acciones(edades);
            while (true)
            {
                Console.WriteLine("\n--- Menú de Edades ---");
                Console.WriteLine("1. Agregar edad");
                Console.WriteLine("2. Eliminar edad por índice");
                Console.WriteLine("3. Eliminar edad por valor");
                Console.WriteLine("4. Actualizar edad");
                Console.WriteLine("5. Consultar todas las edades");
                Console.WriteLine("6. Ordenar lista de menor a mayor");
                Console.WriteLine("7. Calcular suma de edades");
                Console.WriteLine("8. Calcular promedio de edades");
                Console.WriteLine("9. Exportar lista a archivo");
                Console.WriteLine("0. Salir");
                Console.Write("Seleccione una opción: ");
                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        acciones.AgregarEdad();
                        break;
                    case "2":
                        acciones.EliminarEdadPorIndice();
                        break;
                    case "3":
                        acciones.EliminarEdadPorValor();
                        break;
                    case "4":
                        acciones.ActualizarEdad();
                        break;
                    case "5":
                        acciones.ConsultarEdades();
                        break;
                    case "6":
                        acciones.OrdenarEdades();
                        break;
                    case "7":
                        acciones.CalcularSuma();
                        break;
                    case "8":
                        acciones.CalcularPromedio();
                        break;
                    case "9":
                        acciones.ExportarEdades();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Opción no válida.");
                        break;
                }
            }
        }
    }
}
