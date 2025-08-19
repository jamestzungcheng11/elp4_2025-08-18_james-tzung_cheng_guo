using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace elp4paises
{
    internal class Interfaces
    {
        FrmConsultaPaises ofrmConsultaPais;
        FrmConsultaEstados ofrmConsultaEstados;
        FrmConsultaCidades ofrmConsultaCidades;

        FrmCadastrosPaises ofrmCadastroPaises;
        FrmCadastrosEstados ofrmCadastroEstados;
        FrmCadastrosCidades ofrmCadastroCidades;




        public Interfaces()
        {
            ofrmConsultaPais = new FrmConsultaPaises();
            ofrmConsultaEstados = new FrmConsultaEstados();
            ofrmConsultaCidades = new FrmConsultaCidades();

            ofrmCadastroPaises = new FrmCadastrosPaises();
            ofrmCadastroEstados = new FrmCadastrosEstados();
            ofrmCadastroCidades = new FrmCadastrosCidades();

            ofrmConsultaPais.SetFrmCadastro(ofrmCadastroPaises);
            ofrmConsultaEstados.SetFrmCadastro(ofrmCadastroEstados);

            ofrmConsultaCidades.SetFrmCadastro(ofrmCadastroCidades);
         
          
          // ofrmCadastroEstados.setFrmConsultaPais(ofrmConsultaPais);
            ofrmCadastroCidades.setFrmConsultaEstados(ofrmConsultaEstados);
        }
        public void PecaPaises(Object Obj, Object Ctrl)
        {
            ofrmConsultaPais.ConhecaObj(Obj,Ctrl);
            ofrmConsultaPais.ShowDialog();

        }

        public void PecaEstados(Object Obj, Object Ctrl)
        
        {
          
            ofrmConsultaEstados.ConhecaObj(Obj, Ctrl);
            ofrmConsultaEstados.ShowDialog();
        }
        public void PecaCidades(Object Obj, Object Ctrl)
        {
            ofrmConsultaCidades.ConhecaObj(Obj,Ctrl);
            ofrmConsultaCidades.ShowDialog();
        }
    }

}
