using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace elp4paises
{
    public partial class FrmPrincipal: Form
    {
        Interfaces aInter=new Interfaces();
        Paises opais=new Paises();
        Paises opais1=new Paises();
        Controller aCtrl=new Controller();
        Estados oestado=new Estados();
        Cidades ocidade=new Cidades();
        public FrmPrincipal()
        {
            InitializeComponent();
            Interfaces aInter=new Interfaces();
            Paises opais=new Paises();
            Paises opais1 = new Paises();
            Estados oestado = new Estados();
            Cidades ocidade = new Cidades();

        }

        private void mPaisesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            aInter.PecaPaises(opais, aCtrl);

        }

        private void mEstadosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            aInter.PecaEstados(opais, aCtrl);
        }

        private void cidadesToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void sairToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void paisesToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void FrmPrincipal_Load(object sender, EventArgs e)
        {

        }

        private void estadosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            aInter.PecaEstados(opais,aCtrl);
        }

        private void cidadesToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            aInter.PecaCidades(opais, aCtrl);
        }
    }
}
