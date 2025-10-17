using FluentNHibernate.Mapping;
using Projekat2.Entiteti;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projekat2.Mapiranja
{
    public class ArenaMapiranje : ClassMap<Arena>
    {
        public ArenaMapiranje()
        {
            Table("ARENA");
            Id(x => x.NazivArene, "NAZIV_ARENE").GeneratedBy.Assigned();
            Map(x => x.TipTerena, "TIP_TERENA");
            Map(x => x.MaksimalanBrojZmajeva, "MAKSIMALNI_BROJ_ZMAJEVA");
            Map(x => x.NivoMagBarDefanzivnih, "NIVO_BARIJERA_DEF");
            Map(x => x.NivoMagBarOfanzivnih, "NIVO_BARIJERA_OFF");

            HasMany(x => x.Cuvari).KeyColumn("NAZIV_ARENE").LazyLoad().Cascade.All().Inverse();
            HasMany(x => x.Treninzi)
    .KeyColumn("NAZIV_ARENE")
    .LazyLoad()
    .Cascade.None() // Ne želimo da brisanje arene obriše treninge
    .Inverse();
        }
    }
}
