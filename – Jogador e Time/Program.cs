using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace __Jogador_e_Time
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Jogador jogador = new Jogador();
            Time time = new Time();
            time.jogador = jogador;
            jogador.nome = "PEDRO";
            jogador.função = "goleiro";
            time.NomeTime = "sao paulo";
            time.ExibirNomeTime();
        }
        public class Jogador
        {
            public string nome;
            public string função;
        }
        public class Time
        {
            public string NomeTime;
            public Jogador jogador;

            public void ExibirNomeTime()
            {
                Console.WriteLine($"Nome jogador {jogador.nome} Posição {jogador.função} e o time que joga é {NomeTime}");
            }
        }
    }
    
}
