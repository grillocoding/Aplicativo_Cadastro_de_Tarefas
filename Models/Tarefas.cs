using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Aplicativo_de_Cadastro_de_Tarefas.Models
{
    public class Tarefas
    {
        public string Nome { get; set; }
        public DateTime Data { get; set; }
        public string Status { get; set; }
 
        public Tarefas(string nome, DateTime data, string status)
        {
            Nome = nome;
            Data = data;
            Status = status;
      
        }


    }
}
