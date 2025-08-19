using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace elp4paises
{
	public partial class FrmCadastros : elp4paises.FrmPai
	{
		public FrmCadastros()
		{
			InitializeComponent();
		}

		private void BtnSalvaar_Click(object sender, EventArgs e)
		{
			Salvar();

		}
		public  virtual void Salvar()
		{

		}
		public virtual void CarregaTxt()
		{

		}
		public virtual void Limpatxt()
		{

		}
		public  virtual void Bloqueartxt()
		{

		}
		public  virtual void DesbloquearTxt()
		{

		}

        private void FrmCadastros_Load(object sender, EventArgs e)
        {

        }
    }
}

