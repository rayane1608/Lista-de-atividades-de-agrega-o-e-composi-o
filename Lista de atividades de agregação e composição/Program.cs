using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lista_de_atividades_de_agregação_e_composição
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Livro livro = new Livro();
            Autor autor = new Autor();

            autor.nome = "Antoine de Saint-Exupéry";
            autor.nacionalidade = "francês";

            livro.titulo = "pequeno principe";
            livro.autor = autor;

            livro.ExibirLivro();
        }
    }

    public class Autor
    {
        public string nome;
        public string nacionalidade;
    }

    public class Livro
    {
        public string titulo;
        public Autor autor;

        public void ExibirLivro()
        {
            Console.WriteLine($"Livro: {titulo} - Autor: {autor.nome} - Nacionalidade: {autor.nacionalidade} ");

        }
    }
}
    

