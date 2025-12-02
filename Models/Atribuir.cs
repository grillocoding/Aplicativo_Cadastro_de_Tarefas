using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aplicativo_de_Cadastro_de_Tarefas.Models
{
    public class Atribuir
    {
        public string NomeFuncionario { get; set; }
        public string NomeTarefa { get; set; } 
    
        public DateTime DataAtribuicao { get; set; }

        public Atribuir(string nomeFuncionario, string nomeTarefa) 
        {
            NomeFuncionario = nomeFuncionario;
            NomeTarefa = nomeTarefa;
            DataAtribuicao = DateTime.Now;
        }

        public Atribuir() { }
    }
}
