using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace proyecto_fundametos_de_programacion
{
    internal class Calculos
    {
        // ==========================================
        // CALCULAR ROPA
        // ==========================================
        public static double CalcularRopa(double kilos, int servicio)
        {
            double precioKg = 0;
            switch (servicio)
            {
                case 1:
                    precioKg = 3.5;
                    break;
                case 2:
                    precioKg = 3;
                    break;
                case 3:
                    precioKg = 2;
                    break;
            }
            return kilos * precioKg;
        }

        // ==========================================
        // CALCULAR SABANA
        // ==========================================
        public static double CalcularSabana(int tamano,int cantidad)
        {
            double precio = 0;
            switch (tamano)
            {
                case 1:
                    precio = 10;
                    break;
                case 2:
                    precio = 12;
                    break;
                case 3:
                    precio = 14;
                    break;
                case 4:
                    precio = 18;
                    break;
                case 5:
                    precio = 21;
                    break;
            }
            return precio * cantidad;
        }

        // ==========================================
        // CALCULAR FRAZADA
        // ==========================================
        public static double CalcularFrazada(int tamano,int cantidad)
        {
            double precio = 0;
            switch (tamano)
            {
                case 1:
                    precio = 12;
                    break;
                case 2:
                    precio = 14;
                    break;
                case 3:
                    precio = 18;
                    break;
                case 4:
                    precio = 20;
                    break;
                case 5:
                    precio = 25;
                    break;
            }
            return precio * cantidad;
        }

        // ==========================================
        // CALCULAR FUNDAS
        // ==========================================
        public static double CalcularFundas(int cantidad)
        {
            return cantidad * 4;
        }
        // ==========================================
        // CALCULAR CALZADO
        // ==========================================

        public static double CalcularCalzado(int pares)
        {
            return pares * 10;
        }

        // ==========================================
        // CALCULAR OTROS
        // ==========================================
        public static double CalcularOtros(double kilos, int servicio)
        {
            double precioKg = 0;
            switch (servicio)
            {
                case 1:
                    precioKg = 3.9;
                    break;
                case 2:
                    precioKg = 3.4;
                    break;
                case 3:
                    precioKg = 2.8;
                    break;
            }
            return kilos * precioKg;
        }

        // ==========================================
        // CALCULAR RECARGO URGENTE
        // ==========================================
        public static double CalcularUrgencia(double subtotal)
        {
            return subtotal * 0.08;
        }
    }
}
