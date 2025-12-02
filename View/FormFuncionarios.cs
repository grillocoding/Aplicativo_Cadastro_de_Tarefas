using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Aplicativo_de_Cadastro_de_Tarefas.Controllers;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Aplicativo_de_Cadastro_de_Tarefas
{
    public partial class FormFuncionarios : Form
    {
        public FuncionariosController funcionariosController;
        public FormFuncionarios()
        {
            InitializeComponent();
            funcionariosController = new FuncionariosController();
            CarregarTabela();
        }

        private void btnConfirmar_Click(object sender, EventArgs e)
        {
            string nome = txtNome.Text;
            string email = txtEmail.Text;
            if (!int.TryParse(txtMatricula.Text, out int matricula))
            {
                MessageBox.Show("A matrícula deve ser um número!");
                return;
            }

            if (string.IsNullOrEmpty(nome))
            {
                MessageBox.Show("O campo Nome está vazio.");
                return;
            }
            if (string.IsNullOrEmpty(email))
            {
                MessageBox.Show("O campo Email está vazio.");
                return;
            }

            try
            {
                funcionariosController.AdicionarFuncionarios(nome, email, matricula);
                MessageBox.Show("Novo funcionario cadastrado com sucesso! :)");
                CarregarTabela();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao cadastrar {ex}");
            }



        }

        private void CarregarTabela()
        {
            TabelaFuncionarios.Rows.Clear();
            var funcionarios = funcionariosController.ObterFuncionarios();

            foreach (var funcionario in funcionarios)
            {
                TabelaFuncionarios.Rows.Add(funcionario.Nome, funcionario.Email, funcionario.Matricula);
            }
        }
    }
}
