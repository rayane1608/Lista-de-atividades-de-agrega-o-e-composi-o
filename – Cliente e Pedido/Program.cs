using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace __Cliente_e_Pedido
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Cliente cliente = new Cliente();
            NumeroCliente Numcl = new NumeroCliente();
            Numcl.clinti = cliente;
            cliente.CPF = "123456789";
            Numcl.Nume = 29384756;
            cliente.nome = "olivia";
            Numcl.ExibirCliente();

        }
    }
    public class Cliente
    {
        public string nome;
        public string CPF;
    }
    public class NumeroCliente
    {
        public Cliente clinti;
        public int Nume;

        public void ExibirCliente()

        {
            Console.WriteLine($"O nome do cliente é {clinti.nome}, o seu cpf é {clinti.CPF} e seu número de cliente é {Nume}");
        }
    }
    
}
