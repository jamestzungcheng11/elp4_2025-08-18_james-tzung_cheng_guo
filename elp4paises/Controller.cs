using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace elp4paises
{
    internal class Controller
    {
        private List<Cidades> listaCidades=new List<Cidades>(){ };

        public Controller()
        {

        }

        public void Salvar(Cidades cidade)
        { 
            listaCidades.Add(cidade);
        }

        public List<Cidades>ListarCidades()
        {
            return listaCidades;
        }
    }
}
