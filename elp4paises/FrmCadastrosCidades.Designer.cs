namespace elp4paises
{
    partial class FrmCadastrosCidades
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
            this.txtCidades = new System.Windows.Forms.TextBox();
            this.lblPais = new System.Windows.Forms.Label();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.lblEstados = new System.Windows.Forms.Label();
            this.txtEstados = new System.Windows.Forms.TextBox();
            this.lblDdd = new System.Windows.Forms.Label();
            this.txtddd = new System.Windows.Forms.TextBox();
            this.BtnConsultaEstados = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(141, 6);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(58, 16);
            this.label1.TabIndex = 10;
            this.label1.Text = "Cidades";
            // 
            // txtCidades
            // 
            this.txtCidades.Location = new System.Drawing.Point(144, 25);
            this.txtCidades.Name = "txtCidades";
            this.txtCidades.Size = new System.Drawing.Size(100, 22);
            this.txtCidades.TabIndex = 11;
            // 
            // lblPais
            // 
            this.lblPais.AutoSize = true;
            this.lblPais.Location = new System.Drawing.Point(264, 9);
            this.lblPais.Name = "lblPais";
            this.lblPais.Size = new System.Drawing.Size(34, 16);
            this.lblPais.TabIndex = 12;
            this.lblPais.Text = "Pais";
            // 
            // textBox2
            // 
            this.textBox2.Location = new System.Drawing.Point(267, 25);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(100, 22);
            this.textBox2.TabIndex = 13;
            // 
            // lblEstados
            // 
            this.lblEstados.AutoSize = true;
            this.lblEstados.Location = new System.Drawing.Point(391, 9);
            this.lblEstados.Name = "lblEstados";
            this.lblEstados.Size = new System.Drawing.Size(57, 16);
            this.lblEstados.TabIndex = 14;
            this.lblEstados.Text = "Estados";
            // 
            // txtEstados
            // 
            this.txtEstados.Location = new System.Drawing.Point(394, 28);
            this.txtEstados.Name = "txtEstados";
            this.txtEstados.Size = new System.Drawing.Size(100, 22);
            this.txtEstados.TabIndex = 15;
            // 
            // lblDdd
            // 
            this.lblDdd.AutoSize = true;
            this.lblDdd.Location = new System.Drawing.Point(512, 9);
            this.lblDdd.Name = "lblDdd";
            this.lblDdd.Size = new System.Drawing.Size(37, 16);
            this.lblDdd.TabIndex = 16;
            this.lblDdd.Text = "DDD";
            // 
            // txtddd
            // 
            this.txtddd.Location = new System.Drawing.Point(515, 28);
            this.txtddd.Name = "txtddd";
            this.txtddd.Size = new System.Drawing.Size(106, 22);
            this.txtddd.TabIndex = 17;
            // 
            // BtnConsultaEstados
            // 
            this.BtnConsultaEstados.Location = new System.Drawing.Point(643, 24);
            this.BtnConsultaEstados.Name = "BtnConsultaEstados";
            this.BtnConsultaEstados.Size = new System.Drawing.Size(75, 23);
            this.BtnConsultaEstados.TabIndex = 18;
            this.BtnConsultaEstados.Text = "Consulta";
            this.BtnConsultaEstados.UseVisualStyleBackColor = true;
            this.BtnConsultaEstados.Click += new System.EventHandler(this.BtnConsultaEstados_Click);
            // 
            // FrmCadastrosCidades
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.BtnConsultaEstados);
            this.Controls.Add(this.txtddd);
            this.Controls.Add(this.lblDdd);
            this.Controls.Add(this.txtEstados);
            this.Controls.Add(this.lblEstados);
            this.Controls.Add(this.textBox2);
            this.Controls.Add(this.lblPais);
            this.Controls.Add(this.txtCidades);
            this.Controls.Add(this.label1);
            this.Name = "FrmCadastrosCidades";
            this.Text = "Cadastros de Cidades";
            this.Load += new System.EventHandler(this.FrmCadastrosCidades_Load);
            this.Controls.SetChildIndex(this.BtnSalvaar, 0);
            this.Controls.SetChildIndex(this.txtCodigo, 0);
            this.Controls.SetChildIndex(this.label1, 0);
            this.Controls.SetChildIndex(this.txtCidades, 0);
            this.Controls.SetChildIndex(this.lblPais, 0);
            this.Controls.SetChildIndex(this.textBox2, 0);
            this.Controls.SetChildIndex(this.lblEstados, 0);
            this.Controls.SetChildIndex(this.txtEstados, 0);
            this.Controls.SetChildIndex(this.lblDdd, 0);
            this.Controls.SetChildIndex(this.txtddd, 0);
            this.Controls.SetChildIndex(this.BtnConsultaEstados, 0);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtCidades;
        private System.Windows.Forms.Label lblPais;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.Label lblEstados;
        private System.Windows.Forms.TextBox txtEstados;
        private System.Windows.Forms.Label lblDdd;
        private System.Windows.Forms.TextBox txtddd;
        private System.Windows.Forms.Button BtnConsultaEstados;
    }
}
