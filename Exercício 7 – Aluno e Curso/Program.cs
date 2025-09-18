using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercício_7___Aluno_e_Curso
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Aluno alun = new Aluno();
            NomeCurso Nomecurs = new NomeCurso();
            Nomecurs.alun = alun;
            alun.nome = "amanda";
            alun.Matricula = 1234;
            Nomecurs.nome = "ingles";
            Nomecurs.EmpressaExibir();
        }
        public class Aluno
        {
            public string nome;
            public int Matricula;
        }
        public class NomeCurso
        {
            public string nome;
            public Aluno alun;
            public void EmpressaExibir()
            {
                Console.WriteLine($"O nome do aluno é {alun.nome} a sua matricula é {alun.Matricula} e seu curso {nome}");
            }
        }
    }
    
}
