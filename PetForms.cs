using MaterialSkin.Controls;
using PetLoveWinformsApp3.petlove_dbDataSetTableAdapters;
using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using static PetLoveWinformsApp3.petlove_dbDataSet;

namespace PetLoveWinformsApp3
{
    public partial class PetForms : MaterialForm
    {
        private OpenFileDialog _openFileDialog = new OpenFileDialog();
        private string _caminho;

        public PetForms()
        {
            InitializeComponent();

            btnSalvar.Visible = false;
            btnLimpar.Visible = false;
            btnExcluir.Visible = false;
            btnVisualizarBanco.Visible = false;
        }

        private void btnExtrair_Click(object sender, EventArgs e)
        {
            lboPets.Items.Clear();
            _openFileDialog.Title = "Selecione o arquivo para extrair os dados";
            _openFileDialog.Filter = "Arquivo TXT |*.txt";

            if (_openFileDialog.ShowDialog() != DialogResult.OK)
            {
                MessageBox.Show("Nenhum arquivo selecionado!", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _caminho = _openFileDialog.FileName;

            if (!string.IsNullOrEmpty(_caminho))
            {
                btnSalvar.Visible = true;
                btnLimpar.Visible = true;
                btnExcluir.Visible = true;
                btnVisualizarBanco.Visible = true;
            }

            try
            {
                string[] linhas = File.ReadAllLines(_caminho);

                if (linhas.Length % 4 != 0)
                {
                    MessageBox.Show("Arquivo inválido!");
                    return;
                }

                petsTableAdapter petsTable = new petsTableAdapter();

                for (int i = 0; i < linhas.Length; i += 4)
                {
                    if (i + 4 > linhas.Length)
                    {
                        break;
                    }

                    string nome = linhas[i];
                    string tipo = linhas[i + 1];
                    string raca = linhas[i + 2];
                    int idade = int.Parse(linhas[i + 3]);

                    petsTable.Insert(nome, tipo, raca, idade);
                }

                CarregarBanco();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ocorreu um erro ao extrair os dados: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CarregarBanco()
        {
            petsTableAdapter petsTable = new petsTableAdapter();
            var dados = petsTable.GetData();

            foreach (var linha in dados)
            {
                lboPets.Items.Add(linha);
            }
        }

        private void lboPets_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lboPets.SelectedItem == null)
            {
                return;
            }

            petsRow pet = lboPets.SelectedItem as petsRow;

            txtNome.Text = pet.nome;
            txtTipo.Text = pet.tipo;
            txtRaca.Text = pet.raca;
            txtIdade.Text = pet.idade.ToString();
        }

        private void LimparElementos()
        {
            txtNome.Clear();
            txtTipo.Clear();
            txtRaca.Clear();
            txtIdade.Clear();
        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            LimparElementos();
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {

        }

        private void btnVisualizarBanco_Click(object sender, EventArgs e)
        {
            lboPets.Items.Clear();
            CarregarBanco();
        }
    }
}
