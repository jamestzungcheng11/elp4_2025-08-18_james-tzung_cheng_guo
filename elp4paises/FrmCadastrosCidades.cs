using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace elp4paises
{
	public partial class FrmCadastrosCidades : elp4paises.FrmCadastros
	{
        Cidades ocidade;
        FrmConsultaEstados ofrmConsultaEstado;
        Controller aCtrl;
		public FrmCadastrosCidades()
		{
			InitializeComponent();
		}

        private void FrmCadastrosCidades_Load(object sender, EventArgs e)
        {

        }

      

        public  override void Salvar()
        {
            ocidade.Codigo=Convert.ToInt32(txtCodigo.Text);
            ocidade.Cidade=txtCidades.Text;
            ocidade.Ddd = txtddd.Text;

           
            
        }
        public  override void CarregaTxt()
        {
            txtCodigo.Text = ocidade.Codigo.ToString();
           
            txtCidades.Text = ocidade.Cidade;
            txtddd.Text=ocidade.Ddd;
        }
        public  override void Limpatxt()
        {
            txtCodigo.Text = "0";
            txtCidades.Clear();
            txtddd.Clear();
        }
         public  override void Bloqueartxt()
         {
            txtCodigo.Enabled = false;
            txtCidades.Enabled = false;
            txtddd.Enabled = false;
          }

     

            public  override void DesbloquearTxt()
            {
            txtCodigo.Enabled = true;
              txtCidades.Enabled = true;
               txtddd.Enabled = true;
          
            }



            public override void ConhecaObj(object Obj, object ctrl)
            {
                if (Obj != null && Obj is Cidades)
                     ocidade = (Cidades)Obj;
                else
                     ocidade = new Cidades(); // Evita null

                if (ctrl != null && ctrl is Controller)
                    aCtrl = (Controller)ctrl;
                else
                    aCtrl = new Controller();
            }

        private void BtnConsultaEstados_Click(object sender, EventArgs e)
        {
            ofrmConsultaEstado.ConhecaObj(ocidade.oestado,this);
            ofrmConsultaEstado.ShowDialog();
        }
        public void setFrmConsultaEstados(Object Obj)
        {
            ofrmConsultaEstado = (FrmConsultaEstados)Obj;
        }
    }
    }


