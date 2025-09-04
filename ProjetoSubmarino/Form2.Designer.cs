namespace ProjetoSubmarino
{
    partial class Form2
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form2));
            this.lblOperacional = new System.Windows.Forms.Label();
            this.lblTripulantes = new System.Windows.Forms.Label();
            this.lblResgatados = new System.Windows.Forms.Label();
            this.lblOceanoAtual = new System.Windows.Forms.Label();
            this.lblProfundidade = new System.Windows.Forms.Label();
            this.btnLigar = new System.Windows.Forms.Button();
            this.btnDesligar = new System.Windows.Forms.Button();
            this.btnAdicionarTripulante = new System.Windows.Forms.Button();
            this.btnRemoverTripulante = new System.Windows.Forms.Button();
            this.btnResgatar = new System.Windows.Forms.Button();
            this.btnLiberarResgatado = new System.Windows.Forms.Button();
            this.btnMudarOceano = new System.Windows.Forms.Button();
            this.btnRetornarOrigem = new System.Windows.Forms.Button();
            this.btnAjustarProfundidade = new System.Windows.Forms.Button();
            this.txtNovaProfundidade = new System.Windows.Forms.TextBox();
            this.cmbNovoOceano = new System.Windows.Forms.ComboBox();
            this.lblNovoOceano = new System.Windows.Forms.Label();
            this.lblNovaProfundidade = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblOperacional
            // 
            this.lblOperacional.AutoSize = true;
            this.lblOperacional.Location = new System.Drawing.Point(30, 20);
            this.lblOperacional.Name = "lblOperacional";
            this.lblOperacional.Size = new System.Drawing.Size(67, 13);
            this.lblOperacional.TabIndex = 0;
            this.lblOperacional.Text = "Operacional:";
            // 
            // lblTripulantes
            // 
            this.lblTripulantes.AutoSize = true;
            this.lblTripulantes.Location = new System.Drawing.Point(30, 50);
            this.lblTripulantes.Name = "lblTripulantes";
            this.lblTripulantes.Size = new System.Drawing.Size(62, 13);
            this.lblTripulantes.TabIndex = 1;
            this.lblTripulantes.Text = "Tripulantes:";
            // 
            // lblResgatados
            // 
            this.lblResgatados.AutoSize = true;
            this.lblResgatados.Location = new System.Drawing.Point(30, 80);
            this.lblResgatados.Name = "lblResgatados";
            this.lblResgatados.Size = new System.Drawing.Size(67, 13);
            this.lblResgatados.TabIndex = 2;
            this.lblResgatados.Text = "Resgatados:";
            // 
            // lblOceanoAtual
            // 
            this.lblOceanoAtual.AutoSize = true;
            this.lblOceanoAtual.Location = new System.Drawing.Point(30, 110);
            this.lblOceanoAtual.Name = "lblOceanoAtual";
            this.lblOceanoAtual.Size = new System.Drawing.Size(75, 13);
            this.lblOceanoAtual.TabIndex = 3;
            this.lblOceanoAtual.Text = "Oceano Atual:";
            // 
            // lblProfundidade
            // 
            this.lblProfundidade.AutoSize = true;
            this.lblProfundidade.Location = new System.Drawing.Point(30, 140);
            this.lblProfundidade.Name = "lblProfundidade";
            this.lblProfundidade.Size = new System.Drawing.Size(73, 13);
            this.lblProfundidade.TabIndex = 4;
            this.lblProfundidade.Text = "Profundidade:";
            // 
            // btnLigar
            // 
            this.btnLigar.Location = new System.Drawing.Point(30, 180);
            this.btnLigar.Name = "btnLigar";
            this.btnLigar.Size = new System.Drawing.Size(120, 35);
            this.btnLigar.TabIndex = 5;
            this.btnLigar.Text = "Ligar";
            this.btnLigar.UseVisualStyleBackColor = true;
            this.btnLigar.Click += new System.EventHandler(this.btnLigar_Click);
            // 
            // btnDesligar
            // 
            this.btnDesligar.Location = new System.Drawing.Point(160, 180);
            this.btnDesligar.Name = "btnDesligar";
            this.btnDesligar.Size = new System.Drawing.Size(120, 35);
            this.btnDesligar.TabIndex = 6;
            this.btnDesligar.Text = "Desligar";
            this.btnDesligar.UseVisualStyleBackColor = true;
            this.btnDesligar.Click += new System.EventHandler(this.btnDesligar_Click);
            // 
            // btnAdicionarTripulante
            // 
            this.btnAdicionarTripulante.Location = new System.Drawing.Point(30, 230);
            this.btnAdicionarTripulante.Name = "btnAdicionarTripulante";
            this.btnAdicionarTripulante.Size = new System.Drawing.Size(120, 35);
            this.btnAdicionarTripulante.TabIndex = 7;
            this.btnAdicionarTripulante.Text = "Adicionar Tripulante";
            this.btnAdicionarTripulante.UseVisualStyleBackColor = true;
            this.btnAdicionarTripulante.Click += new System.EventHandler(this.btnAdicionarTripulante_Click);
            // 
            // btnRemoverTripulante
            // 
            this.btnRemoverTripulante.Location = new System.Drawing.Point(160, 230);
            this.btnRemoverTripulante.Name = "btnRemoverTripulante";
            this.btnRemoverTripulante.Size = new System.Drawing.Size(120, 35);
            this.btnRemoverTripulante.TabIndex = 8;
            this.btnRemoverTripulante.Text = "Remover Tripulante";
            this.btnRemoverTripulante.UseVisualStyleBackColor = true;
            this.btnRemoverTripulante.Click += new System.EventHandler(this.btnRemoverTripulante_Click);
            // 
            // btnResgatar
            // 
            this.btnResgatar.Location = new System.Drawing.Point(30, 280);
            this.btnResgatar.Name = "btnResgatar";
            this.btnResgatar.Size = new System.Drawing.Size(120, 35);
            this.btnResgatar.TabIndex = 9;
            this.btnResgatar.Text = "Resgatar";
            this.btnResgatar.UseVisualStyleBackColor = true;
            this.btnResgatar.Click += new System.EventHandler(this.btnResgatar_Click);
            // 
            // btnLiberarResgatado
            // 
            this.btnLiberarResgatado.Location = new System.Drawing.Point(160, 280);
            this.btnLiberarResgatado.Name = "btnLiberarResgatado";
            this.btnLiberarResgatado.Size = new System.Drawing.Size(120, 35);
            this.btnLiberarResgatado.TabIndex = 10;
            this.btnLiberarResgatado.Text = "Liberar Resgatado";
            this.btnLiberarResgatado.UseVisualStyleBackColor = true;
            this.btnLiberarResgatado.Click += new System.EventHandler(this.btnLiberarResgatado_Click);
            // 
            // btnMudarOceano
            // 
            this.btnMudarOceano.Location = new System.Drawing.Point(559, 110);
            this.btnMudarOceano.Name = "btnMudarOceano";
            this.btnMudarOceano.Size = new System.Drawing.Size(62, 35);
            this.btnMudarOceano.TabIndex = 11;
            this.btnMudarOceano.Text = "Mudar Oceano";
            this.btnMudarOceano.UseVisualStyleBackColor = true;
            this.btnMudarOceano.Click += new System.EventHandler(this.btnMudarOceano_Click);
            // 
            // btnRetornarOrigem
            // 
            this.btnRetornarOrigem.Location = new System.Drawing.Point(491, 110);
            this.btnRetornarOrigem.Name = "btnRetornarOrigem";
            this.btnRetornarOrigem.Size = new System.Drawing.Size(62, 35);
            this.btnRetornarOrigem.TabIndex = 12;
            this.btnRetornarOrigem.Text = "Retornar Origem";
            this.btnRetornarOrigem.UseVisualStyleBackColor = true;
            this.btnRetornarOrigem.Click += new System.EventHandler(this.btnRetornarOrigem_Click);
            // 
            // btnAjustarProfundidade
            // 
            this.btnAjustarProfundidade.Location = new System.Drawing.Point(404, 110);
            this.btnAjustarProfundidade.Name = "btnAjustarProfundidade";
            this.btnAjustarProfundidade.Size = new System.Drawing.Size(81, 35);
            this.btnAjustarProfundidade.TabIndex = 13;
            this.btnAjustarProfundidade.Text = "Ajustar Profundidade";
            this.btnAjustarProfundidade.UseVisualStyleBackColor = true;
            this.btnAjustarProfundidade.Click += new System.EventHandler(this.btnAjustarProfundidade_Click);
            // 
            // txtNovaProfundidade
            // 
            this.txtNovaProfundidade.Location = new System.Drawing.Point(491, 66);
            this.txtNovaProfundidade.Name = "txtNovaProfundidade";
            this.txtNovaProfundidade.Size = new System.Drawing.Size(130, 20);
            this.txtNovaProfundidade.TabIndex = 14;
            // 
            // cmbNovoOceano
            // 
            this.cmbNovoOceano.FormattingEnabled = true;
            this.cmbNovoOceano.Location = new System.Drawing.Point(491, 17);
            this.cmbNovoOceano.Name = "cmbNovoOceano";
            this.cmbNovoOceano.Size = new System.Drawing.Size(130, 21);
            this.cmbNovoOceano.TabIndex = 15;
            // 
            // lblNovoOceano
            // 
            this.lblNovoOceano.AutoSize = true;
            this.lblNovoOceano.Location = new System.Drawing.Point(408, 20);
            this.lblNovoOceano.Name = "lblNovoOceano";
            this.lblNovoOceano.Size = new System.Drawing.Size(77, 13);
            this.lblNovoOceano.TabIndex = 16;
            this.lblNovoOceano.Text = "Novo Oceano:";
            // 
            // lblNovaProfundidade
            // 
            this.lblNovaProfundidade.AutoSize = true;
            this.lblNovaProfundidade.Location = new System.Drawing.Point(383, 69);
            this.lblNovaProfundidade.Name = "lblNovaProfundidade";
            this.lblNovaProfundidade.Size = new System.Drawing.Size(102, 13);
            this.lblNovaProfundidade.TabIndex = 17;
            this.lblNovaProfundidade.Text = "Nova Profundidade:";
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::ProjetoSubmarino.Properties.Resources.Controle_submarino;
            this.ClientSize = new System.Drawing.Size(638, 349);
            this.Controls.Add(this.lblNovaProfundidade);
            this.Controls.Add(this.lblNovoOceano);
            this.Controls.Add(this.cmbNovoOceano);
            this.Controls.Add(this.txtNovaProfundidade);
            this.Controls.Add(this.btnAjustarProfundidade);
            this.Controls.Add(this.btnRetornarOrigem);
            this.Controls.Add(this.btnMudarOceano);
            this.Controls.Add(this.btnLiberarResgatado);
            this.Controls.Add(this.btnResgatar);
            this.Controls.Add(this.btnRemoverTripulante);
            this.Controls.Add(this.btnAdicionarTripulante);
            this.Controls.Add(this.btnDesligar);
            this.Controls.Add(this.btnLigar);
            this.Controls.Add(this.lblProfundidade);
            this.Controls.Add(this.lblOceanoAtual);
            this.Controls.Add(this.lblResgatados);
            this.Controls.Add(this.lblTripulantes);
            this.Controls.Add(this.lblOperacional);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form2";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = ":: Controle do Submarino ::";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblOperacional;
        private System.Windows.Forms.Label lblTripulantes;
        private System.Windows.Forms.Label lblResgatados;
        private System.Windows.Forms.Label lblOceanoAtual;
        private System.Windows.Forms.Label lblProfundidade;
        private System.Windows.Forms.Button btnLigar;
        private System.Windows.Forms.Button btnDesligar;
        private System.Windows.Forms.Button btnAdicionarTripulante;
        private System.Windows.Forms.Button btnRemoverTripulante;
        private System.Windows.Forms.Button btnResgatar;
        private System.Windows.Forms.Button btnLiberarResgatado;
        private System.Windows.Forms.Button btnMudarOceano;
        private System.Windows.Forms.Button btnRetornarOrigem;
        private System.Windows.Forms.Button btnAjustarProfundidade;
        private System.Windows.Forms.TextBox txtNovaProfundidade;
        private System.Windows.Forms.ComboBox cmbNovoOceano;
        private System.Windows.Forms.Label lblNovoOceano;
        private System.Windows.Forms.Label lblNovaProfundidade;
    }
}