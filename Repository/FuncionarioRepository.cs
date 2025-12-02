using Newtonsoft.Json;
using Aplicativo_de_Cadastro_de_Tarefas.Models;

public class FuncionarioRepository
{
    private readonly string caminho = Path.Combine("Data", "funcionarios.json");

    public List<Funcionario> Carregar()
    {
        if (!File.Exists(caminho))
            return new List<Funcionario>();

        string json = File.ReadAllText(caminho);
        return JsonConvert.DeserializeObject<List<Funcionario>>(json);
    }

    public void Salvar(List<Funcionario> funcionarios)
    {
        Directory.CreateDirectory("Data");
        string json = JsonConvert.SerializeObject(funcionarios, Formatting.Indented);
        File.WriteAllText(caminho, json);
    }
}
