using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aplicativo_de_Cadastro_de_Tarefas.Models
{
    public class Funcionario
    {
        public string Nome { get; set; }
        public string Email { get; set; }
        public int Matricula { get; set; }

        public Funcionario(string nome, string email, int matricula) 
        {
            Nome = nome;
            Email = email;
            Matricula = matricula;
        }

    }
}
