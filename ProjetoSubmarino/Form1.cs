using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProjetoSubmarino
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            cmbOceanoOrigem.Items.AddRange(Submarino.OceanosValidos);
            cmbOceanoOrigem.SelectedIndex = 0;
        }

        private void btnCriar_Click(object sender, EventArgs e)
        {
            try
            {
                int maxTripulantes = int.Parse(txtMaxTripulantes.Text);
                int maxResgatados = int.Parse(txtMaxResgatados.Text);
                string oceanoOrigem = cmbOceanoOrigem.SelectedItem.ToString();
                double profundidade = 0;

                if (!string.IsNullOrEmpty(txtProfundidade.Text))
                {
                    profundidade = double.Parse(txtProfundidade.Text);
                }

                Submarino submarino = new Submarino(maxTripulantes, maxResgatados, oceanoOrigem, profundidade);

                Form2 telaControle = new Form2(submarino);
                telaControle.Show();
                this.Hide();
            }
            catch (FormatException)
            {
                MessageBox.Show("Erro: Digite apenas números válidos nos campos.", "Erro de Formato", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro inesperado: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}