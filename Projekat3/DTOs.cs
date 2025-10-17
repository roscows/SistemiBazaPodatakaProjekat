using NHibernate;
using Projekat2.Entiteti;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projekat2.DTOs
{
    #region Učenik

    public class UcenikPregled
    {
        public int Id { get; set; }
        public string Ime { get; set; }
        public string Prezime { get; set; }
        public string KraljevstvoNaziv { get; set; }
    }

    public class UcenikDetalji
    {
        public int Id { get; set; }
        public string Ime { get; set; }
        public string Prezime { get; set; }
        public string Pol { get; set; }
        public DateTime DatumRodjenja { get; set; }
        public int GodineMagijskogSkolovanja { get; set; }
        public KraljevstvoPregled Kraljevstvo { get; set; }
        public MagijskaSpecijalnostPregled OsnovnaSpecijalnost { get; set; }
        public List<MagijskaSpecijalnostPregled> SporedneSpecijalnosti { get; set; } = new List<MagijskaSpecijalnostPregled>();
    }

    #endregion

    #region Pomoćni DTOs

    public class KraljevstvoPregled
    {
        public string Naziv { get; set; }
        public string Kontinent { get; set; }
    }

    public class MagijskaSpecijalnostPregled
    {
        public int Id { get; set; }
        public string Naziv { get; set; }
    }
    public class MagijskaSpecijalnostDetalji
    {
        public int Id { get; set; }
        public string NazivSpecijalnosti { get; set; }
    }

    public class KraljevstvoDetalji
    {
        public string Naziv { get; set; }
        public string Kontinent { get; set; }
        public string TitulaVladara { get; set; }
        public string ImeVladara { get; set; }
    }

    #endregion

    #region Zmaj i Tim

    public class ZmajPregled
    {
        public string ImeZmaja { get; set; }
        public string Vrsta { get; set; }
        public string NazivRase { get; set; }
        public string TipZmaja { get; set; }
        public string Status { get; set; }
    }

    public class ZmajDetalji
    {
        public string ImeZmaja { get; set; }
        public string Vrsta { get; set; }
        public int Starost { get; set; }
        public decimal Tezina { get; set; } // decimal umesto double
        public string BojaKrljusti { get; set; }
        public int NivoPoslusnosti { get; set; }
        public decimal MagicniAfinitet { get; set; } // decimal umesto double
        public string TipZmaja { get; set; }

        // Veze
        public RasaPregled Rasa { get; set; }
        public UcenikPregled TrenutniUcenik { get; set; } // Može biti null
        public TimPregled Tim { get; set; } // Može biti null
    }

    public class TimPregled
    {
        public int Id { get; set; }
        public int BrojBorbi { get; set; }
        public int BrojMisija { get; set; }
        public string ImeVodje { get; set; }
    }

    public class RasaPregled
    {
        public int Id { get; set; }
        public string Naziv { get; set; }
    }

    #endregion

    #region Trener

    public class TrenerPregled
    {
        public int Id { get; set; }
        public string Ime { get; set; }
        public string Nadimak { get; set; }
        public string TipTrenera { get; set; }
    }

    public class TrenerDetalji
    {
        public int Id { get; set; }
        public string Ime { get; set; }
        public string Nadimak { get; set; }
        public string MagijskaSpecijalnost { get; set; }
        public int GodineIskustva { get; set; }
        public string TipTrenera { get; set; }

        // SADA SU SVI NON-NULLABLE DA ODGOVARAJU ENTITETIMA
        public decimal GodisnjaPlata { get; set; } // ISPRAVLJEN TYPO
        public DateTime DatumZaposlenja { get; set; }
        public string ZemljaPorekla { get; set; }
        public string Akademija { get; set; }
        public int GodinaPenzionisanja { get; set; }
    }
    public class TrenerStatistika
    {
        public int BrojJedinstvenihUcenika { get; set; }
        public int BrojJedinstvenihZmajeva { get; set; }
    }

    #endregion

    #region Arena i Trening

    public class ArenaPregled
    {
        public string NazivArene { get; set; }
        public string TipTerena { get; set; }
        public int MaksimalniBrojZmajeva { get; set; }
    }

    public class ArenaDetalji
    {
        public string NazivArene { get; set; }
        public string TipTerena { get; set; }
        public int MaksimalniBrojZmajeva { get; set; }
        public int NivoBarijeraDef { get; set; }
        public int NivoBarijeraOff { get; set; }
    }

    public class TreningPregled
    {
        public int Id { get; set; }
        public DateTime DatumPocetka { get; set; }
        public string ImeUcenika { get; set; }
        public string ImeZmaja { get; set; }
        public string ImeTrenera { get; set; }
        public string NazivArene { get; set; }
    }

    public class TreningDodaj
    {
        public DateTime DatumPocetka { get; set; }
        public int TezinaTreninga { get; set; }
        public string MagicniUslovi { get; set; }

        // Samo ID-jevi za povezivanje
        public int IdUcenika { get; set; }
        public string ImeZmaja { get; set; }
        public int IdTrenera { get; set; }
        public string NazivArene { get; set; }
    }

    #endregion

    #region Rasa Zmaja

    public class RasaDetalji
    {
        public int Id { get; set; }
        public string NazivRase { get; set; }
        public string AlternativniNazivi { get; set; }
        public string PravilaCuvanjaIshrane { get; set; }
        public string MagijskeSposobnosti { get; set; }
    }

    #endregion

    #region Molba
    public class MolbaPregled
    {
        public int Id { get; set; }
        public DateTime DatumSlanja { get; set; }
        public bool Primljen { get; set; } 
        public int? MestoNaRangu { get; set; }
    }

    public class MolbaDetalji
    {
        public int Id { get; set; }
        public int IdUcenika { get; set; }
        public DateTime DatumSlanja { get; set; } 
        public string Sadrzaj { get; set; }
        public decimal OcenaMagijskogPotencijala { get; set; } 
        public bool Primljen { get; set; } 
        public int? SkolskaGodina { get; set; }
        public int? MestoNaRangListi { get; set; }
        public string ObrazlozenjeOdbijanja { get; set; }

        public List<ZmajPregled> ZeljeniZmajevi { get; set; } = new List<ZmajPregled>();
    }

    #endregion

    #region Istorija

    public class TreningIstorijaPregled
    {
        public DateTime DatumPocetka { get; set; }
        public string Ucenik { get; set; }
        public string Trener { get; set; }
        public string Arena { get; set; }
    }

    #endregion

    #region Izvestaji

    public class KraljevstvoStatistika
    {
        public string NazivKraljevstva { get; set; }
        public long BrojUcenika { get; set; } // long je sigurniji za Count()
        public double ProsecnaOcena { get; set; }
        public long BrojZmajevaKojeTreniraju { get; set; }
    }

    #endregion
}
