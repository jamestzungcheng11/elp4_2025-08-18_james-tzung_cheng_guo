using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace elp4paises
{
    public partial class FrmConsultaCidades : elp4paises.FrmConsulta
    {
        FrmCadastrosCidades ofrmCadastroCidades;
        FrmConsultaCidades ofrmConsultaCidades;
        Cidades ocidade;
        Controller aCtrl;
        public FrmConsultaCidades()
        {
            InitializeComponent();
        }

        private void FrmConsultaCidades_Load(object sender, EventArgs e)
        {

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
            ofrmCadastroCidades.ConhecaObj(ocidade, aCtrl);
            ofrmCadastroCidades.Limpatxt();
         
            ofrmCadastroCidades.ShowDialog();

        }
        protected override void Alterar()
        {
            ofrmCadastroCidades.Limpatxt();
            ofrmCadastroCidades.CarregaTxt();
            ofrmCadastroCidades.ConhecaObj(ocidade,aCtrl);
            ofrmCadastroCidades.ShowDialog();
        }
        protected override void Excluir()
        {
            ofrmCadastroCidades.Limpatxt();
            ofrmCadastroCidades.ConhecaObj(ocidade,aCtrl);
            ofrmCadastroCidades.CarregaTxt();
            ofrmCadastroCidades.Bloqueartxt();

            ofrmCadastroCidades.ShowDialog();
            ofrmCadastroCidades.DesbloquearTxt();
        }

        public override void SetFrmCadastro(object Obj)
        {
            ofrmCadastroCidades = (FrmCadastrosCidades)Obj;

        }

        private void BtnIncluir_Click_1(object sender, EventArgs e)
        {
            Incluir();
        }

        private void BtnAlterar_Click_1(object sender, EventArgs e)
        {

            Alterar();
        }

        private void BtnExcluir_Click_1(object sender, EventArgs e)
        {
            Excluir();
        }
    }
}
