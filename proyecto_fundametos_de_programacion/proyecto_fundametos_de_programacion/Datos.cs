using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace proyecto_fundametos_de_programacion
{
    internal class Datos
    {
        // ==========================================
        // VARIABLES GENERALES
        // ==========================================

        // Cantidad máxima de pedidos
        public static int MAX = 100;

        // Contador de pedidos registrados
        public static int contador = 0;

        // ==========================================
        // VECTORES PRINCIPALES
        // ==========================================
        public static int[] id = new int[MAX];
        public static string[] cliente = new string[MAX];

        // ==========================================
        // TOTALES POR TIPO DE PRENDA
        // ==========================================
        public static double[] totalRopa = new double[MAX];
        public static double[] totalSabana = new double[MAX];
        public static double[] totalFrazada = new double[MAX];
        public static double[] totalFundas = new double[MAX];
        public static double[] totalCalzado = new double[MAX];
        public static double[] totalOtros = new double[MAX];

        // ==========================================
        // PEDIDO URGENTE
        // ==========================================
        public static bool[] urgente = new bool[MAX];
        public static double[] recargo = new double[MAX];

        // ==========================================
        // TOTAL FINAL
        // ==========================================
        public static double[] totalGeneral = new double[MAX];

        // ==========================================
        // DATOS DE PAGO
        // ==========================================
        public static string[] estadoPago = new string[MAX];
        public static double[] montoPagado = new double[MAX];
        public static double[] saldo = new double[MAX];
    }
}
