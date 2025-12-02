using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aplicativo_de_Cadastro_de_Tarefas.Repository;
using Aplicativo_de_Cadastro_de_Tarefas.Models;


namespace Aplicativo_de_Cadastro_de_Tarefas.Controllers
{
    public class AtribuicaoController
    {
        private AtribuicaoRepository repo = new AtribuicaoRepository();

        public List<Atribuir> ObterAtribuicoes() 
        {
            return repo.Carregar();
        }

        public void CriarAtribuicao(string nomeFuncionario, string nomeTarefa) 
        {
            var lista = repo.Carregar();
            var atribuicao = new Atribuir(nomeFuncionario,nomeTarefa);
            lista.Add(atribuicao);

            repo.Salvar(lista);
        }
        
        

    }
}
