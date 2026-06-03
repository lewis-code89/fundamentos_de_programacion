using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace proyecto_fundametos_de_programacion
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Funciones.CargarArchivo();
            int opcion;

            do
            {
                Console.Clear();
                Console.WriteLine("================================");
                Console.WriteLine(" SISTEMA DE LAVANDERIA VAPORES ");
                Console.WriteLine("================================");
                Console.WriteLine("1. Registrar pedido");
                Console.WriteLine("2. Mostrar pedidos");
                Console.WriteLine("3. Buscar pedido");
                Console.WriteLine("4. Eliminar pedido");
                Console.WriteLine("5. Reporte general");
                Console.WriteLine("6. Salir");
                Console.WriteLine("================================");
                opcion = Funciones.ValidarEntero("Seleccione una opcion: ");
                Console.WriteLine("================================");
                switch (opcion)
                {
                    case 1:
                        Funciones.RegistrarPedido();
                        break;
                    case 2:
                        Funciones.MostrarPedidos();
                        break;
                    case 3:
                        Funciones.BuscarPedido();
                        break;
                    case 4:
                        Funciones.EliminarPedido();
                        break;
                    case 5:
                        Funciones.ReporteGeneral();
                        break;
                    case 6:
                        Console.WriteLine("\nGracias por usar el sistema.");
                        break;
                    default:
                        Console.WriteLine("\n[!] Opcion incorrecta, intente de nuevo...[!]");
                        break;
                }
                if (opcion != 6)
                {
                    Console.WriteLine();
                    Console.Write("Presione una tecla para continuar...");
                    Console.ReadKey();
                }
            } while (opcion != 6);
        }
    }
}
