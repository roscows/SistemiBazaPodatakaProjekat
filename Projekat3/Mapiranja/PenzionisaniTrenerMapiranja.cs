using FluentNHibernate.Mapping;
using Projekat2.Entiteti;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projekat2.Mapiranja
{
    public class PenzionisaniTrenerMapiranje : ClassMap<PenzionisaniTrener>
    {
        public PenzionisaniTrenerMapiranje()
        {
            Table("PENZIONISANI_TRENER");
            Id(x => x.IdTrenera, "ID_TRENERA").GeneratedBy.Assigned(); // Promeni iz Foreign
            Map(x => x.GodinaPenzionisanja, "GODINA_PENZIONISANJA");

            References(x => x.Trener, "ID_TRENERA").Not.Insert().Not.Update();
        }
    }
}
