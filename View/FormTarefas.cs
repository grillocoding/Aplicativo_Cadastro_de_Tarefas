using Aplicativo_de_Cadastro_de_Tarefas.Controllers;

namespace Aplicativo_de_Cadastro_de_Tarefas
{
    public partial class FormTarefas : Form
    {
        private TarefaController tarefaController;
        public FormTarefas()
        {
            InitializeComponent();
            tarefaController = new TarefaController();
            CarregarTabela();
        }
        void btnCadastrar_Click(object sender, EventArgs e)
        {

            string nome = txtTarefa.Text;
            DateTime data = datapickerData.Value;
            string status = comboBoxStatus.SelectedItem.ToString();

            if (string.IsNullOrEmpty(nome))
            {
                MessageBox.Show("O campo Nome está vazio.");
                return;
            }
            if (string.IsNullOrEmpty(status))
            {
                MessageBox.Show("O campo Status está vazio.");
                return;
            }

            var tarefas = tarefaController.ObterTarefas();

            try
            {
                tarefaController.AdicionarTarefas(nome, data, status);
                MessageBox.Show($"Tarefa Cadastrada com Sucesso");
                CarregarTabela();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao cadastrar {ex}");
            }



        }
        private void CarregarTabela()
        {
            Tabela.Rows.Clear();

            var lista = tarefaController.ObterTarefas();

            foreach (var tarefa in lista)
            {
                Tabela.Rows.Add(tarefa.Nome, tarefa.Data.ToShortDateString(), tarefa.Status);
            }
        }

    }
}
