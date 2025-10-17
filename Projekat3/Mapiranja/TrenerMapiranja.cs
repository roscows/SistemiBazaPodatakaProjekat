using FluentNHibernate.Mapping;
using Projekat2.Entiteti;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projekat2.Mapiranja
{
    public class TrenerMapiranje : ClassMap<Trener>
    {
        public TrenerMapiranje()
        {
            Table("TRENER");
            Id(x => x.IdTrenera, "ID_TRENERA").GeneratedBy.TriggerIdentity();
            Map(x => x.Ime, "IME");
            Map(x => x.Nadimak, "NADIMAK");
            Map(x => x.MagijskaSpecijalnost, "MAGIJSKA_SPECIJALNOST");
            Map(x => x.GodineIskustva, "GODINE_ISKUSTVA");
            Map(x => x.TipTrenera, "TIP_TRENERA");

            // Ukloni HasOne mapiranja - oni prave problem
            // HasOne(x => x.StalnoZaposlen).Cascade.None().LazyLoad();
            // HasOne(x => x.Gostujuci).Cascade.None().LazyLoad();
            // HasOne(x => x.Penzionisani).Cascade.None().LazyLoad();

            HasMany(x => x.IstorijaZmajeva).KeyColumn("ID_TRENERA").LazyLoad().Cascade.All().Inverse();
            HasMany(x => x.Treninzi).KeyColumn("ID_TRENERA").LazyLoad().Cascade.All().Inverse();
        }
    }
}
