using MaterialSkin.Controls;
using PetLoveWinformsApp3.petlove_dbDataSetTableAdapters;
using System;
using System.Data;
using System.Diagnostics.Eventing.Reader;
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
        private bool isExtraido;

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
            if (isExtraido)
            {
                MessageBox.Show("Cuidado, você já está fazendo uma migração", "Alerta", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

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
                isExtraido = true;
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

        private Boolean ValidarCampos(out int idade)
        {
            idade = 0;

            if (string.IsNullOrWhiteSpace(txtNome.Text) ||
            string.IsNullOrWhiteSpace(txtTipo.Text) ||
            string.IsNullOrWhiteSpace(txtRaca.Text) ||
            string.IsNullOrWhiteSpace(txtIdade.Text))
            {
                MessageBox.Show("Preencha todos os campos antes de salvar.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!int.TryParse(txtIdade.Text, out idade))
            {
                MessageBox.Show("Idade inválida.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            return true;
        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            LimparElementos();
            lboPets.ClearSelected();
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidarCampos(out int idade)) return;

                petsTableAdapter petsTable = new petsTableAdapter();

                if (lboPets.SelectedItem == null)
                {
                    // INSERT
                    petsTable.Insert(
                        txtNome.Text,
                        txtTipo.Text,
                        txtRaca.Text,
                        idade
                    );
                }
                else
                {
                    // UPDATE
                    var pet = lboPets.SelectedItem as petsRow;

                    if (pet == null) return;

                    petsTable.Update(pet.id_pet, txtNome.Text, txtTipo.Text, txtRaca.Text, idade);
                }

                MessageBox.Show("Pet salvo com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LimparElementos();
                lboPets.Items.Clear();
                CarregarBanco();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao salvar o pet: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            if (lboPets.SelectedItem == null) return;

            var pet = lboPets.SelectedItem as petsRow;

            if (pet == null) return;

            petsTableAdapter petsTable = new petsTableAdapter();

            petsTable.Delete(pet.id_pet);
            lboPets.Items.Clear();
            CarregarBanco();
            LimparElementos();
        }

        private void btnVisualizarBanco_Click(object sender, EventArgs e)
        {
            lboPets.Items.Clear();
            CarregarBanco();
        }
    }
}
