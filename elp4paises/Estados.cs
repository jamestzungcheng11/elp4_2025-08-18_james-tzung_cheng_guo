using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace elp4paises
{
    internal class Estados : Pai
    {
        protected string estado;
        protected string uf;
        protected Paises opais;


        public Estados():base()
        {
            estado = "";
            uf = "";
            opais = new Paises();
        }
        public Estados(int codigo,DateTime datCad,DateTime ultalt, string codUsu,string estado,string uf,Paises opais):base(codigo,datCad, ultalt, codUsu)
        {
            this.estado= estado; 
            this.uf = uf;
            this.opais = opais;
        }

        public string Estado
        {
            get => estado;
            set => estado = value;

        }
        public string Uf
        {
            get => uf;
            set=>uf=value;

        }
        public Paises Opais
        {
            get => opais;
            set => opais = value;
        }
    }
}