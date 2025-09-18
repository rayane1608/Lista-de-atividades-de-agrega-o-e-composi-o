using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace __Professor_e_Disciplina
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Professor professor = new Professor();
            Disciplina disciplina = new Disciplina();

            professor.nome = "fernando";
            professor.especialidade = "historia";

            disciplina.nomeDisciplina = "revoluçao Industrial";
            disciplina.professor = professor;

            disciplina.ExibirDisciplina();
        }
    }

    public class Professor
    {
        public string nome;
        public string especialidade;
    }

    public class Disciplina
    {
        public string nomeDisciplina;
        public Professor professor;

        public void ExibirDisciplina()
        {
            Console.WriteLine($"Professor: {professor.nome} - Especialidade: {professor.especialidade} - Disciplina: {nomeDisciplina} ");

        }
    }
    
}
