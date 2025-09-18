using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace __Médico_e_Paciente
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Medico medico = new Medico();
            Paciente paciente = new Paciente();
            paciente.medico = medico;
            paciente.nomePAC = "vitoria";
            medico.nome = "maria";
            medico.especialidade = "generalista ";
            paciente.ExibirNomePa();
        }
        public class Medico
        {
            public string nome;
            public string especialidade;
        }
        public class Paciente
        {
            public string nomePAC;
            public Medico medico;

            public void ExibirNomePa()
            {
                Console.WriteLine($"O nome do medico :{medico.nome} ele é especialista em {medico.especialidade} e o paciente é {nomePAC}");

            }
        }
    }
}
