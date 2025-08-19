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
    public partial class FrmPai: Form
    {
        public FrmPai()
        {
            InitializeComponent();
        }
        protected virtual void Sair()
        {
            Close();
        }
        public  virtual void ConhecaObj(Object Obj, object ctrl)
        {

        }

        private void BtnSair_Click(object sender, EventArgs e)
        {
            Sair();
        }

        private void FrmPai_Load(object sender, EventArgs e)
        {

        }
    }
}
