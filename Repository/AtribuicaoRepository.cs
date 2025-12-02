using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Aplicativo_de_Cadastro_de_Tarefas.Models;

namespace Aplicativo_de_Cadastro_de_Tarefas.Repository
{
    public class AtribuicaoRepository
    {
        private readonly string caminho = Path.Combine("Data", "atribuicoes.json");

        public List<Atribuir> Carregar() 
        {
            if (!File.Exists(caminho))
            return new List<Atribuir>();

            return JsonConvert.DeserializeObject<List<Atribuir>>(File.ReadAllText(caminho));
        }

        public void Salvar(List<Atribuir> lista)
        {
            Directory.CreateDirectory("Data");

            File.WriteAllText(
                caminho,
                JsonConvert.SerializeObject(lista, Formatting.Indented)
            );
        }
    }
}
