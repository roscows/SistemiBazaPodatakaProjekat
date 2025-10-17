using FluentNHibernate.Mapping;
using Projekat2.Entiteti;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projekat2.Mapiranja
{
    public class ZmajIstorijaMapiranje : ClassMap<ZmajIstorijaTrenera>
    {
        public ZmajIstorijaMapiranje()
        {
            Table("ZMAJ_ISTORIJA_TRENERA");
            CompositeId()
                .KeyReference(x => x.Zmaj, "IME_ZMAJA")
                .KeyReference(x => x.Trener, "ID_TRENERA")
                .KeyProperty(x => x.DatumPocetka, "DATUM_POCETKA");

            Map(x => x.DatumKraja, "DATUM_KRAJA");

            References(x => x.Zmaj, "IME_ZMAJA").Not.LazyLoad().Not.Insert().Not.Update();
            References(x => x.Trener, "ID_TRENERA").Not.LazyLoad().Not.Insert().Not.Update();
        }
    }
}
