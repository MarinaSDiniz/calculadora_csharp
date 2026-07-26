namespace Projeto
{
    class Livro
    {
        public string Titulo { get; set; }
        public string Autor { get; set; }
        public string ISBN { get; set; }
        public bool Disponivel { get; set; }

        public Livro(string titulo, string autor, string isbn, bool disponivel)
        {
            Titulo = titulo;
            Autor = autor;
            ISBN = isbn;
            Disponivel = disponivel;
        }
    }
}
