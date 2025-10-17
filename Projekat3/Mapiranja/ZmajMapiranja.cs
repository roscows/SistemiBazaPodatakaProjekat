using FluentNHibernate.Mapping;
using Projekat2.Entiteti;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projekat2.Mapiranja
{
    public class ZmajMapiranje : ClassMap<Zmaj>
    {
        public ZmajMapiranje()
        {
            Table("ZMAJ");
            Id(x => x.ImeZmaja, "IME_ZMAJA").GeneratedBy.Assigned();
            Map(x => x.Vrsta, "VRSTA");
            Map(x => x.Starost, "STAROST");
            Map(x => x.Tezina, "TEZINA");
            Map(x => x.BojaKrljusti, "BOJA_KRLJUSTI");
            Map(x => x.NivoPoslusnosti, "NIVO_POSLUSNOSTI");
            Map(x => x.MagicniAfinitet, "MAGICNI_AFINITET");
            Map(x => x.TipZmaja, "TIP_ZMAJA");

            References(x => x.Rasa, "ID_RASE").Not.LazyLoad();
            References(x => x.TrenutniUcenik, "TRENUTNI_UCENIK").LazyLoad();
            References(x => x.Tim, "TIM_ID").LazyLoad();

            HasOne(x => x.VodstvoTima).PropertyRef(x => x.VodjaZmaj).Cascade.None();
            HasMany(x => x.MolbeZmajevi).KeyColumn("IME_ZMAJA").LazyLoad().Cascade.All().Inverse();
            HasMany(x => x.IstorijaTerenera).KeyColumn("IME_ZMAJA").LazyLoad().Cascade.All().Inverse();
            HasMany(x => x.Treninzi)
               .KeyColumn("IME_ZMAJA") // Kolona u TRENING tabeli koja pokazuje na zmaja
               .LazyLoad()
               .Cascade.AllDeleteOrphan() // OBAVEZNO: Obriši treninge kada se obriše zmaj
               .Inverse();
        }
    }
}
