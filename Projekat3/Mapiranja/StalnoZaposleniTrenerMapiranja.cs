using FluentNHibernate.Mapping;
using Projekat2.Entiteti;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projekat2.Mapiranja
{
    public class StalnoZaposlenTrenerMapiranje : ClassMap<StalnoZaposlenTrener>
    {
        public StalnoZaposlenTrenerMapiranje()
        {
            Table("STALNO_ZAPOSLEN_TRENER");
            Id(x => x.IdTrenera, "ID_TRENERA").GeneratedBy.Assigned(); // Promeni iz Foreign
            Map(x => x.GodisnjaPlata, "GODISNJA_PLATA");
            Map(x => x.DatumZaposlenja, "DATUM_ZAPOSLENJA");

            References(x => x.Trener, "ID_TRENERA").Not.Insert().Not.Update();
        }
    }
}
