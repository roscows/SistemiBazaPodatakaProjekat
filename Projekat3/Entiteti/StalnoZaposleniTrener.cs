using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projekat2.Entiteti
{
    public class StalnoZaposlenTrener
    {
        public virtual int IdTrenera { get; set; }
        public virtual decimal GodisnjaPlata { get; set; }
        public virtual DateTime DatumZaposlenja { get; set; }

        public virtual Trener Trener { get; set; }
    }
}
