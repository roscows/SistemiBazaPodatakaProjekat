using FluentNHibernate.Mapping;
using Projekat2.Entiteti;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projekat2.Mapiranja
{
    public class GostujuciTrenerMapiranje : ClassMap<GostujuciTrener>
    {
        public GostujuciTrenerMapiranje()
        {
            Table("GOSTUJUCI_TRENER");
            Id(x => x.IdTrenera, "ID_TRENERA").GeneratedBy.Assigned(); // Promeni iz Foreign
            Map(x => x.ZemljaPorekla, "ZEMLJA_POREKLA");
            Map(x => x.Akademija, "AKADEMIJA");

            References(x => x.Trener, "ID_TRENERA").Not.Insert().Not.Update();
        }
    }
}
