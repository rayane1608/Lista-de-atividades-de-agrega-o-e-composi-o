using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercício_10___Cantor_e_Música
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Cantor cantor = new Cantor();
            Musica musica = new Musica();
            musica.cantor = cantor;

            cantor.Nome = "beyonce";
            cantor.Estilomusical = "Hip-Hop/rap";
            musica.Titulo = "Crazy in Love";

            musica.exibirMusica();
        }
        public class Cantor
        {
            public string Nome;
            public string Estilomusical;
        }
        public class Musica
        {
            public string Titulo;
            public Cantor cantor;
            public void exibirMusica()
            {
                Console.WriteLine($"o nome da música é {Titulo} a cantor é {cantor.Nome} que canta {cantor.Estilomusical}");
            }
        }
    }
}
