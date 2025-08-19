using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace elp4paises
{
    internal class Paises:Pai
    {
        protected string paises;
        protected string sigla;
        protected string ddi;
        protected string moeda;

        public Paises():base()
        {
            paises=string.Empty;
            sigla=string.Empty;
            ddi=string.Empty;
            moeda=string.Empty;
        }
        public Paises(int codigo,DateTime datcad ,DateTime ultalt,string paises,string codusu, string sigla, string ddi, string moeda):base(codigo,datcad,ultalt,codusu)
        {
            this.paises = paises;
            this.sigla = sigla;
            this.ddi = ddi;
            this.moeda = moeda;
        }
        public string Pais
        {
            get => paises;
            set=>paises= value;
        }
        public string Sigla
        {
            get => sigla;
            set => sigla= value;
        }
        public string Ddi
        {
            get => ddi;
            set=>ddi= value;
        }
        public string Moeda
        {
            get => moeda;
            set => moeda = value;
        }
    }
}
