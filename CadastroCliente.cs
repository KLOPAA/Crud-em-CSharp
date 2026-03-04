using ProjCrudCadastro;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CrudC_
{
    public partial class CadastroCliente : Form
    {
        private void ExibirDados()
        {
            // Comando SQL para selecionar todos os registros da tabela
            string dados = $"SELECT * FROM {TABELA}";
            // Obtém os dados do banco e exibe na grade de dados
            DataTable dt = bd.ExecutarConsulta(dados);
            dataGridView1.DataSource = dt.AsDataView();
        }

        private void LimpaCampos()
        {
            // Limpa os campos do formulário após uma operação de CRUD
            lblID.Text = "";
            txtNome.Clear();
            txtTelefone.Clear();
            rdbMasculino.Checked = false;
            rdbFeminino.Checked = false;
            txtNome.Focus(); // Move o foco para o campo Nome
        }

        Conexao bd = new Conexao();
        // Constante para o nome da tabela do banco de dados, evitando modificação acidental
        private const string TABELA = "tblcliente";

        public CadastroCliente()
        {
            InitializeComponent();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void CadastroCliente_Load(object sender, EventArgs e)
        {
            ExibirDados();
        }

        private void cadastroClienteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CadastroCliente c = new CadastroCliente();
            c.Show();
        }

        private void cadastroFornecedorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CadastroFornecedor f = new CadastroFornecedor();
            f.Show();
        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void btnCadastro_Click(object sender, EventArgs e)
        {
            Cliente cliente = new Cliente();
            // Verifica se os campos obrigatórios estão preenchidos
            if (txtNome.Text != "" && txtTelefone.Text != "")
            {
                // Define os valores do cliente a partir dos campos do formulário
                cliente.SetNome(txtNome.Text);
                cliente.SetTelefone(txtTelefone.Text);
                cliente.SetSexo(rdbMasculino.Checked ? "M" : "F");
                // String de inserção SQL usando os dados do cliente
                string inserir = $"INSERT INTO {TABELA} (nome, telefone, sexo) VALUES('{cliente.GetNome()}', '{cliente.GetTelefone()}', '{cliente.GetSexo()}')";
                // Executa o comando de inserção no banco de dados
                bd.ExecutarComandos(inserir);
                // Atualiza a exibição dos dados e limpa os campos do formulário
                ExibirDados();
                LimpaCampos();
            }
            else
            {

                // Exibe mensagem caso algum campo esteja vazio
                MessageBox.Show("Informação Inválida!", "Confirmação",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            Cliente cliente = new Cliente();
            // Verifica se há um ID válido para exclusão
            if (int.TryParse(lblID.Text, out int id))
            {
                cliente.SetId(id);
                // String de exclusão SQL
                string excluir = $"DELETE FROM {TABELA} WHERE id = {cliente.GetId()}";
                // Executa o comando de exclusão
                int resultado = bd.ExecutarComandos(excluir);
                // Verifica o resultado e atualiza os dados
                if (resultado == 1)
                {
                    MessageBox.Show("Registro deletado com sucesso!");
                    ExibirDados();
                    LimpaCampos();
                }
                else
                {
                    MessageBox.Show("Erro ao excluir!");
                }
            }
            else
            {
                MessageBox.Show("Informação Inválida!");
            }
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnPesquisar_Click(object sender, EventArgs e)
        {
            ExibirDados();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Cria uma instância de Cliente e preenche com os dados da linha selecionada nagrade
            Cliente cliente = new Cliente();
            cliente.SetId(Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells[0].Value));
            cliente.SetNome(dataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString());
            cliente.SetTelefone(dataGridView1.Rows[e.RowIndex].Cells[2].Value.ToString());
            cliente.SetSexo(dataGridView1.Rows[e.RowIndex].Cells[3].Value.ToString());
            // Atualiza os campos do formulário com os dados do cliente
            lblID.Text = cliente.GetId().ToString();
            txtNome.Text = cliente.GetNome();
            txtTelefone.Text = cliente.GetTelefone();
            rdbMasculino.Checked = cliente.GetSexo() == "M";
            rdbFeminino.Checked = cliente.GetSexo() == "F";
        }

        private void Alterar_Click(object sender, EventArgs e)
        {
            Cliente cliente = new Cliente();

            // Verifica se os campos obrigatórios estão preenchidos e se há um ID válido
            if (txtNome.Text != "" && txtTelefone.Text != "" && int.TryParse(lblID.Text, out int id))
            {
                // Define os valores do cliente a partir dos campos do formulário
                cliente.SetId(id);
                cliente.SetNome(txtNome.Text);
                cliente.SetTelefone(txtTelefone.Text);
                cliente.SetSexo(rdbMasculino.Checked ? "M" : "F");
                // String de atualização SQL
                string alterar = $"UPDATE {TABELA} SET nome = '{cliente.GetNome()}',telefone = '{cliente.GetTelefone()}', sexo = '{cliente.GetSexo()}' WHERE id = {cliente.GetId()}";
                // Executa o comando de atualização
                int resultado = bd.ExecutarComandos(alterar);
                // Verifica o resultado e atualiza os dados
                if (resultado == 1)
                {
                    MessageBox.Show("Registro atualizado com sucesso!");
                    ExibirDados();
                    LimpaCampos();
                }
                else
                {
                    MessageBox.Show("Erro ao atualizar!");
                }
            }
            else
            {
                MessageBox.Show("Informação Inválida!");
            }
        }
    }
}
