using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace elp4paises
{
	public partial class FrmConsultaEstados : elp4paises.FrmConsulta
	{
        FrmCadastrosEstados ofrmCadastroEstados;
        FrmConsultaPaises ofrmConsultaPaises;
        Estados oestado;
        Controller aCtrl;


		public FrmConsultaEstados()
		{
			InitializeComponent();
		}

        private void FrmConsultaEstados_Load(object sender, EventArgs e)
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
        protected override void Incluir()
        {
            ofrmCadastroEstados.ConhecaObj(aCtrl, oestado);
            ofrmCadastroEstados.Limpatxt();
            ofrmCadastroEstados.ShowDialog();
        }

        protected override void Alterar()
        {
            ofrmCadastroEstados.Limpatxt();
            ofrmCadastroEstados.CarregaTxt();
            ofrmCadastroEstados.ConhecaObj(aCtrl, oestado);
            ofrmCadastroEstados.ShowDialog();
        }
        protected override void Excluir()
        {
            ofrmCadastroEstados.Limpatxt();
            ofrmCadastroEstados.ConhecaObj(aCtrl, oestado);
            ofrmCadastroEstados.CarregaTxt();
            ofrmCadastroEstados.Bloqueartxt();

            ofrmCadastroEstados.ShowDialog();
            ofrmCadastroEstados.DesbloquearTxt();
        }
        public override void SetFrmCadastro(object Frm)
        {
            ofrmCadastroEstados = (FrmCadastrosEstados)Frm;

        }
     





    }

}


