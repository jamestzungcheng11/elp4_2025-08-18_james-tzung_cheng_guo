using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace elp4paises
{
    internal class Cidades:Pai
    {
        protected string cidade;
        protected string ddd;
        protected Estados oEstado;



        public Cidades():base()
        {
            cidade = string.Empty;
            ddd = string.Empty;
            oEstado = new Estados();
        }

        public Cidades(string cidade, string ddd, Estados oEstado)
        {
            this.cidade = cidade;
            this.ddd = ddd;
            this.oEstado = oEstado;
        }

        public string Cidade
        {
            get => cidade;
            set => cidade = value;
        }
        public string  Ddd
        {
            get => ddd;
            set => ddd = value;
        }
        public Estados oestado
        {
            get => oEstado;
            set => oEstado = value;

        }
    }
}
