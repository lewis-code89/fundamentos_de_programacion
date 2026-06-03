using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace proyecto_fundametos_de_programacion
{
    internal class Funciones
    {
        /// <summary>
        /// Archivo de texto
        /// </summary>
        public static void GuardarArchivo()
        {
            string contenido = "";

            for (int i = 0; i < Datos.contador; i++)
            {
                contenido +=
                    Datos.id[i] + ";" +
                    Datos.cliente[i] + ";" +
                    Datos.totalGeneral[i] + ";" +
                    Datos.estadoPago[i] + ";" +
                    Datos.montoPagado[i] + ";" +
                    Datos.saldo[i] + ";" +
                    Datos.urgente[i] +
                    Environment.NewLine;
            }

            File.WriteAllText("pedidos.txt", contenido);
        }
        public static void CargarArchivo()
        {
            if (File.Exists("pedidos.txt"))
            {
                string[] lineas = File.ReadAllLines("pedidos.txt");

                Datos.contador = 0;

                foreach (string linea in lineas)
                {
                    if (linea.Trim() != "")
                    {
                        string[] datos = linea.Split(';');

                        int i = Datos.contador;

                        Datos.id[i] = int.Parse(datos[0]);
                        Datos.cliente[i] = datos[1];
                        Datos.totalGeneral[i] = double.Parse(datos[2]);
                        Datos.estadoPago[i] = datos[3];
                        Datos.montoPagado[i] = double.Parse(datos[4]);
                        Datos.saldo[i] = double.Parse(datos[5]);
                        Datos.urgente[i] = bool.Parse(datos[6]);

                        Datos.contador++;
                    }
                }
            }
        }
        // ==========================================
        // VALIDAR S/N
        // ==========================================
        public static string ValidarSN(string mensaje)
        {
            string respuesta;
            Console.Write(mensaje);
            respuesta = Console.ReadLine().ToUpper();
            while (respuesta != "S" && respuesta != "N")
            {
                Console.WriteLine("[!] Error. Ingrese S o N.");
                Console.Write(mensaje);
                respuesta = Console.ReadLine().ToUpper();
            }
            return respuesta;
        }

        // ==========================================
        // VALIDAR TEXTO
        // ==========================================
        public static string ValidarTexto(string mensaje)
        {
            string texto;
            Console.Write(mensaje);
            texto = Console.ReadLine();
            while (texto == "")
            {
                Console.WriteLine("[!] ERROR: No puede estar vacío.");
                Console.Write(mensaje);
                texto = Console.ReadLine();
            }
            return texto;
        }

        // ==========================================
        // VALIDAR ENTERO
        // ==========================================
        public static int ValidarEntero(string mensaje)
        {
            int numero;
            Console.Write(mensaje);
            while (int.TryParse(Console.ReadLine(), out numero) == false || numero < 0)
            {
                Console.WriteLine("[!] ERROR: Ingrese un número válido.");
                Console.Write(mensaje);
            }
            return numero;
        }
        // ==========================================
        // VALIDAR RANGO
        // ==========================================
        public static int ValidarRango(string mensaje, int minimo, int maximo)
        {
            int numero;
            Console.Write(mensaje);
            while (!int.TryParse(Console.ReadLine(), out numero) || numero < minimo|| numero > maximo)
            {
                Console.WriteLine("[!] ERROR: Opción inválida.");
                Console.Write(mensaje);
            }

            return numero;
        }

        // ==========================================
        // VALIDAR DECIMAL
        // ==========================================
        public static double ValidarDouble(string mensaje)
        {
            double numero;
            Console.Write(mensaje);
            while (double.TryParse(Console.ReadLine(), out numero) == false || numero < 0)
            {
                Console.WriteLine("[!] ERROR: Ingrese un número válido.");
                Console.Write(mensaje);
            }
            return numero;
        }
        // ==========================================
        // REGISTRAR PEDIDO
        // ==========================================
        public static void RegistrarPedido()
        {
            Console.Clear();
            int i = Datos.contador;
            double subtotal = 0;
            Console.WriteLine("===== REGISTRAR PEDIDO =====");

            // ======================================
            // ID
            // ======================================
            Datos.id[i] = Datos.contador + 1;

            // ======================================
            // CLIENTE
            // ======================================
            Console.WriteLine("=================================================");
            Datos.cliente[i] = ValidarTexto("Ingrese nombre del cliente: ");
            Console.WriteLine("=================================================");
            string respuesta;

            // ======================================
            // ROPA
            // ======================================
            respuesta = ValidarSN("¿Trae ropa? (S/N): ");
            if (respuesta.ToUpper() == "S")
            {
                double kilos;
                int servicio;
                Console.WriteLine("-------------------------------------------------");
                kilos = ValidarDouble("Ingrese kilos: ");
                Console.WriteLine("-------------------------------------------------");
                Console.WriteLine("TIPO DE SERVICIO");
                Console.WriteLine("1. Lavado + Centrifugado + Secado");
                Console.WriteLine("2. Centrifugado + Secado");
                Console.WriteLine("3. Solo Secado");
                Console.WriteLine("-------------------------------------------------");
                servicio = ValidarRango("Seleccione servicio: ",1,3);
                Console.WriteLine("-------------------------------------------------");
                Console.WriteLine($"Subtotal: {Calculos.CalcularRopa(kilos, servicio)}");
                Datos.totalRopa[i] = Calculos.CalcularRopa(kilos,servicio);
                subtotal = subtotal + Datos.totalRopa[i];
            }

            // ======================================
            // SÁBANAS
            // ======================================
            Console.WriteLine("=================================================");
            respuesta = ValidarSN("¿Trae sabanas? (S/N): ");
            if (respuesta.ToUpper() == "S")
            {
                Console.WriteLine("-------------------------------------------------");
                Console.WriteLine("TAMAÑOS");
                Console.WriteLine("1. 1 Plaza");
                Console.WriteLine("2. 1.5 Plaza");
                Console.WriteLine("3. 2 Plazas");
                Console.WriteLine("4. Queen");
                Console.WriteLine("5. King");
                int tamano;
                int cantidad;
                Console.WriteLine("-------------------------------------------------");
                tamano = ValidarRango("Seleccione tamaño: ",1,5);
                Console.WriteLine("-------------------------------------------------");
                cantidad = ValidarEntero("Cantidad: ");
                Console.WriteLine("-------------------------------------------------");
                Console.WriteLine($"Subtotal: {Calculos.CalcularSabana(tamano,cantidad)}");
                Datos.totalSabana[i] = Calculos.CalcularSabana(tamano,cantidad);
                subtotal = subtotal + Datos.totalSabana[i];
            }

            // ======================================
            // FRAZADAS
            // ======================================
            Console.WriteLine("=================================================");
            respuesta = ValidarSN("¿Trae frazadas? (S/N): ");
            if (respuesta.ToUpper() == "S")
            {
                Console.WriteLine("-------------------------------------------------");
                Console.WriteLine("TAMAÑOS");
                Console.WriteLine("1. 1 Plaza");
                Console.WriteLine("2. 1.5 Plaza");
                Console.WriteLine("3. 2 Plazas");
                Console.WriteLine("4. Queen");
                Console.WriteLine("5. King");
                int tamano;
                int cantidad;
                Console.WriteLine("-------------------------------------------------");
                tamano = ValidarRango("Seleccione tamaño: ",1,5);
                Console.WriteLine("-------------------------------------------------");
                cantidad = ValidarEntero("Cantidad: ");
                Console.WriteLine("-------------------------------------------------");
                Console.WriteLine($"Subtotal: {Calculos.CalcularFrazada(tamano, cantidad)}");
                Datos.totalFrazada[i] = Calculos.CalcularFrazada(tamano,cantidad);
                subtotal = subtotal + Datos.totalFrazada[i];
            }

            // ======================================
            // FUNDAS
            // ======================================
            Console.WriteLine("=================================================");
            respuesta = ValidarSN("¿Trae fundas? (S/N): ");

            if (respuesta.ToUpper() == "S")
            {
                int cantidad;
                Console.WriteLine("-------------------------------------------------");
                cantidad = ValidarEntero("Cantidad de fundas: ");
                Console.WriteLine("-------------------------------------------------");
                Console.WriteLine($"Subtotal: {Calculos.CalcularFundas(cantidad)}");
                Datos.totalFundas[i] = Calculos.CalcularFundas(cantidad);
                subtotal = subtotal + Datos.totalFundas[i];
            }

            // ======================================
            // CALZADO
            // ======================================
            Console.WriteLine("=================================================");
            respuesta = ValidarSN("¿Trae calzado? (S/N): ");
            if (respuesta.ToUpper() == "S")
            {
                int pares;
                Console.WriteLine("-------------------------------------------------");
                pares = ValidarEntero("Cantidad de pares: ");
                Console.WriteLine("-------------------------------------------------");
                Console.WriteLine($"Subtotal: {Calculos.CalcularCalzado(pares)}");
                Datos.totalCalzado[i] = Calculos.CalcularCalzado(pares);
                subtotal = subtotal + Datos.totalCalzado[i];
            }

            // ======================================
            // OTROS
            // ======================================
            Console.WriteLine("=================================================");
            respuesta = ValidarSN("¿Trae otros artículos? (S/N): ");
            if (respuesta.ToUpper() == "S")
            {
                double kilos;
                int servicio;
                Console.WriteLine("-------------------------------------------------");
                kilos = ValidarDouble("Ingrese kilos: ");
                Console.WriteLine("-------------------------------------------------");
                Console.WriteLine("TIPO DE SERVICIO");
                Console.WriteLine("1. Lavado + Centrifugado + Secado");
                Console.WriteLine("2. Centrifugado + Secado");
                Console.WriteLine("3. Solo Secado");
                Console.WriteLine("-------------------------------------------------");
                servicio = ValidarRango("Seleccione servicio: ",1,3);
                Console.WriteLine("-------------------------------------------------");
                Console.WriteLine($"Subtotal: {Calculos.CalcularOtros(kilos,servicio)}");
                Datos.totalOtros[i] = Calculos.CalcularOtros(kilos,servicio);
                subtotal = subtotal + Datos.totalOtros[i];
            }

            // ======================================
            // PEDIDOS URGENTES
            // ======================================
            Console.WriteLine("=================================================");
            respuesta = ValidarSN("¿Pedido urgente? (S/N): ");
            if (respuesta.ToUpper() == "S")
            {
                Console.WriteLine("-------------------------------------------------");
                Console.WriteLine("Se cobrará un 8% adicional por el servicio.");
                Datos.urgente[i] = true;
                Datos.recargo[i] = Calculos.CalcularUrgencia(subtotal);
            }
            else
            {
                Datos.urgente[i] = false;
                Datos.recargo[i] = 0;
            }

            // ======================================
            // TOTAL GENERAL
            // ======================================
            Datos.totalGeneral[i] = subtotal + Datos.recargo[i];

            // ======================================
            // TIPO DE PAGO
            // ======================================
            Console.WriteLine("=================================================");
            Console.WriteLine($"TOTAL: {Datos.totalGeneral[i]}");
            Console.WriteLine("=================================================");
            Console.WriteLine("TIPO DE PAGO");
            Console.WriteLine("1. Pagado");
            Console.WriteLine("2. Pago parcial");
            Console.WriteLine("3. Pendiente");
            int opcionPago;
            Console.WriteLine("-------------------------------------------------");
            opcionPago = ValidarRango("Seleccione opción: ",1,3);

            switch (opcionPago)
            {
                case 1:
                    Datos.estadoPago[i] = "Pagado";
                    Datos.montoPagado[i] = Datos.totalGeneral[i];
                    Datos.saldo[i] = 0;
                    break;
                case 2:
                    Datos.estadoPago[i] = "Pago parcial";
                    Console.WriteLine("-------------------------------------------------");
                    Datos.montoPagado[i] = ValidarDouble("Monto pagado: ");
                    Datos.saldo[i] = Datos.totalGeneral[i] - Datos.montoPagado[i];
                    break;
                case 3:
                    Datos.estadoPago[i] = "Pendiente";
                    Datos.montoPagado[i] = 0;
                    Datos.saldo[i] = Datos.totalGeneral[i];
                    break;
            }
            Console.WriteLine("=================================================");
            // ======================================
            // RESUMEN DEL PEDIDO
            // ======================================
            Console.Clear();
            Console.WriteLine("================================");
            Console.WriteLine("RESUMEN DEL PEDIDO");
            Console.WriteLine("================================");
            Console.WriteLine("Cliente: " + Datos.cliente[i]);
            Console.WriteLine("================================");
            Console.WriteLine("Ropa: S/ " + Datos.totalRopa[i]);
            Console.WriteLine("Sabanas: S/ " + Datos.totalSabana[i]);
            Console.WriteLine("Frazadas: S/ " + Datos.totalFrazada[i]);
            Console.WriteLine("Fundas: S/ " + Datos.totalFundas[i]);
            Console.WriteLine("Calzado: S/ " + Datos.totalCalzado[i]);
            Console.WriteLine("Otros: S/ " + Datos.totalOtros[i]);
            Console.WriteLine("================================");
            Console.WriteLine("Recargo: S/ " + Datos.recargo[i]);
            Console.WriteLine("TOTAL: S/ " + Datos.totalGeneral[i]);
            Console.WriteLine("================================");
            Console.WriteLine("Urgente: " + Datos.urgente[i]);
            Console.WriteLine("Estado de pago: " + Datos.estadoPago[i]);
            Console.WriteLine("Monto pagado: S/ " + Datos.montoPagado[i]);
            Console.WriteLine("================================");
            Console.WriteLine("TOTAL A PAGAR: S/ " + Datos.saldo[i]);
            Datos.contador++;
            GuardarArchivo();
            Console.WriteLine("================================");
            Console.WriteLine("Pedido registrado correctamente.");
            Console.WriteLine("================================");
        }
        // ==========================================
        // MOSTRAR PEDIDOS
        // ==========================================
        public static void MostrarPedidos()
        {
            Console.Clear();
            if (Datos.contador == 0)
            {
                Console.WriteLine("No hay pedidos registrados.");
                return;
            }
            for (int i = 0; i < Datos.contador; i++)
            {
                Console.WriteLine("================================");
                Console.WriteLine("ID: " + Datos.id[i]);
                Console.WriteLine("================================");
                Console.WriteLine("Cliente: " + Datos.cliente[i]);
                Console.WriteLine("================================");
                Console.WriteLine("Ropa: S/ " + Datos.totalRopa[i]);
                Console.WriteLine("Sabanas: S/ " + Datos.totalSabana[i]);
                Console.WriteLine("Frazadas: S/ " + Datos.totalFrazada[i]);
                Console.WriteLine("Fundas: S/ " + Datos.totalFundas[i]);
                Console.WriteLine("Calzado: S/ " + Datos.totalCalzado[i]);
                Console.WriteLine("Otros: S/ " + Datos.totalOtros[i]);
                Console.WriteLine("================================");
                Console.WriteLine("Recargo: S/ " + Datos.recargo[i]);
                Console.WriteLine("Total: S/ " + Datos.totalGeneral[i]);
                Console.WriteLine("================================");
                Console.WriteLine("Estado: " + Datos.estadoPago[i]);
                Console.WriteLine("Pagado: S/ " + Datos.montoPagado[i]);
                Console.WriteLine("================================");
                Console.WriteLine("Total a pagar: S/ " + Datos.saldo[i]);
            }
        }
        // ==========================================
        // BUSCAR PEDIDO
        // ==========================================

        public static void BuscarPedido()
        {
            Console.Clear();
            string nombre;
            bool encontrado = false;
            nombre = ValidarTexto("Ingrese cliente: ");
            for (int i = 0; i < Datos.contador; i++)
            {
                if (Datos.cliente[i].ToUpper().Contains(nombre.ToUpper()))
                {
                    Console.WriteLine("================================");
                    Console.WriteLine("Pedido encontrado");
                    Console.WriteLine("ID: " + Datos.id[i]);
                    Console.WriteLine("Cliente: " + Datos.cliente[i]);
                    Console.WriteLine("Total: S/ " + Datos.totalGeneral[i]);
                    Console.WriteLine("Estado: " + Datos.estadoPago[i]);
                    encontrado = true;
                }
            }
            if (encontrado == false)
            {
                Console.WriteLine("Cliente no encontrado.");
            }
        }
        // ==========================================
        // ELIMINAR PEDIDO
        // ==========================================

        public static void EliminarPedido()
        {
            Console.Clear();
            int codigo;
            bool encontrado = false;
            codigo = ValidarEntero("Ingrese ID a eliminar: ");
            for (int i = 0; i < Datos.contador; i++)
            {
                if (Datos.id[i] == codigo)
                {
                    for (int j = i; j < Datos.contador - 1; j++)
                    {
                        Datos.id[j] = Datos.id[j + 1];
                        Datos.cliente[j] = Datos.cliente[j + 1];
                        Datos.totalRopa[j] = Datos.totalRopa[j + 1];
                        Datos.totalSabana[j] = Datos.totalSabana[j + 1];
                        Datos.totalFrazada[j] = Datos.totalFrazada[j + 1];
                        Datos.totalFundas[j] = Datos.totalFundas[j + 1];
                        Datos.totalCalzado[j] = Datos.totalCalzado[j + 1];
                        Datos.totalOtros[j] = Datos.totalOtros[j + 1];
                        Datos.recargo[j] = Datos.recargo[j + 1];
                        Datos.totalGeneral[j] = Datos.totalGeneral[j + 1];
                        Datos.estadoPago[j] = Datos.estadoPago[j + 1];
                        Datos.montoPagado[j] = Datos.montoPagado[j + 1];
                        Datos.saldo[j] = Datos.saldo[j + 1];
                        Datos.urgente[j] = Datos.urgente[j + 1];
                    }
                    Datos.contador--;
                    GuardarArchivo();
                    encontrado = true;
                    Console.WriteLine("Pedido eliminado.");
                    break;
                }
            }
            if (encontrado == false)
            {
                Console.WriteLine("ID no encontrado.");
            }
        }

        // ==========================================
        // REPORTE GENERAL
        // ==========================================
        public static void ReporteGeneral()
        {
            Console.Clear();
            double ingresos = 0;
            int urgentes = 0;
            for (int i = 0; i < Datos.contador; i++)
            {
                ingresos = ingresos + Datos.totalGeneral[i];
                if (Datos.urgente[i] == true)
                {
                    urgentes++;
                }
            }
            Console.WriteLine("===== REPORTE GENERAL =====");
            Console.WriteLine("================================");
            Console.WriteLine("Pedidos registrados: " + Datos.contador);
            Console.WriteLine("Pedidos urgentes: " + urgentes);
            Console.WriteLine("Ingresos totales: S/ " + ingresos);
        }
    }
}
