using FluentNHibernate.Mapping;
using Projekat2.Entiteti;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projekat2.Mapiranja
{
    public class UcenikMapiranja : ClassMap<Ucenik>
    {
        public UcenikMapiranja()
        {
            Table("UCENIK");
            Id(x => x.IdUcenika, "ID_UCENIKA").GeneratedBy.Sequence("SEQ_UCENIK");
            Map(x => x.Ime, "IME");
            Map(x => x.Prezime, "PREZIME");
            Map(x => x.Pol, "POL");
            Map(x => x.DatumRodjenja, "DATUM_RODJENJA");
            Map(x => x.GodineMagijskogSkolovanja, "GODINE_MAGIJSKOG_SKOLOVANJA");

            // Veza N:1 ka Kraljevstvu
            References(x => x.Kraljevstvo, "KRALJEVSTVO");

            // Veza N:1 ka Osnovnoj specijalnosti
            // KLJUČNA IZMENA 1: Ne stavljamo Cascade.All() ovde!
            References(x => x.OsnovnaSpecijalnost, "OSNOVNA_SPECIJALNOST").Cascade.None();

            // Veza 1:N ka Molbama - ovo je OK, jer molba pripada samo jednom učeniku
            HasMany(x => x.Molbe).KeyColumn("ID_UCENIKA").LazyLoad().Cascade.AllDeleteOrphan().Inverse();

            // Mapiranje M:N veze za sporedne specijalnosti
            // KLJUČNA IZMENA 2: Cascade mora biti ispravan
            HasManyToMany(x => x.SporedneSpecijalnosti)
                .Table("UCENIK_SPOREDNE_SPECIJALNOSTI")
                .ParentKeyColumn("ID_UCENIKA")
                .ChildKeyColumn("ID_SPECIJALNOSTI")
                .LazyLoad()
                .Cascade.SaveUpdate(); // <-- SAMO SaveUpdate, NIKAKO All ili Delete
        }
    }
}
