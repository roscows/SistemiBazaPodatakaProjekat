using FluentNHibernate.Mapping;
using Projekat2.Entiteti;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projekat2.Mapiranja
{
    public class CuvarAreneMapiranje : ClassMap<CuvarArene>
    {
        public CuvarAreneMapiranje()
        {
            Table("CUVAR_ARENE");
            Id(x => x.IdCuvara, "ID_CUVARA").GeneratedBy.TriggerIdentity();
            Map(x => x.TipCuvara, "TIP_CUVARA");
            Map(x => x.BrojCuvara, "BROJ_CUVARA");

            References(x => x.Arena, "NAZIV_ARENE").Not.LazyLoad();
        }
    }
}
