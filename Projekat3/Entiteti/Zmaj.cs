using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projekat2.Entiteti
{
    public class Zmaj
    {
        public virtual string ImeZmaja { get; set; }
        public virtual string Vrsta { get; set; }
        public virtual int Starost { get; set; }
        public virtual decimal Tezina { get; set; }
        public virtual string BojaKrljusti { get; set; }
        public virtual int NivoPoslusnosti { get; set; }
        public virtual decimal MagicniAfinitet { get; set; }
        public virtual string TipZmaja { get; set; }

        public virtual ZmajevaRasa Rasa { get; set; }
        public virtual Ucenik TrenutniUcenik { get; set; }
        public virtual TimZmajeva Tim { get; set; }
        public virtual TimZmajeva VodstvoTima { get; set; }
        public virtual IList<MolbaZmajevi> MolbeZmajevi { get; set; } = new List<MolbaZmajevi>();
        public virtual IList<ZmajIstorijaTrenera> IstorijaTerenera { get; set; } = new List<ZmajIstorijaTrenera>();
        public virtual IList<Trening> Treninzi { get; set; } = new List<Trening>();
    }

}
