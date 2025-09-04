namespace ProjetoSubmarino
{
    partial class Form1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.lblMaxTriuplantes = new System.Windows.Forms.Label();
            this.txtMaxTripulantes = new System.Windows.Forms.TextBox();
            this.lblMaxResgatados = new System.Windows.Forms.Label();
            this.txtMaxResgatados = new System.Windows.Forms.TextBox();
            this.lblOceanoOrigem = new System.Windows.Forms.Label();
            this.cmbOceanoOrigem = new System.Windows.Forms.ComboBox();
            this.lblProfundidade = new System.Windows.Forms.Label();
            this.txtProfundidade = new System.Windows.Forms.TextBox();
            this.btnCriar = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblMaxTriuplantes
            // 
            this.lblMaxTriuplantes.AutoSize = true;
            this.lblMaxTriuplantes.Location = new System.Drawing.Point(186, 54);
            this.lblMaxTriuplantes.Name = "lblMaxTriuplantes";
            this.lblMaxTriuplantes.Size = new System.Drawing.Size(88, 13);
            this.lblMaxTriuplantes.TabIndex = 0;
            this.lblMaxTriuplantes.Text = "Max. Triupalntes:";
            // 
            // txtMaxTripulantes
            // 
            this.txtMaxTripulantes.Location = new System.Drawing.Point(280, 51);
            this.txtMaxTripulantes.Name = "txtMaxTripulantes";
            this.txtMaxTripulantes.Size = new System.Drawing.Size(158, 20);
            this.txtMaxTripulantes.TabIndex = 1;
            // 
            // lblMaxResgatados
            // 
            this.lblMaxResgatados.AutoSize = true;
            this.lblMaxResgatados.Location = new System.Drawing.Point(181, 94);
            this.lblMaxResgatados.Name = "lblMaxResgatados";
            this.lblMaxResgatados.Size = new System.Drawing.Size(93, 13);
            this.lblMaxResgatados.TabIndex = 2;
            this.lblMaxResgatados.Text = "Max. Resgatados:";
            // 
            // txtMaxResgatados
            // 
            this.txtMaxResgatados.Location = new System.Drawing.Point(280, 91);
            this.txtMaxResgatados.Name = "txtMaxResgatados";
            this.txtMaxResgatados.Size = new System.Drawing.Size(158, 20);
            this.txtMaxResgatados.TabIndex = 3;
            // 
            // lblOceanoOrigem
            // 
            this.lblOceanoOrigem.AutoSize = true;
            this.lblOceanoOrigem.Location = new System.Drawing.Point(175, 134);
            this.lblOceanoOrigem.Name = "lblOceanoOrigem";
            this.lblOceanoOrigem.Size = new System.Drawing.Size(99, 13);
            this.lblOceanoOrigem.TabIndex = 4;
            this.lblOceanoOrigem.Text = "Oceano de Origem:";
            // 
            // cmbOceanoOrigem
            // 
            this.cmbOceanoOrigem.FormattingEnabled = true;
            this.cmbOceanoOrigem.Location = new System.Drawing.Point(280, 131);
            this.cmbOceanoOrigem.Name = "cmbOceanoOrigem";
            this.cmbOceanoOrigem.Size = new System.Drawing.Size(158, 21);
            this.cmbOceanoOrigem.TabIndex = 5;
            // 
            // lblProfundidade
            // 
            this.lblProfundidade.AutoSize = true;
            this.lblProfundidade.Location = new System.Drawing.Point(171, 174);
            this.lblProfundidade.Name = "lblProfundidade";
            this.lblProfundidade.Size = new System.Drawing.Size(103, 13);
            this.lblProfundidade.TabIndex = 6;
            this.lblProfundidade.Text = "Profundidade Inicial:";
            // 
            // txtProfundidade
            // 
            this.txtProfundidade.Location = new System.Drawing.Point(280, 171);
            this.txtProfundidade.Name = "txtProfundidade";
            this.txtProfundidade.Size = new System.Drawing.Size(158, 20);
            this.txtProfundidade.TabIndex = 7;
            // 
            // btnCriar
            // 
            this.btnCriar.Location = new System.Drawing.Point(174, 197);
            this.btnCriar.Name = "btnCriar";
            this.btnCriar.Size = new System.Drawing.Size(264, 40);
            this.btnCriar.TabIndex = 8;
            this.btnCriar.Text = "Criar Submarino";
            this.btnCriar.UseVisualStyleBackColor = true;
            this.btnCriar.Click += new System.EventHandler(this.btnCriar_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.ClientSize = new System.Drawing.Size(599, 378);
            this.Controls.Add(this.btnCriar);
            this.Controls.Add(this.txtProfundidade);
            this.Controls.Add(this.lblProfundidade);
            this.Controls.Add(this.cmbOceanoOrigem);
            this.Controls.Add(this.lblOceanoOrigem);
            this.Controls.Add(this.txtMaxResgatados);
            this.Controls.Add(this.lblMaxResgatados);
            this.Controls.Add(this.txtMaxTripulantes);
            this.Controls.Add(this.lblMaxTriuplantes);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form1";
            this.Text = ":: Cadastro do Submarino ::";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblMaxTriuplantes;
        private System.Windows.Forms.TextBox txtMaxTripulantes;
        private System.Windows.Forms.Label lblMaxResgatados;
        private System.Windows.Forms.TextBox txtMaxResgatados;
        private System.Windows.Forms.Label lblOceanoOrigem;
        private System.Windows.Forms.ComboBox cmbOceanoOrigem;
        private System.Windows.Forms.Label lblProfundidade;
        private System.Windows.Forms.TextBox txtProfundidade;
        private System.Windows.Forms.Button btnCriar;
    }
}

