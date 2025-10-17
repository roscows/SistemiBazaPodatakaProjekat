using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projekat2.Entiteti
{
    public class ZmajevaRasa
    {
        public virtual int IdRase { get; set; }
        public virtual string NazivRase { get; set; }
        public virtual string AlternativniNazivi { get; set; }
        public virtual string PravilaCuvanjaIshrane { get; set; }
        public virtual string MagijskeSposobnosti { get; set; }

        public virtual IList<Zmaj> Zmajevi { get; set; } = new List<Zmaj>();
    }
}
