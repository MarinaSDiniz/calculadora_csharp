using System.Collections.Generic;

namespace Projeto
{
    class Menu
    {
        static List<Livro> livros = new List<Livro>();
        public static void CadastrarLivro()
        {

            Console.WriteLine("\n===== CADASTRAR LIVRO =====");
            Console.Write("Digite o título do livro: ");
            string titulo = Console.ReadLine() ?? string.Empty;
            Console.Write("Digite o autor do livro: ");
            string autor = Console.ReadLine() ?? string.Empty;
            Console.Write("Informe o ISBN do livro: ");
            string isbn = Console.ReadLine() ?? string.Empty;
            Console.Write("Disponibilidade (true/false):");
            bool disponivel = bool.Parse(Console.ReadLine() ?? "false");

            Console.WriteLine("\nLivro cadastrado com sucesso!");

            Livro livro = new Livro(titulo, autor, isbn, disponivel);
            livros.Add(livro);
        }

        public static void ListarLivros()
        {
            Console.WriteLine("\n===== LISTA DE LIVROS =====");

            if (livros.Count == 0)
            {
                Console.WriteLine("Nenhum livro cadastrado.");
                return;
            }

            foreach (Livro livro in livros)
            {
                Console.WriteLine($"Título: {livro.Titulo}, Autor: {livro.Autor}, ISBN: {livro.ISBN}, Disponível: {livro.Disponivel}");
            }
        }

        public static void BuscarLivro()
        {
            Console.WriteLine("\n===== BUSCAR LIVRO =====");
            Console.Write("Digite o título do livro: ");
            string titulo = Console.ReadLine() ?? string.Empty;

            Livro livroEncontrado = livros.Find(l => l.Titulo.Equals(titulo, StringComparison.OrdinalIgnoreCase));

            if (livroEncontrado != null)
            {
                Console.WriteLine($"Título: {livroEncontrado.Titulo}, Autor: {livroEncontrado.Autor}, ISBN: {livroEncontrado.ISBN}, Disponível: {livroEncontrado.Disponivel}");
            }
            else
            {
                Console.WriteLine("Livro não encontrado.");
            }
        }

        public static void EmprestarLivro()
        {
            Console.WriteLine("\n===== EMPRÉSTIMO DE LIVRO =====");
            Console.Write("Digite o título do livro: ");
            string titulo = Console.ReadLine() ?? string.Empty;

            Livro livroEncontrado = livros.Find(l => l.Titulo.Equals(titulo, StringComparison.OrdinalIgnoreCase));

            if (livroEncontrado != null)
            {
                if (livroEncontrado.Disponivel)
                {
                    livroEncontrado.Disponivel = false;
                    Console.WriteLine("Livro emprestado com sucesso!");
                }
                else
                {
                    Console.WriteLine("Livro indisponível para empréstimo.");
                }
            }
            else
            {
                Console.WriteLine("Livro não encontrado.");
            }
        }

        public static void DevolverLivro()
        {
            Console.WriteLine("\n===== DEVOLUÇÃO DE LIVRO =====");
            Console.Write("Digite o título do livro: ");
            string titulo = Console.ReadLine() ?? string.Empty;

            Livro livroEncontrado = livros.Find(l => l.Titulo.Equals(titulo, StringComparison.OrdinalIgnoreCase));

            if (livroEncontrado != null)
            {
                if (!livroEncontrado.Disponivel)
                {
                    livroEncontrado.Disponivel = true;
                    Console.WriteLine("Livro devolvido com sucesso!");
                }
                else
                {
                    Console.WriteLine("Este livro não estava emprestado.");
                }
            }
            else
            {
                Console.WriteLine("Livro não encontrado.");
            }
        }
    }
}