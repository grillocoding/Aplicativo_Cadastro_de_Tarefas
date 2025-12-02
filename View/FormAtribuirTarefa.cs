using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Aplicativo_de_Cadastro_de_Tarefas.Controllers;

namespace Aplicativo_de_Cadastro_de_Tarefas
{
    public partial class FormAtribuirTarefa : Form
    {
        private FuncionariosController funcionariosController;
        private TarefaController tarefasController;
        private AtribuicaoController atribuicaoController;
        public FormAtribuirTarefa()
        {
            InitializeComponent();
            funcionariosController = new FuncionariosController();
            tarefasController = new TarefaController();
            atribuicaoController = new AtribuicaoController();
            CarregarDados();
            TabelaAtualizar();

        }
        private void CarregarDados()
        {
            // Carregar funcionários
            var funcionarios = funcionariosController.ObterFuncionarios()
                .Select(f => f.Nome)
                .ToList();

            cmbFuncionarios.DataSource = null;
            cmbFuncionarios.DataSource = funcionarios;

            // Carregar tarefas
            var tarefas = tarefasController.ObterTarefas()
                .Select(t => t.Nome).ToList();

            cmbTarefas.DataSource = null;
            cmbTarefas.DataSource = tarefas;

        }

        private void btnAtribuir_Click(object sender, EventArgs e)
        {
            if (cmbFuncionarios.SelectedItem == null)
            {
                MessageBox.Show("Selecione um funcionário.");
                return;
            }

            if (cmbTarefas.SelectedItem == null)
            {
                MessageBox.Show("Selecione uma tarefa.");
                return;
            }

            string funcionario = cmbFuncionarios.SelectedItem.ToString();
            string tarefa = cmbTarefas.SelectedItem.ToString();


            atribuicaoController.CriarAtribuicao(funcionario, tarefa);

            MessageBox.Show("Tarefa atribuída com sucesso!");
            TabelaAtualizar();

        }

        private void TabelaAtualizar()
        {
            Tabela.Rows.Clear();

            var lista = atribuicaoController.ObterAtribuicoes();

            foreach (var a in lista)
            {
                Tabela.Rows.Add(
                    a.NomeFuncionario,
                    a.NomeTarefa,
                    a.DataAtribuicao.ToString("dd/MM/yyyy HH:mm")
                );


            }




        }

        private void Tabela_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
