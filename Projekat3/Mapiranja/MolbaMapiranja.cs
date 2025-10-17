using FluentNHibernate.Mapping;
using NHibernate.Type;
using Projekat2.Entiteti;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projekat2.Mapiranja
{
    public class MolbaMapiranje : ClassMap<Molba>
    {
        public MolbaMapiranje()
        {
            Table("MOLBA");
            Id(x => x.IdMolbe, "ID_MOLBE").GeneratedBy.TriggerIdentity();
            Map(x => x.DatumSlanja, "DATUM_SLANJA");
            Map(x => x.Sadrzaj, "SADRZAJ");
            Map(x => x.OcenaMagijskogPotencijala, "OCENA_MAGIJSKOG_POTENCIJALA");
            Map(x => x.Primljen, "PRIMLJEN").CustomType<BooleanType>(); // Promeni za Oracle
            Map(x => x.SkolskaGodina, "SKOLSKA_GODINA");
            Map(x => x.MestoNaRangListi, "MESTO_NA_RANG_LISTI");
            Map(x => x.ObrazlozenjeOdbijanja, "OBRAZLOZENJE_ODBIJANJA");

            References(x => x.Ucenik, "ID_UCENIKA").Not.LazyLoad();
            HasMany(x => x.MolbaZmajevi).KeyColumn("ID_MOLBE").LazyLoad().Cascade.All().Inverse();
        }
    }
}
