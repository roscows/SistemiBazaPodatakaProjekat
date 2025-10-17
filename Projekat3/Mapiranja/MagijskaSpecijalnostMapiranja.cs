using FluentNHibernate.Mapping;
using Projekat2.Entiteti;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projekat2.Mapiranja
{
    public class MagijskaSpecijlanostMapiranje : ClassMap<MagijskaSpecijalnost>
    {
        public MagijskaSpecijlanostMapiranje()
        {
            Table("MAGIJSKA_SPECIJALNOST");
            Id(x => x.IdSpecijalnosti, "ID_SPECIJALNOSTI").GeneratedBy.TriggerIdentity();
            Map(x => x.NazivSpecijalnosti, "NAZIV_SPECIJALNOSTI");

            HasMany(x => x.UceniciOsnovna).KeyColumn("OSNOVNA_SPECIJALNOST").LazyLoad().Cascade.None().Inverse();
            HasManyToMany(x => x.UceniciSporedne)
                .Table("UCENIK_SPOREDNE_SPECIJALNOSTI")
                .ParentKeyColumn("ID_SPECIJALNOSTI")
                .ChildKeyColumn("ID_UCENIKA")
                .Inverse()
                .Cascade.None();
        }
    }
}
