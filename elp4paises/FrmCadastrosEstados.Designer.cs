namespace elp4paises
{
    partial class FrmCadastrosEstados
    {
        /// <summary>
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Windows Form Designer

        /// <summary>
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.lblUF = new System.Windows.Forms.Label();
            this.lblPais = new System.Windows.Forms.Label();
            this.txtEstados = new System.Windows.Forms.TextBox();
            this.txtUf = new System.Windows.Forms.TextBox();
            this.txtCodPais = new System.Windows.Forms.TextBox();
            this.txtPais = new System.Windows.Forms.TextBox();
            this.BtnConsultaPais = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(129, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(57, 16);
            this.label1.TabIndex = 10;
            this.label1.Text = "Estados";
            // 
            // lblUF
            // 
            this.lblUF.AutoSize = true;
            this.lblUF.Location = new System.Drawing.Point(264, 6);
            this.lblUF.Name = "lblUF";
            this.lblUF.Size = new System.Drawing.Size(25, 16);
            this.lblUF.TabIndex = 11;
            this.lblUF.Text = "UF";
            // 
            // lblPais
            // 
            this.lblPais.AutoSize = true;
            this.lblPais.Location = new System.Drawing.Point(487, 6);
            this.lblPais.Name = "lblPais";
            this.lblPais.Size = new System.Drawing.Size(34, 16);
            this.lblPais.TabIndex = 12;
            this.lblPais.Text = "Pais";
            // 
            // txtEstados
            // 
            this.txtEstados.Location = new System.Drawing.Point(132, 25);
            this.txtEstados.Name = "txtEstados";
            this.txtEstados.Size = new System.Drawing.Size(100, 22);
            this.txtEstados.TabIndex = 13;
            // 
            // txtUf
            // 
            this.txtUf.Location = new System.Drawing.Point(267, 25);
            this.txtUf.Name = "txtUf";
            this.txtUf.Size = new System.Drawing.Size(100, 22);
            this.txtUf.TabIndex = 14;
            // 
            // txtCodPais
            // 
            this.txtCodPais.Location = new System.Drawing.Point(395, 25);
            this.txtCodPais.Name = "txtCodPais";
            this.txtCodPais.Size = new System.Drawing.Size(65, 22);
            this.txtCodPais.TabIndex = 15;
            // 
            // txtPais
            // 
            this.txtPais.Location = new System.Drawing.Point(490, 25);
            this.txtPais.Name = "txtPais";
            this.txtPais.Size = new System.Drawing.Size(100, 22);
            this.txtPais.TabIndex = 16;
            // 
            // BtnConsultaPais
            // 
            this.BtnConsultaPais.Location = new System.Drawing.Point(617, 24);
            this.BtnConsultaPais.Name = "BtnConsultaPais";
            this.BtnConsultaPais.Size = new System.Drawing.Size(96, 23);
            this.BtnConsultaPais.TabIndex = 17;
            this.BtnConsultaPais.Text = "Consulta";
            this.BtnConsultaPais.UseVisualStyleBackColor = true;
            
            // 
            // FrmCadastrosEstados
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.BtnConsultaPais);
            this.Controls.Add(this.txtPais);
            this.Controls.Add(this.txtCodPais);
            this.Controls.Add(this.txtUf);
            this.Controls.Add(this.txtEstados);
            this.Controls.Add(this.lblPais);
            this.Controls.Add(this.lblUF);
            this.Controls.Add(this.label1);
            this.Name = "FrmCadastrosEstados";
            this.Text = "Cadastros de Estados";
            this.Load += new System.EventHandler(this.FrmCadastrosEstados_Load);
            this.Controls.SetChildIndex(this.txtCodigo, 0);
            this.Controls.SetChildIndex(this.BtnSalvaar, 0);
            this.Controls.SetChildIndex(this.label1, 0);
            this.Controls.SetChildIndex(this.lblUF, 0);
            this.Controls.SetChildIndex(this.lblPais, 0);
            this.Controls.SetChildIndex(this.txtEstados, 0);
            this.Controls.SetChildIndex(this.txtUf, 0);
            this.Controls.SetChildIndex(this.txtCodPais, 0);
            this.Controls.SetChildIndex(this.txtPais, 0);
            this.Controls.SetChildIndex(this.BtnConsultaPais, 0);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblUF;
        private System.Windows.Forms.Label lblPais;
        private System.Windows.Forms.TextBox txtEstados;
        private System.Windows.Forms.TextBox txtUf;
        private System.Windows.Forms.TextBox txtCodPais;
        private System.Windows.Forms.TextBox txtPais;
        private System.Windows.Forms.Button BtnConsultaPais;
    }
}
