namespace Projeto
{
    class Program
    {
        static void Main(string[] args)
        {
            int opcao = 0;

            do
            {
                Console.WriteLine("*===================================================*");
                Console.WriteLine("SEJA BEM-VINDO AO MENU DO SISTEMA DA BIBLIOTECA");
                Console.WriteLine("*===================================================*");

                Console.WriteLine("\nPressione qualquer tecla para continuar...");
                Console.ReadKey();

                Console.Clear();

                Console.WriteLine("*===================================================*");
                Console.WriteLine("MENU DE OPÇÕES");
                Console.WriteLine("*===================================================*");
                Console.WriteLine("1 - Cadastrar Livro");
                Console.WriteLine("2 - Listar Livros");
                Console.WriteLine("3 - Buscar Livro");
                Console.WriteLine("4 - Empréstimo de Livro");
                Console.WriteLine("5 - Devolução de Livro");
                Console.WriteLine("0 - Sair");

                Console.Write("\nEscolha uma opção: ");
                opcao = int.Parse(Console.ReadLine() ?? "0");

                switch (opcao)
                {
                    case 1:
                        Menu.CadastrarLivro();
                        break;
                    case 2:
                        Menu.ListarLivros();
                        break;
                    case 3:
                        Menu.BuscarLivro();
                        break;
                    case 4:
                        Menu.EmprestarLivro();
                        break;
                    case 5:
                        Menu.DevolverLivro();
                        break;
                    case 0:
                        Console.WriteLine("\nSaindo do sistema...");
                        Console.WriteLine("Pressione qualquer tecla para sair.");
                        Console.ReadKey();
                        Console.WriteLine("\nSistema encerrado, obrigado por utilizar!");
                        break;
                }

            } while (opcao != 0);
        }
    }
}