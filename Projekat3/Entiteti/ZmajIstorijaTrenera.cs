using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projekat2.Entiteti
{
    public class ZmajIstorijaTrenera
    {
        public virtual Zmaj Zmaj { get; set; }
        public virtual Trener Trener { get; set; }
        public virtual DateTime DatumPocetka { get; set; }
        public virtual DateTime? DatumKraja { get; set; }

        public override bool Equals(object obj)
        {
            var other = obj as ZmajIstorijaTrenera;
            return other != null && Zmaj.ImeZmaja == other.Zmaj.ImeZmaja &&
                   Trener.IdTrenera == other.Trener.IdTrenera &&
                   DatumPocetka == other.DatumPocetka;
        }

        public override int GetHashCode()
        {
            return (Zmaj?.ImeZmaja + Trener?.IdTrenera.ToString() + DatumPocetka.ToString()).GetHashCode();
        }
    }
}
