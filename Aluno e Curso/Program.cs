using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aluno_e_Curso
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Aluno aluno = new Aluno();
            Curso curso = new Curso();
            aluno.Nome = "isa";
            aluno.Idade = 16 ;
            curso.aluno = aluno;
            curso.NomeCurso = "informatica";
            curso.exibirCurso();

        }
        public class Aluno
        {
            public string Nome;
            public int Idade;
        }
        public class Curso
        {
            public string NomeCurso;
            public Aluno aluno;

            public void exibirCurso()
            {
                Console.WriteLine($"O nome aluno do aluno é {aluno.Nome} tem  {aluno.Idade} anos está matriculado no curso {NomeCurso}");
            }
        }
    }
}
