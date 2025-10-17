using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projekat2.Entiteti
{
    public class Trening
    {
        public virtual int IdTreninga { get; set; }
        public virtual DateTime DatumPocetka { get; set; }
        public virtual DateTime? DatumZavrsetka { get; set; } // OBAVEZNO nullable
        public virtual int TezinaTreninga { get; set; }
        public virtual string MagicniUslovi { get; set; }
        public virtual int BrojPrekinutihSesija { get; set; }
        public virtual int BrojUspesnoZavrsenihSesija { get; set; }
        public virtual int BrojSavladanihVestina { get; set; }
        public virtual int NapredakPoslusnosti { get; set; }
        public virtual double NivoKontroleUcenika { get; set; }

        // Veze ka drugim entitetima
        public virtual Trener Trener { get; set; }
        public virtual Ucenik Ucenik { get; set; }
        public virtual Zmaj Zmaj { get; set; }
        public virtual Arena Arena { get; set; }
    }
}
