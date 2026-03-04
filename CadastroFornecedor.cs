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
    public partial class CadastroFornecedor : Form
    {
        Conexao bd = new Conexao();
        private const string TABELA = "tblfornecedor";
        private void ExibirDados()
        {
            string dados = $"SELECT * FROM {TABELA}";
            DataTable dt = bd.ExecutarConsulta(dados);
            dataGridView2.DataSource = dt.AsDataView();
        }

        private void LimpaCampos()
        {
            lblID.Text = "";
            txtRazaoSocial.Focus();
            txtTelefonePJ.Clear();
            txtCNPJ.Clear();
        }
        public CadastroFornecedor()
        {
            InitializeComponent();
        }

        private void CadastroFornecedor_Load(object sender, EventArgs e)
        {
            ExibirDados();
        }

        private void cadastroClienteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CadastroFornecedor F = new CadastroFornecedor();
            F.Show();
        }

        private void cadastroFornecedorToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void btnCadastro_Click(object sender, EventArgs e)
        {
            Fornecedor fornecedor = new Fornecedor();
            if (txtRazaoSocial.Text != "" && txtCNPJ.Text != "")
            {
                fornecedor.setRazao(txtRazaoSocial.Text);
                fornecedor.SetTelefone(txtTelefonePJ.Text);
                fornecedor.SetCnpj(txtCNPJ.Text);
                string inserir = $"INSERT INTO {TABELA} (RazaoSocial, telefone, cnpj) VALUES('{fornecedor.GetRazaoSocial()}', '{fornecedor.GetTelefone()}', '{fornecedor.GetCNPJ()}')";
                bd.ExecutarComandos(inserir);
                ExibirDados();
                LimpaCampos();
            }
            else
            {
                MessageBox.Show("Informação Inválida!", "Confirmação",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void Alterar_Click(object sender, EventArgs e)
        {
            Fornecedor fornecedor = new Fornecedor();
            if (txtRazaoSocial.Text != "" && int.TryParse(lblID.Text, out int id))
            {
                fornecedor.SetID(id);
                fornecedor.setRazao(txtRazaoSocial.Text);
                fornecedor.SetTelefone(txtTelefonePJ.Text);
                fornecedor.SetCnpj(txtCNPJ.Text);
                string alterar = $"UPDATE {TABELA} SET RazaoSocial = '{fornecedor.GetRazaoSocial()}',telefone = '{fornecedor.GetTelefone()}', cnpj = '{fornecedor.GetCNPJ()}' WHERE id = {fornecedor.GetID()}";
                int resultado = bd.ExecutarComandos(alterar);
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

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            Fornecedor fornecedor = new Fornecedor();
            if (int.TryParse(lblID.Text, out int id))
            {
                fornecedor.SetID(id);
                // String de exclusão SQL
                string excluir = $"DELETE FROM {TABELA} WHERE id = {fornecedor.GetID()}";
                int resultado = bd.ExecutarComandos(excluir);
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

        private void dataGridView2_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            Fornecedor fornecedor= new Fornecedor();
            fornecedor.SetID(Convert.ToInt32(dataGridView2.Rows[e.RowIndex].Cells[0].Value));
            fornecedor.setRazao(dataGridView2.Rows[e.RowIndex].Cells[1].Value.ToString());
            fornecedor.SetTelefone(dataGridView2.Rows[e.RowIndex].Cells[2].Value.ToString());
            fornecedor.SetCnpj(dataGridView2.Rows[e.RowIndex].Cells[3].Value.ToString());
            lblID.Text = fornecedor.GetID().ToString();
            txtRazaoSocial.Text = fornecedor.GetRazaoSocial();
            txtTelefonePJ.Text = fornecedor.GetTelefone();
            txtCNPJ.Text = fornecedor.GetCNPJ();
        }
    }
}
