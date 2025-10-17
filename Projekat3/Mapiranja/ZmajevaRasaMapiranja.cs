using FluentNHibernate.Mapping;
using Projekat2.Entiteti;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projekat2.Mapiranja
{
    public class ZmajevaRasaMapiranje : ClassMap<ZmajevaRasa>
    {
        public ZmajevaRasaMapiranje()
        {
            Table("ZMAJEVA_RASA");
            Id(x => x.IdRase, "ID_RASE").GeneratedBy.TriggerIdentity();
            Map(x => x.NazivRase, "NAZIV_RASE");
            Map(x => x.AlternativniNazivi, "ALTERNATIVNI_NAZIVI");
            Map(x => x.PravilaCuvanjaIshrane, "PRAVILA_CUVANJA_ISHRANE");
            Map(x => x.MagijskeSposobnosti, "MAGIJSKE_SPOSOBNOSTI");

            HasMany(x => x.Zmajevi).KeyColumn("ID_RASE").LazyLoad().Cascade.None().Inverse();
        }
    }
}
