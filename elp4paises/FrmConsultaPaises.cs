using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace elp4paises
{
	public partial class FrmConsultaPaises : elp4paises.FrmConsulta
	{

        FrmCadastrosPaises ofrmCadastroPaises;
        Paises opais;
        Controller aCtrl;

        

		public FrmConsultaPaises()
		{
			InitializeComponent();
		}

        protected  void FrmConsultaPaises_Load(object sender, EventArgs e)
        {

        }

        protected void FrmConsulta_Load(object sender, EventArgs e)
        {

        }
        protected  override void Pesquisar()
        {

        }

        protected override void Incluir()
        {
            ofrmCadastroPaises.ConhecaObj(opais, aCtrl);

            ofrmCadastroPaises.Limpatxt();
            ofrmCadastroPaises.ShowDialog();
        }
        protected override void Alterar()
        {
            ofrmCadastroPaises.Limpatxt();
            ofrmCadastroPaises.CarregaTxt();
            ofrmCadastroPaises.ConhecaObj(opais, aCtrl);
            ofrmCadastroPaises.ShowDialog();

        }

        public override void SetFrmCadastro(Object Obj)
        {
            if (Obj != null)
            {
                ofrmCadastroPaises = (FrmCadastrosPaises)Obj;
            }
        }

        protected override void Excluir()
        {
            ofrmCadastroPaises.Limpatxt();
            ofrmCadastroPaises.ConhecaObj(opais, aCtrl);
            ofrmCadastroPaises.CarregaTxt();
            ofrmCadastroPaises.Bloqueartxt();
            ofrmCadastroPaises.ShowDialog();
            ofrmCadastroPaises.DesbloquearTxt();
        }
     
      
        
        public  override void ConhecaObj(Object Obj, Object Ctrl)
        {
            if (Obj != null)
            
                opais = (Paises)Obj;
            

            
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
    }
}
