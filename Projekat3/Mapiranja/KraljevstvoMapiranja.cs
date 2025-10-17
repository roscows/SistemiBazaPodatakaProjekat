using Projekat2.Entiteti;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentNHibernate.Mapping;

namespace Projekat2.Mapiranja
{

    namespace Projekat2.Mapiranja
    {
        public class KraljevstvoMapiranje : ClassMap<Kraljevstvo>
        {
            public KraljevstvoMapiranje()
            {
                Table("KRALJEVSTVO");
                Id(x => x.Naziv, "NAZIV").GeneratedBy.Assigned();
                Map(x => x.Kontinent, "KONTINENT");
                Map(x => x.TitulaVladara, "TITULA_VLADARA");
                Map(x => x.ImeVladara, "IME_VLADARA");

                HasMany(x => x.Ucenici).KeyColumn("KRALJEVSTVO").LazyLoad().Cascade.All().Inverse();
            }
        }
    }
}
