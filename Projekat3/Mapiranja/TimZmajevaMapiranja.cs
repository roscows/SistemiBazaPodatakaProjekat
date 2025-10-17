using FluentNHibernate.Mapping;
using Projekat2.Entiteti;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projekat2.Mapiranja
{
    public class TimZmajevaMapiranje : ClassMap<TimZmajeva>
    {
        public TimZmajevaMapiranje()
        {
            Table("TIM_ZMAJEVA");
            Id(x => x.TimId, "TIM_ID").GeneratedBy.TriggerIdentity();
            Map(x => x.BrojMisija, "BROJ_MISIJA");
            Map(x => x.BrojBorbi, "BROJ_BORBI");

            References(x => x.VodjaZmaj, "VODJA_ZMAJ").LazyLoad();
            HasMany(x => x.ClanoviTima).KeyColumn("TIM_ID").LazyLoad().Cascade.None().Inverse();
        }
    }
}
