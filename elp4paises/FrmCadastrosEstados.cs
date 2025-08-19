using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace elp4paises
{
	public partial class FrmCadastrosEstados : elp4paises.FrmCadastros
	{
        Estados oestado;
        FrmConsultaPaises ofrmConsultaPaises;
        Controller aCtrl;

		public FrmCadastrosEstados()
		{
			InitializeComponent();
		}

        private void FrmCadastrosEstados_Load(object sender, EventArgs e)
        {
           
        }

       
        public override void Salvar()
        {
            if (oestado == null)
                oestado = new Estados();

            oestado.Codigo = Convert.ToInt32(txtCodigo.Text);
            oestado.Estado = txtEstados.Text;
            oestado.Uf = txtUf.Text;


        }


       
        public override void CarregaTxt()
       {
          this.txtCodigo.Text  = oestado.Codigo.ToString();
          this.txtEstados.Text = oestado.Estado;
          this.txtUf.Text      = oestado.Uf;
}

        public override  void Limpatxt()
        {
            txtCodigo.Text = "0";
            txtEstados.Clear();
            txtUf.Clear();


        }
        public override  void Bloqueartxt()
        {
            txtEstados.Enabled = false;
            txtUf.Enabled = false;

        }
        public  override void DesbloquearTxt()
        {

            txtEstados.Enabled = true;
            txtUf.Enabled = true;
        }



        public override void ConhecaObj(object Obj, object ctrl)
        {
            if (Obj != null && Obj is Estados)
                oestado = (Estados)Obj;
            else
                oestado = new Estados(); // Evita null

            if (ctrl != null && ctrl is Controller)
                aCtrl = (Controller)ctrl;
            else
                aCtrl = new Controller();
        }

        
        public   virtual  void Pesquisar()
        {

        }
        private void ConsultaPais()
        {
            
        }
        public void setFrmConsultaPais(Object Obj)
        {

            ofrmConsultaPaises=(FrmConsultaPaises)Obj;
        }

        private void BtnConsultaPais_Click(object sender, EventArgs e)
        {
            ofrmConsultaPaises.ConhecaObj(oestado.Opais,this);
            ofrmConsultaPaises.ShowDialog();
          
            
        }
        public void setFrmConsultaPaises(Object Obj)
        {
            ofrmConsultaPaises = (FrmConsultaPaises)Obj;
        }
    }
}
