using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projekat2.Entiteti
{
    public class MagijskaSpecijalnost
    {
        public virtual int IdSpecijalnosti { get; set; }
        public virtual string NazivSpecijalnosti { get; set; }

        public virtual IList<Ucenik> UceniciOsnovna { get; set; } = new List<Ucenik>();
        public virtual IList<Ucenik> UceniciSporedne { get; set; } = new List<Ucenik>();
    }
}
