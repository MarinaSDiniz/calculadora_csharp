using System;
using System.Collections.Generic;
using Math = System.Math;

namespace Projeto
{
    class Calculadora
    {
        private static List<string> historico = new();

        public static double Somar(double n1, double n2)
        {
            return n1 + n2;
        }

        public static double Subtrair(double n1, double n2)
        {
            return n1 - n2;
        }

        public static double Multiplicar(double n1, double n2)
        {
            return n1 * n2;
        }

        public static double Dividir(double n1, double n2)
        {
            if (n2 == 0)
                throw new DivideByZeroException("Não é possível dividir por zero.");

            return n1 / n2;
        }

        public static double Potencia(double n1, double n2)
        {
            return Math.Pow(n1, n2);
        }

        public static double RaizQuadrada(double n1)
        {
            return Math.Sqrt(n1);
        }

        public static void AdicionarHistorico(string operacao)
        {
            historico.Add(operacao);
        }

        public static void Historico()
        {
            Console.WriteLine("\n===== HISTÓRICO =====");

            if (historico.Count == 0)
            {
                Console.WriteLine("Nenhuma operação realizada.");
                return;
            }

            foreach (string operacao in historico)
            {
                Console.WriteLine(operacao);
            }
        }
    }
}