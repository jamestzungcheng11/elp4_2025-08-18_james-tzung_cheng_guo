using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace elp4paises
{
	public partial class FrmCadastrosPaises : elp4paises.FrmCadastros
	{

        Paises opais;
        Controller aCtrl;
		public FrmCadastrosPaises()
		{
			InitializeComponent();
		}
        public override void ConhecaObj(object Obj, object ctrl)
        {
            if (Obj != null)
                opais = (Paises)Obj;
            if (ctrl == null)
            {
                aCtrl = new Controller();
            }
        }

        public  override void Salvar()
		{
            //if(MessageDlg("Confirmar (S/N)")=="S")

            opais.Codigo=Convert.ToInt32(opais.Codigo);
            opais.Pais=txtPais.Text;
            opais.Ddi=txtDdi.Text;
            opais.Sigla=txtSigla.Text;
            opais.Moeda=txtMoeda.Text;
            //actrl.Salvar(opais);



		}
		public  override void CarregaTxt()
		{
            this.txtCodigo.Text=Convert.ToString(txtCodigo.Text);
           
            this.txtDdi.Text = opais.Ddi;
            this.txtSigla.Text = opais.Sigla;
            this.txtMoeda.Text = opais.Moeda;
            this.txtPais.Text = opais.Pais;
		}

        public    override void Limpatxt()
        {
            this.txtCodigo.Text = "0";
            this.txtDdi.Clear();
            this.txtSigla.Clear();
            this.txtMoeda.Clear();
            this.txtPais.Clear();
            
        }
        public  override void Bloqueartxt()
        {
            this.txtPais.Enabled=false;
            this.txtSigla.Enabled=false;
            this.txtDdi.Enabled=false;
            this.txtMoeda.Enabled=false;


        }
        public  override void DesbloquearTxt()
        {
            this.txtPais.Enabled = true;
            this.txtSigla.Enabled = true;
            this.txtDdi.Enabled=true;
            this.txtMoeda.Enabled=true;
        }
        private void FrmCadastrosPaises_Load(object sender, EventArgs e)
        {
			
        }
    }
}
