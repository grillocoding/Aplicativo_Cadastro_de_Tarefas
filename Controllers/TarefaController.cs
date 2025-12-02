using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aplicativo_de_Cadastro_de_Tarefas.Models;

namespace Aplicativo_de_Cadastro_de_Tarefas.Controllers
{
    public class TarefaController
    {
        private TarefasRepository repo = new TarefasRepository();

        private List<Tarefas> tarefas = new List<Tarefas>();

        public void AdicionarTarefas(string nome, DateTime data, string status) 
        {
            var lista = repo.Carregar();
            var NovaTarefa = new Tarefas(nome,data,status);
            lista.Add(NovaTarefa);
            repo.Salvar(lista);
        }

        public List<Tarefas> ObterTarefas() 
        {
            return repo.Carregar();
        }
        public void Atualizar(List<Tarefas> lista)
        {
            repo.Salvar(lista);
        }
    }
}
