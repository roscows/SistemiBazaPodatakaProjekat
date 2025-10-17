using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projekat2.Entiteti
{
    public class MolbaZmajevi
    {
        public virtual Molba Molba { get; set; }
        public virtual Zmaj Zmaj { get; set; }
        public virtual int RedosledZelji { get; set; }

        public override bool Equals(object obj)
        {
            var other = obj as MolbaZmajevi;
            return other != null && Molba.IdMolbe == other.Molba.IdMolbe && Zmaj.ImeZmaja == other.Zmaj.ImeZmaja;
        }

        public override int GetHashCode()
        {
            return (Molba?.IdMolbe.ToString() + Zmaj?.ImeZmaja).GetHashCode();
        }
    }
}
