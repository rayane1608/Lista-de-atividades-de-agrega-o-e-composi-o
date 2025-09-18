using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace __Empresa_e_Funcionário
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Funcionario funcionario = new Funcionario();
            Empresa empresa = new Empresa();
            empresa.funcionario = funcionario;
            funcionario.Nome = "rayane";
            funcionario.cargo = "ceo";
            empresa.NomeEmpresa = "senai!";
            empresa.exibirEmpresa();

        }
        public class Funcionario
        {
            public string Nome;
            public string cargo;

        }
        public class Empresa
        {
            public string NomeEmpresa;
            public Funcionario funcionario;
            public void exibirEmpresa()
            {
                Console.WriteLine($"O funcionário {funcionario.Nome} trabalha na empresa {NomeEmpresa} o cargo dele é {funcionario.cargo}");
            }
        }
    }
}
