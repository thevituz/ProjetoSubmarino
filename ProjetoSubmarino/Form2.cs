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
    public partial class Form2 : Form
    {
        private Submarino _submarino;

        public Form2(Submarino submarino)
        {
            InitializeComponent();
            _submarino = submarino;
            cmbNovoOceano.Items.AddRange(Submarino.OceanosValidos);
            AtualizarStatus();
        }

        private void AtualizarStatus()
        {
            lblOperacional.Text = $"Operacional: {(_submarino.Operacional ? "Ligado" : "Desligado")}";
            lblTripulantes.Text = $"Tripulantes: {_submarino.QtdTripulantes}";
            lblResgatados.Text = $"Resgatados: {_submarino.QtdResgatados}";
            lblOceanoAtual.Text = $"Oceano Atual: {_submarino.OceanoAtual}";
            lblProfundidade.Text = $"Profundidade: {_submarino.NivelProfundidade} m";
        }

        private void ExecutarAcao(Func<bool> metodo, string sucesso, string falha)
        {
            if (metodo())
                MessageBox.Show(sucesso, "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            else
                MessageBox.Show(falha, "Falha", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            AtualizarStatus();
        }

        private void btnLigar_Click(object sender, EventArgs e) =>
            ExecutarAcao(_submarino.Ligar, "Submarino ligado!", "Já está ligado.");

        private void btnDesligar_Click(object sender, EventArgs e) =>
            ExecutarAcao(_submarino.Desligar, "Submarino desligado!", "Já está desligado.");

        private void btnAdicionarTripulante_Click(object sender, EventArgs e) =>
            ExecutarAcao(_submarino.AdicionarTripulante, "Tripulante adicionado!", "Capacidade máxima atingida.");

        private void btnRemoverTripulante_Click(object sender, EventArgs e) =>
            ExecutarAcao(_submarino.RemoverTripulante, "Tripulante removido!", "Não pode ter menos de 1.");

        private void btnResgatar_Click(object sender, EventArgs e) =>
            ExecutarAcao(_submarino.Resgatar, "Pessoa resgatada!", "Capacidade máxima atingida.");

        private void btnLiberarResgatado_Click(object sender, EventArgs e) =>
            ExecutarAcao(_submarino.LiberarResgatado, "Resgatado liberado!", "Não há resgatados.");

        private void btnMudarOceano_Click(object sender, EventArgs e)
        {
            if (cmbNovoOceano.SelectedItem == null)
            {
                MessageBox.Show("Selecione um oceano.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            ExecutarAcao(() => _submarino.MudarOceano(cmbNovoOceano.SelectedItem.ToString()),
                "Oceano alterado!", "Não foi possível mudar de oceano (precisa estar na superfície).");
        }

        private void btnRetornarOrigem_Click(object sender, EventArgs e) =>
            ExecutarAcao(_submarino.RetornarAoOceanoOrigem, "Retornou ao oceano de origem!", "Já está no oceano de origem ou está submerso.");

        private void btnAjustarProfundidade_Click(object sender, EventArgs e)
        {
            try
            {
                double novaProf = double.Parse(txtNovaProfundidade.Text);
                ExecutarAcao(() => _submarino.AjustarProfundidade(novaProf),
                    "Profundidade ajustada!", "Profundidade inválida (0-1000).");
            }
            catch
            {
                MessageBox.Show("Digite um valor válido para profundidade.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}