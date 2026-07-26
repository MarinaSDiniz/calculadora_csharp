using System;

namespace Projeto
{
    class Program
    {
        static void Main(string[] args)
        {
            int opcao;

            do
            {
                Console.Clear();

                Console.WriteLine("*---------------------------------*");
                Console.WriteLine("Menu da Calculadora Simples");
                Console.WriteLine("*---------------------------------*");

                Console.WriteLine("1 - Somar");
                Console.WriteLine("2 - Subtrair");
                Console.WriteLine("3 - Multiplicar");
                Console.WriteLine("4 - Dividir");
                Console.WriteLine("5 - Potência");
                Console.WriteLine("6 - Raiz Quadrada");
                Console.WriteLine("7 - Histórico");
                Console.WriteLine("0 - Sair");

                Console.Write("\nEscolha uma opção: ");

                if (!int.TryParse(Console.ReadLine(), out opcao))
                {
                    Console.WriteLine("Opção inválida!");
                    Console.ReadKey();
                    continue;
                }

                if (opcao == 0)
                    break;

                double n1 = 0;
                double n2 = 0;
                double resultado = 0;

                switch (opcao)
                {
                    case 1:
                        n1 = LerNumero("Primeiro número: ");
                        n2 = LerNumero("Segundo número: ");

                        resultado = Calculadora.Somar(n1, n2);

                        Console.WriteLine($"\nResultado: {resultado}");

                        Calculadora.AdicionarHistorico($"{n1} + {n2} = {resultado}");
                        break;

                    case 2:
                        n1 = LerNumero("Primeiro número: ");
                        n2 = LerNumero("Segundo número: ");

                        resultado = Calculadora.Subtrair(n1, n2);

                        Console.WriteLine($"\nResultado: {resultado}");

                        Calculadora.AdicionarHistorico($"{n1} - {n2} = {resultado}");
                        break;

                    case 3:
                        n1 = LerNumero("Primeiro número: ");
                        n2 = LerNumero("Segundo número: ");

                        resultado = Calculadora.Multiplicar(n1, n2);

                        Console.WriteLine($"\nResultado: {resultado}");

                        Calculadora.AdicionarHistorico($"{n1} × {n2} = {resultado}");
                        break;

                    case 4:
                        n1 = LerNumero("Primeiro número: ");
                        n2 = LerNumero("Segundo número: ");

                        try
                        {
                            resultado = Calculadora.Dividir(n1, n2);

                            Console.WriteLine($"\nResultado: {resultado}");

                            Calculadora.AdicionarHistorico($"{n1} ÷ {n2} = {resultado}");
                        }
                        catch (DivideByZeroException ex)
                        {
                            Console.WriteLine(ex.Message);
                        }

                        break;

                    case 5:
                        n1 = LerNumero("Base: ");
                        n2 = LerNumero("Expoente: ");

                        resultado = Calculadora.Potencia(n1, n2);

                        Console.WriteLine($"\nResultado: {resultado}");

                        Calculadora.AdicionarHistorico($"{n1}^{n2} = {resultado}");
                        break;

                    case 6:
                        n1 = LerNumero("Número: ");

                        resultado = Calculadora.RaizQuadrada(n1);

                        Console.WriteLine($"\nResultado: {resultado}");

                        Calculadora.AdicionarHistorico($"√{n1} = {resultado}");
                        break;

                    case 7:
                        Calculadora.Historico();
                        break;

                    default:
                        Console.WriteLine("Opção inválida!");
                        break;
                }

                Console.WriteLine("\nPressione qualquer tecla para continuar...");
                Console.ReadKey();

            } while (true);

            Console.WriteLine("Obrigado por utilizar a calculadora!");
        }

        static double LerNumero(string mensagem)
        {
            double numero;

            while (true)
            {
                Console.Write(mensagem);

                if (double.TryParse(Console.ReadLine(), out numero))
                    return numero;

                Console.WriteLine("Digite um número válido.");
            }
        }
    }
}