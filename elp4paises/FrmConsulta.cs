using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace elp4paises
{
	public partial class FrmConsulta : elp4paises.FrmPai
	{
		public FrmConsulta()
		{
			InitializeComponent();
		}

		private void FrmConsulta_Load(object sender, EventArgs e)
		{

		}

		protected virtual   void Pesquisar()
		{

		}

		protected  virtual  void Incluir()
		{

		}
		protected virtual void Alterar()
		{

		}
		public  virtual void SetFrmCadastro(Object Obj)
		{

		}
		protected virtual void Excluir()
		{

		}

		protected virtual void ConhecaObj(Object Obj)
		{

		}
		private void BtnIncluir_Click(object sender, EventArgs e)
		{
			Incluir();
		}

		private void BtnAlterar_Click(object sender, EventArgs e)
		{
			Alterar();
		}

		private void BtnExcluir_Click(object sender, EventArgs e)
		{
			Excluir();
		}

        private void ListV_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void BtnPesquisar_Click(object sender, EventArgs e)
        {
			Pesquisar();
        }
    }
}

