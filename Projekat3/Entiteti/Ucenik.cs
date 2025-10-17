using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projekat2.Entiteti
{
    public class Ucenik
    {
        public virtual int IdUcenika { get; set; }
        public virtual string Ime { get; set; }
        public virtual string Prezime { get; set; }
        public virtual string Pol { get; set; }
        public virtual DateTime DatumRodjenja { get; set; }
        public virtual int GodineMagijskogSkolovanja { get; set; }

        public virtual Kraljevstvo Kraljevstvo { get; set; }
        public virtual MagijskaSpecijalnost OsnovnaSpecijalnost { get; set; }
        public virtual IList<MagijskaSpecijalnost> SporedneSpecijalnosti { get; set; } = new List<MagijskaSpecijalnost>();
        public virtual IList<Molba> Molbe { get; set; } = new List<Molba>();
        public virtual IList<Zmaj> Zmajevi { get; set; } = new List<Zmaj>();
        public virtual IList<Trening> Treninzi { get; set; } = new List<Trening>();
    }

}
