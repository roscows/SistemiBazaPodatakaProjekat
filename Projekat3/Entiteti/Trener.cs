using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projekat2.Entiteti
{
    public class Trener
    {
        public virtual int IdTrenera { get; set; }
        public virtual string Ime { get; set; }
        public virtual string Nadimak { get; set; }
        public virtual string MagijskaSpecijalnost { get; set; }
        public virtual int GodineIskustva { get; set; }
        public virtual string TipTrenera { get; set; }

        public virtual StalnoZaposlenTrener StalnoZaposlen { get; set; }
        public virtual GostujuciTrener Gostujuci { get; set; }
        public virtual PenzionisaniTrener Penzionisani { get; set; }
        public virtual IList<ZmajIstorijaTrenera> IstorijaZmajeva { get; set; } = new List<ZmajIstorijaTrenera>();
        public virtual IList<Trening> Treninzi { get; set; } = new List<Trening>();
    }

}
