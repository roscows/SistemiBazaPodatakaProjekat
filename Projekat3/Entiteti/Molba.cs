using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projekat2.Entiteti
{
    public class Molba
    {
        public virtual int IdMolbe { get; set; }
        public virtual DateTime DatumSlanja { get; set; }
        public virtual string Sadrzaj { get; set; }
        public virtual decimal OcenaMagijskogPotencijala { get; set; }
        public virtual bool Primljen { get; set; }
        public virtual int? SkolskaGodina { get; set; }
        public virtual int? MestoNaRangListi { get; set; }
        public virtual string ObrazlozenjeOdbijanja { get; set; }

        public virtual Ucenik Ucenik { get; set; }
        public virtual IList<MolbaZmajevi> MolbaZmajevi { get; set; } = new List<MolbaZmajevi>();
    }
}
