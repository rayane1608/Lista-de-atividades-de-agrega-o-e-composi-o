using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercício_8___Motorista_e_Carro
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Carro carro = new Carro();
            Motorista motorista = new Motorista();
            carro.motorista = motorista;

            motorista.Nome = "bento";
            motorista.CNH = 1029384756;
            carro.Modelo = "gol";
            carro.exibirCarro();

        }
        public class Motorista
        {
            public string Nome;
            public double CNH;
        }
        public class Carro
        {
            public string Modelo;
            public Motorista motorista;
            public void exibirCarro()
            {
                Console.WriteLine($"O motorista do carro é {motorista.Nome} dirige o carro modelo {Modelo} e tem a CNH {motorista.CNH}");
            }
        }
    }
}
