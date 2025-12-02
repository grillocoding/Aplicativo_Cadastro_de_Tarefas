using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aplicativo_de_Cadastro_de_Tarefas.Models;

namespace Aplicativo_de_Cadastro_de_Tarefas.Controllers
{
    public class FuncionariosController
    {
        private List<Funcionario> funcionarios = new List<Funcionario>();
        private FuncionarioRepository repo = new FuncionarioRepository();

        public void AdicionarFuncionarios(string nome, string email, int matricula) 
        {
            var lista = repo.Carregar();
            var novoFuncionario = new Funcionario(nome, email, matricula);
            lista.Add(novoFuncionario);
            repo.Salvar(lista);
        }

        public List<Funcionario> ObterFuncionarios() 
        {
            return repo.Carregar();
        }

        public void Atualizar(List<Funcionario> lista)
        {
            repo.Salvar(lista);
        }
    }
}
