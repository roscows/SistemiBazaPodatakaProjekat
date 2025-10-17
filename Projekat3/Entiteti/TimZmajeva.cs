using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projekat2.Entiteti
{
    public class TimZmajeva
    {
        public virtual int TimId { get; set; }
        public virtual int BrojMisija { get; set; }
        public virtual int BrojBorbi { get; set; }

        public virtual Zmaj VodjaZmaj { get; set; }
        public virtual IList<Zmaj> ClanoviTima { get; set; } = new List<Zmaj>();
    }
}
