using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace elp4paises
{
    internal class Pai
    {
        protected int codigo;
        protected DateTime datcad;
        protected DateTime ultalt;
        protected string codusu;


        public Pai()
        {
            codigo = 0;
            datcad = DateTime.Now;
            ultalt = DateTime.Now;

        }
        public Pai(int codigo, DateTime datcad, DateTime ultalt, string  codusu)
        {
            this.codigo = codigo;
            this.datcad = datcad;
            this.ultalt = ultalt;
            this.codusu = codusu;
        }

        public Pai(int codigo,DateTime datcad)
        {
            this.codigo=codigo;
            this.datcad = datcad;
        }
        
        public int Codigo
        {
            get => codigo;
            set => codigo = value;
        }
        public DateTime Datacad
        {
            get => datcad;
            set => datcad = value;
        }

        public DateTime UltAlt
        {
            get => ultalt;
            set => ultalt = value;
        }
        public string  CodUsu
        {
            get => codusu;
            set => codusu = value;
        }
    }
}
