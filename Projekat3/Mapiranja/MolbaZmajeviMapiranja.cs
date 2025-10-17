using FluentNHibernate.Mapping;
using Projekat2.Entiteti;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projekat2.Mapiranja
{
    public class MolbaZmajMapiranje : ClassMap<MolbaZmajevi>
    {
        public MolbaZmajMapiranje()
        {
            Table("MOLBA_ZMAJEVI");
            CompositeId()
                .KeyReference(x => x.Molba, "ID_MOLBE")
                .KeyReference(x => x.Zmaj, "IME_ZMAJA");

            Map(x => x.RedosledZelji, "REDOSLED_ZELJI");

            References(x => x.Molba, "ID_MOLBE").Not.LazyLoad().Not.Insert().Not.Update();
            References(x => x.Zmaj, "IME_ZMAJA").Not.LazyLoad().Not.Insert().Not.Update();
        }
    }

}
