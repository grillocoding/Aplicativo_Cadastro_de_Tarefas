using Newtonsoft.Json;
using Aplicativo_de_Cadastro_de_Tarefas.Models;

public class TarefasRepository
{
    private readonly string caminho = Path.Combine("Data", "tarefas.json");

    public List<Tarefas> Carregar()
    {
        if (!File.Exists(caminho))
            return new List<Tarefas>();

        string json = File.ReadAllText(caminho);
        return JsonConvert.DeserializeObject<List<Tarefas>>(json);
    }

    public void Salvar(List<Tarefas> tarefas)
    {
        Directory.CreateDirectory("Data");
        string json = JsonConvert.SerializeObject(tarefas, Formatting.Indented);
        File.WriteAllText(caminho, json);
    }
}
