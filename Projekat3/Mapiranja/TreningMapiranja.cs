using FluentNHibernate.Mapping;
using Projekat2.Entiteti;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projekat2.Mapiranja
{
    public class TreningMapiranje : ClassMap<Trening>
    {
        public TreningMapiranje()
        {
            Table("TRENING");
            Id(x => x.IdTreninga, "ID_TRENINGA").GeneratedBy.Sequence("SEQ_TRENING");

            // --- PAŽLJIVO PROVERI IMENA SVIH OVIH KOLONA ---
            Map(x => x.DatumPocetka, "DATUM_POCETKA");
            Map(x => x.DatumZavrsetka, "DATUM_ZAVRSETKA");
            Map(x => x.TezinaTreninga, "TEZINA_TRENINGA");
            Map(x => x.MagicniUslovi, "MAGICNI_USLOVI");
            Map(x => x.BrojPrekinutihSesija, "BROJ_PREKINUTIH_SESIJA");
            Map(x => x.BrojUspesnoZavrsenihSesija, "BROJ_USPESNO_ZAVRSENIH_SESIJA");
            Map(x => x.BrojSavladanihVestina, "BROJ_SAVLADANIH_VESTINA");
            Map(x => x.NapredakPoslusnosti, "NAPREDAK_POSLUSNOSTI");
            Map(x => x.NivoKontroleUcenika, "NIVO_KONTROLE_UCENIKA");

            // --- PAŽLJIVO PROVERI IMENA STRANIH KLJUČEVA ---
            References(x => x.Trener, "ID_TRENERA");
            References(x => x.Ucenik, "ID_UCENIKA");
            References(x => x.Zmaj, "IME_ZMAJA");
            References(x => x.Arena, "NAZIV_ARENE");
        }
    }

}
