using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projekat2.Entiteti
{
    public class Kraljevstvo
    {
        public virtual string Naziv { get; set; }
        public virtual string Kontinent { get; set; }
        public virtual string TitulaVladara { get; set; }
        public virtual string ImeVladara { get; set; }

        public virtual IList<Ucenik> Ucenici { get; set; } = new List<Ucenik>();
    }
}
