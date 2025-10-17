using NHibernate;
using Projekat2.Entiteti;
using System.Linq;
using System.Collections.Generic;
using System;
using NHibernate.Linq;
using Projekat2.DTOs;

namespace Projekat2
{
    public static class DTOManager
    {
        #region Učenik

        public static List<DTOs.UcenikPregled> VratiSveUcenike()
        {
            List<DTOs.UcenikPregled> ucenici = new List<DTOs.UcenikPregled>();
            using (NHibernate.ISession s = DataLayer.GetSession())
            {
                try
                {
                    var sviUcenici = s.Query<Ucenik>().ToList();

                    foreach (var u in sviUcenici)
                    {
                        ucenici.Add(new DTOs.UcenikPregled
                        {
                            Id = u.IdUcenika,
                            Ime = u.Ime,
                            Prezime = u.Prezime
                        });
                    }
                }
                catch (Exception ex)
                {
                    // U Web API, umesto MessageBox, baci exception ili loguj
                    throw new Exception($"Greška pri učitavanju učenika: {ex.Message}");
                }
            }
            return ucenici;
        }

        public static DTOs.UcenikDetalji VratiUcenika(int id)
        {
            using (NHibernate.ISession s = DataLayer.GetSession())
            {
                try
                {
                    Ucenik u = s.Get<Ucenik>(id);

                    if (u == null) return null;

                    return new DTOs.UcenikDetalji
                    {
                        Id = u.IdUcenika,
                        Ime = u.Ime,
                        Prezime = u.Prezime,
                        Pol = u.Pol,
                        DatumRodjenja = u.DatumRodjenja,
                        GodineMagijskogSkolovanja = u.GodineMagijskogSkolovanja,
                        Kraljevstvo = new DTOs.KraljevstvoPregled { Naziv = u.Kraljevstvo?.Naziv },
                        OsnovnaSpecijalnost = u.OsnovnaSpecijalnost != null ? new DTOs.MagijskaSpecijalnostPregled { Id = u.OsnovnaSpecijalnost.IdSpecijalnosti, Naziv = u.OsnovnaSpecijalnost.NazivSpecijalnosti } : null,
                        SporedneSpecijalnosti = u.SporedneSpecijalnosti.Select(ss => new DTOs.MagijskaSpecijalnostPregled { Id = ss.IdSpecijalnosti, Naziv = ss.NazivSpecijalnosti }).ToList()
                    };
                }
                catch (Exception ex)
                {
                    throw new Exception($"Greška pri učitavanju detalja učenika: {ex.Message}");
                }
            }
        }

        public static void SacuvajUcenika(DTOs.UcenikDetalji ucenikDTO)
        {
            using (NHibernate.ISession s = DataLayer.GetSession())
            using (ITransaction tx = s.BeginTransaction())
            {
                try
                {
                    Ucenik ucenik;
                    if (ucenikDTO.Id == 0)
                    {
                        ucenik = new Ucenik();
                    }
                    else
                    {
                        ucenik = s.Load<Ucenik>(ucenikDTO.Id);
                    }

                    ucenik.Ime = ucenikDTO.Ime;
                    ucenik.Prezime = ucenikDTO.Prezime;
                    ucenik.Pol = ucenikDTO.Pol;
                    ucenik.DatumRodjenja = ucenikDTO.DatumRodjenja;
                    ucenik.GodineMagijskogSkolovanja = ucenikDTO.GodineMagijskogSkolovanja;
                    ucenik.Kraljevstvo = s.Load<Kraljevstvo>(ucenikDTO.Kraljevstvo.Naziv);
                    ucenik.OsnovnaSpecijalnost = s.Load<MagijskaSpecijalnost>(ucenikDTO.OsnovnaSpecijalnost.Id);

                    ucenik.SporedneSpecijalnosti.Clear();
                    foreach (var specDTO in ucenikDTO.SporedneSpecijalnosti)
                    {
                        ucenik.SporedneSpecijalnosti.Add(s.Load<MagijskaSpecijalnost>(specDTO.Id));
                    }

                    s.SaveOrUpdate(ucenik);
                    tx.Commit();
                }
                catch (Exception ex)
                {
                    tx.Rollback();
                    throw new Exception($"Greška pri čuvanju učenika: {ex.Message}");
                }
            }
        }

        public static void ObrisiUcenika(int id)
        {
            using (NHibernate.ISession s = DataLayer.GetSession())
            using (ITransaction tx = s.BeginTransaction())
            {
                try
                {
                    Ucenik u = s.Load<Ucenik>(id);
                    s.Delete(u);
                    tx.Commit();
                }
                catch (Exception ex)
                {
                    tx.Rollback();
                    throw new Exception($"Greška pri brisanju učenika: {ex.Message}");
                }
            }
        }

        public static List<DTOs.UcenikPregled> VratiUcenikeIzKraljevstva(string nazivKraljevstva)
        {
            List<DTOs.UcenikPregled> ucenici = new List<DTOs.UcenikPregled>();
            using (NHibernate.ISession s = DataLayer.GetSession())
            {
                try
                {
                    var sviUcenici = s.Query<Ucenik>()
                                       .Where(u => u.Kraljevstvo.Naziv == nazivKraljevstva)
                                       .ToList();

                    foreach (var u in sviUcenici)
                    {
                        ucenici.Add(new DTOs.UcenikPregled { Id = u.IdUcenika, Ime = u.Ime, Prezime = u.Prezime });
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception(ex.Message);
                }
            }
            return ucenici;
        }

        public static DTOs.UcenikPregled PronadjiNajboljegUcenika()
        {
            using (NHibernate.ISession s = DataLayer.GetSession())
            {
                try
                {
                    var najboljaMolba = s.Query<Molba>()
                                          .OrderByDescending(m => m.OcenaMagijskogPotencijala)
                                          .Fetch(m => m.Ucenik)
                                          .FirstOrDefault();

                    if (najboljaMolba == null || najboljaMolba.Ucenik == null) return null;

                    return new DTOs.UcenikPregled
                    {
                        Id = najboljaMolba.Ucenik.IdUcenika,
                        Ime = najboljaMolba.Ucenik.Ime,
                        Prezime = najboljaMolba.Ucenik.Prezime
                    };
                }
                catch (Exception ex)
                {
                    throw new Exception(ex.Message);
                }
            }
        }

        #endregion

        #region Pomoćne Metode

        public static class DashboardManager
        {
            public static (int, int, int) VratiOsnovnuStatistiku()
            {
                using (NHibernate.ISession s = DataLayer.GetSession())
                {
                    try
                    {
                        int brojUcenika = s.Query<Ucenik>().Count();
                        int brojZmajeva = s.Query<Zmaj>().Count();
                        int brojSlobodnih = s.Query<Zmaj>().Count(z => z.TrenutniUcenik == null && z.Tim == null);
                        return (brojUcenika, brojZmajeva, brojSlobodnih);
                    }
                    catch (Exception ex)
                    {
                        throw new Exception(ex.Message);
                    }
                }
            }
        }

        public static List<DTOs.RasaPregled> VratiSveRase()
        {
            List<DTOs.RasaPregled> rase = new List<DTOs.RasaPregled>();
            using (NHibernate.ISession s = DataLayer.GetSession())
            {
                try
                {
                    var sve = s.Query<ZmajevaRasa>().ToList();
                    foreach (var r in sve)
                    {
                        rase.Add(new DTOs.RasaPregled { Id = r.IdRase, Naziv = r.NazivRase });
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception($"Greška pri učitavanju rasa zmajeva: {ex.Message}");
                }
            }
            return rase;
        }

        public static List<DTOs.KraljevstvoPregled> VratiSvaKraljevstva()
        {
            List<DTOs.KraljevstvoPregled> kraljevstva = new List<DTOs.KraljevstvoPregled>();
            using (NHibernate.ISession s = DataLayer.GetSession())
            {
                try
                {
                    var svi = s.Query<Kraljevstvo>().ToList();
                    foreach (var k in svi)
                    {
                        kraljevstva.Add(new DTOs.KraljevstvoPregled { Naziv = k.Naziv });
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception($"Greška pri učitavanju kraljevstava: {ex.Message}");
                }
            }
            return kraljevstva;
        }

        public static List<DTOs.MagijskaSpecijalnostPregled> VratiSveSpecijalnosti()
        {
            List<DTOs.MagijskaSpecijalnostPregled> specijalnosti = new List<DTOs.MagijskaSpecijalnostPregled>();
            using (NHibernate.ISession s = DataLayer.GetSession())
            {
                try
                {
                    var sve = s.Query<MagijskaSpecijalnost>().ToList();
                    foreach (var ms in sve)
                    {
                        specijalnosti.Add(new DTOs.MagijskaSpecijalnostPregled { Id = ms.IdSpecijalnosti, Naziv = ms.NazivSpecijalnosti });
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception($"Greška pri učitavanju specijalnosti: {ex.Message}");
                }
            }
            return specijalnosti;
        }

        public static List<DTOs.TreningIstorijaPregled> VratiIstorijuTreningaZaZmaja(string imeZmaja)
        {
            List<DTOs.TreningIstorijaPregled> istorija = new List<DTOs.TreningIstorijaPregled>();
            using (NHibernate.ISession s = DataLayer.GetSession())
            {
                try
                {
                    var treninzi = s.Query<Trening>()
                                    .Where(t => t.Zmaj.ImeZmaja == imeZmaja)
                                    .Fetch(t => t.Ucenik)
                                    .Fetch(t => t.Trener)
                                    .Fetch(t => t.Arena)
                                    .OrderByDescending(t => t.DatumPocetka)
                                    .ToList();

                    foreach (var t in treninzi)
                    {
                        istorija.Add(new DTOs.TreningIstorijaPregled
                        {
                            DatumPocetka = t.DatumPocetka,
                            Ucenik = $"{t.Ucenik.Ime} {t.Ucenik.Prezime}",
                            Trener = t.Trener.Ime,
                            Arena = t.Arena.NazivArene
                        });
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception(ex.Message);
                }
            }
            return istorija;
        }

        #endregion

        #region Zmaj i Tim

        public static List<DTOs.ZmajPregled> VratiSveZmajeve()
        {
            List<DTOs.ZmajPregled> zmajevi = new List<DTOs.ZmajPregled>();
            using (NHibernate.ISession s = DataLayer.GetSession())
            {
                try
                {
                    var sviZmajevi = s.Query<Zmaj>()
                                      .Fetch(z => z.Rasa)
                                      .Fetch(z => z.TrenutniUcenik)
                                      .Fetch(z => z.Tim)
                                      .ThenFetch(t => t.VodjaZmaj)
                                      .ToList();

                    foreach (var z in sviZmajevi)
                    {
                        string status = "Slobodan";
                        if (z.TrenutniUcenik != null)
                            status = $"Dodeljen: {z.TrenutniUcenik.Ime} {z.TrenutniUcenik.Prezime}";
                        else if (z.Tim != null)
                            status = $"U timu ID: {z.Tim.TimId}";

                        zmajevi.Add(new DTOs.ZmajPregled
                        {
                            ImeZmaja = z.ImeZmaja,
                            Vrsta = z.Vrsta,
                            NazivRase = z.Rasa?.NazivRase,
                            TipZmaja = z.TipZmaja,
                            Status = status
                        });
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception($"Greška pri učitavanju zmajeva: {ex.Message}");
                }
            }
            return zmajevi;
        }

        public static List<DTOs.ZmajPregled> VratiSveSlobodneZmajeve()
        {
            List<DTOs.ZmajPregled> zmajevi = new List<DTOs.ZmajPregled>();
            using (NHibernate.ISession s = DataLayer.GetSession())
            {
                try
                {
                    var slobodni = s.Query<Zmaj>().Where(z => z.TrenutniUcenik == null && z.TipZmaja == "obicni").ToList();
                    foreach (var z in slobodni)
                    {
                        zmajevi.Add(new DTOs.ZmajPregled { ImeZmaja = z.ImeZmaja, Vrsta = z.Vrsta });
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception(ex.Message);
                }
            }
            return zmajevi;
        }

        public static DTOs.ZmajPregled PronadjiNajstarijegZmajaRase(int idRase)
        {
            using (NHibernate.ISession s = DataLayer.GetSession())
            {
                try
                {
                    var najstarijiZmaj = s.Query<Zmaj>()
                                            .Where(z => z.Rasa.IdRase == idRase)
                                            .OrderByDescending(z => z.Starost)
                                            .FirstOrDefault();

                    if (najstarijiZmaj == null) return null;

                    return new DTOs.ZmajPregled
                    {
                        ImeZmaja = najstarijiZmaj.ImeZmaja,
                        Vrsta = najstarijiZmaj.Vrsta,
                    };
                }
                catch (Exception ex)
                {
                    throw new Exception(ex.Message);
                }
            }
        }

        public static void DodeliZmajaUceniku(int idUcenika, string imeZmaja)
        {
            using (NHibernate.ISession s = DataLayer.GetSession())
            using (ITransaction tx = s.BeginTransaction())
            {
                try
                {
                    Zmaj z = s.Load<Zmaj>(imeZmaja);
                    Ucenik u = s.Load<Ucenik>(idUcenika);
                    z.TrenutniUcenik = u;
                    s.Update(z);
                    tx.Commit();
                }
                catch (Exception ex)
                {
                    tx.Rollback();
                    throw new Exception(ex.Message);
                }
            }
        }

        public static DTOs.ZmajDetalji VratiZmaja(string ime)
        {
            using (NHibernate.ISession s = DataLayer.GetSession())
            {
                try
                {
                    Zmaj z = s.Get<Zmaj>(ime);
                    if (z == null) return null;

                    return new DTOs.ZmajDetalji
                    {
                        ImeZmaja = z.ImeZmaja,
                        Vrsta = z.Vrsta,
                        Starost = z.Starost,
                        Tezina = z.Tezina,
                        BojaKrljusti = z.BojaKrljusti,
                        NivoPoslusnosti = z.NivoPoslusnosti,
                        MagicniAfinitet = z.MagicniAfinitet,
                        TipZmaja = z.TipZmaja,
                        Rasa = z.Rasa != null ? new DTOs.RasaPregled { Id = z.Rasa.IdRase, Naziv = z.Rasa.NazivRase } : null,
                        TrenutniUcenik = z.TrenutniUcenik != null ? new DTOs.UcenikPregled { Id = z.TrenutniUcenik.IdUcenika, Ime = z.TrenutniUcenik.Ime, Prezime = z.TrenutniUcenik.Prezime } : null,
                        Tim = z.Tim != null ? new DTOs.TimPregled { Id = z.Tim.TimId } : null
                    };
                }
                catch (Exception ex)
                {
                    throw new Exception($"Greška pri učitavanju zmaja: {ex.Message}");
                }
            }
        }

        public static void SacuvajZmaja(DTOs.ZmajDetalji zmajDTO)
        {
            using (NHibernate.ISession s = DataLayer.GetSession())
            using (ITransaction tx = s.BeginTransaction())
            {
                try
                {
                    Zmaj zmaj = s.Get<Zmaj>(zmajDTO.ImeZmaja);

                    if (zmaj == null)
                    {
                        zmaj = new Zmaj();
                        zmaj.ImeZmaja = zmajDTO.ImeZmaja;
                    }

                    zmaj.Vrsta = zmajDTO.Vrsta;
                    zmaj.Starost = zmajDTO.Starost;
                    zmaj.Tezina = zmajDTO.Tezina;
                    zmaj.BojaKrljusti = zmajDTO.BojaKrljusti;
                    zmaj.NivoPoslusnosti = zmajDTO.NivoPoslusnosti;
                    zmaj.MagicniAfinitet = zmajDTO.MagicniAfinitet;
                    zmaj.TipZmaja = zmajDTO.TipZmaja;

                    if (zmajDTO.Rasa != null)
                        zmaj.Rasa = s.Load<ZmajevaRasa>(zmajDTO.Rasa.Id);

                    zmaj.TrenutniUcenik = zmajDTO.TrenutniUcenik != null ? s.Load<Ucenik>(zmajDTO.TrenutniUcenik.Id) : null;
                    zmaj.Tim = zmajDTO.Tim != null ? s.Load<TimZmajeva>(zmajDTO.Tim.Id) : null;

                    s.SaveOrUpdate(zmaj);
                    tx.Commit();
                }
                catch (Exception ex)
                {
                    tx.Rollback();
                    throw new Exception($"Greška pri čuvanju zmaja: {ex.Message}");
                }
            }
        }

        public static void ObrisiZmaja(string ime)
        {
            using (NHibernate.ISession s = DataLayer.GetSession())
            using (ITransaction tx = s.BeginTransaction())
            {
                try
                {
                    Zmaj zmajZaBrisanje = s.Get<Zmaj>(ime);

                    if (zmajZaBrisanje != null)
                    {
                        s.Delete(zmajZaBrisanje);
                        tx.Commit();
                    }
                }
                catch (Exception ex)
                {
                    tx.Rollback();
                    throw new Exception($"Greška pri brisanju zmaja: {ex.Message}");
                }
            }
        }

        public static List<DTOs.TimPregled> VratiSveTimove()
        {
            List<DTOs.TimPregled> timovi = new List<DTOs.TimPregled>();
            using (NHibernate.ISession s = DataLayer.GetSession())
            {
                try
                {
                    var sviTimovi = s.Query<TimZmajeva>()
                                     .Fetch(t => t.VodjaZmaj)
                                     .ToList();

                    foreach (var t in sviTimovi)
                    {
                        timovi.Add(new DTOs.TimPregled
                        {
                            Id = t.TimId,
                            BrojBorbi = t.BrojBorbi,
                            BrojMisija = t.BrojMisija,
                            ImeVodje = t.VodjaZmaj?.ImeZmaja ?? "Nema vođe"
                        });
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception($"Greška pri učitavanju timova: {ex.Message}");
                }
            }
            return timovi;
        }

        public static void DodajNoviTim()
        {
            using (NHibernate.ISession s = DataLayer.GetSession())
            using (ITransaction tx = s.BeginTransaction())
            {
                try
                {
                    TimZmajeva noviTim = new TimZmajeva
                    {
                        BrojBorbi = 0,
                        BrojMisija = 0
                    };

                    s.Save(noviTim);
                    tx.Commit();
                }
                catch (Exception ex)
                {
                    tx.Rollback();
                    throw new Exception($"Greška pri dodavanju tima: {ex.Message}");
                }
            }
        }

        public static void ObrisiTim(int id)
        {
            using (NHibernate.ISession s = DataLayer.GetSession())
            using (ITransaction tx = s.BeginTransaction())
            {
                try
                {
                    TimZmajeva tim = s.Load<TimZmajeva>(id);

                    var clanovi = s.Query<Zmaj>().Where(z => z.Tim.TimId == id).ToList();
                    foreach (var clan in clanovi)
                    {
                        clan.Tim = null;
                        s.Update(clan);
                    }

                    s.Delete(tim);
                    tx.Commit();
                }
                catch (Exception ex)
                {
                    tx.Rollback();
                    throw new Exception($"Greška pri brisanju tima: {ex.Message}");
                }
            }
        }

        public static List<DTOs.ZmajPregled> VratiSlobodneRezervneZmajeve()
        {
            List<DTOs.ZmajPregled> zmajevi = new List<DTOs.ZmajPregled>();
            using (NHibernate.ISession s = DataLayer.GetSession())
            {
                try
                {
                    var slobodni = s.Query<Zmaj>()
                                    .Where(z => z.TipZmaja == "rezerva" && z.Tim == null)
                                    .ToList();

                    foreach (var z in slobodni)
                    {
                        zmajevi.Add(new DTOs.ZmajPregled { ImeZmaja = z.ImeZmaja, Vrsta = z.Vrsta });
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception($"Greška: {ex.Message}");
                }
            }
            return zmajevi;
        }

        public static void PostaviVodjuTima(int idTima, string imeZmaja)
        {
            using (NHibernate.ISession s = DataLayer.GetSession())
            using (ITransaction tx = s.BeginTransaction())
            {
                try
                {
                    TimZmajeva tim = s.Get<TimZmajeva>(idTima);
                    Zmaj noviVodja = s.Get<Zmaj>(imeZmaja);

                    if (tim != null && noviVodja != null && noviVodja.Tim?.TimId == idTima)
                    {
                        tim.VodjaZmaj = noviVodja;
                        s.Update(tim);
                        tx.Commit();
                    }
                    else
                    {
                        throw new Exception("Greška: Zmaj nije član odabranog tima.");
                    }
                }
                catch (Exception ex)
                {
                    tx.Rollback();
                    throw new Exception(ex.Message);
                }
            }
        }

        public static List<DTOs.ZmajPregled> VratiClanoveTima(int idTima)
        {
            List<DTOs.ZmajPregled> zmajevi = new List<DTOs.ZmajPregled>();
            using (NHibernate.ISession s = DataLayer.GetSession())
            {
                try
                {
                    var clanovi = s.Query<Zmaj>().Where(z => z.Tim.TimId == idTima).ToList();
                    foreach (var z in clanovi)
                    {
                        zmajevi.Add(new DTOs.ZmajPregled { ImeZmaja = z.ImeZmaja });
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception(ex.Message);
                }
            }
            return zmajevi;
        }

        public static void DodajZmajaUTim(int idTima, string imeZmaja)
        {
            using (NHibernate.ISession s = DataLayer.GetSession())
            using (ITransaction tx = s.BeginTransaction())
            {
                try
                {
                    TimZmajeva tim = s.Load<TimZmajeva>(idTima);
                    Zmaj zmaj = s.Load<Zmaj>(imeZmaja);

                    zmaj.Tim = tim;
                    s.Update(zmaj);
                    tx.Commit();
                }
                catch (Exception ex)
                {
                    tx.Rollback();
                    throw new Exception($"Greška: {ex.Message}");
                }
            }
        }

        #endregion

        #region Trener

        public static DTOs.TrenerDetalji VratiTrenera(int id)
        {
            using (NHibernate.ISession s = DataLayer.GetSession())
            {
                try
                {
                    Trener t = s.Get<Trener>(id);
                    if (t == null) return null;

                    var trenerDTO = new DTOs.TrenerDetalji
                    {
                        Id = t.IdTrenera,
                        Ime = t.Ime,
                        Nadimak = t.Nadimak,
                        MagijskaSpecijalnost = t.MagijskaSpecijalnost,
                        GodineIskustva = t.GodineIskustva,
                        TipTrenera = t.TipTrenera
                    };

                    if (t.StalnoZaposlen != null)
                    {
                        trenerDTO.GodisnjaPlata = t.StalnoZaposlen.GodisnjaPlata;
                        trenerDTO.DatumZaposlenja = t.StalnoZaposlen.DatumZaposlenja;
                    }
                    if (t.Gostujuci != null)
                    {
                        trenerDTO.ZemljaPorekla = t.Gostujuci.ZemljaPorekla;
                        trenerDTO.Akademija = t.Gostujuci.Akademija;
                    }
                    if (t.Penzionisani != null)
                    {
                        trenerDTO.GodinaPenzionisanja = t.Penzionisani.GodinaPenzionisanja;
                    }

                    return trenerDTO;
                }
                catch (Exception ex)
                {
                    throw new Exception($"Greška: {ex.Message}");
                }
            }
        }

        public static DTOs.TrenerStatistika VratiStatistikuTrenera(int idTrenera)
        {
            using (NHibernate.ISession s = DataLayer.GetSession())
            {
                try
                {
                    var brojUcenika = s.Query<Trening>()
                                         .Where(t => t.Trener.IdTrenera == idTrenera)
                                         .Select(t => t.Ucenik.IdUcenika)
                                         .Distinct()
                                         .Count();

                    var brojZmajeva = s.Query<ZmajIstorijaTrenera>()
                                         .Where(h => h.Trener.IdTrenera == idTrenera)
                                         .Select(h => h.Zmaj.ImeZmaja)
                                         .Distinct()
                                         .Count();

                    return new DTOs.TrenerStatistika { BrojJedinstvenihUcenika = brojUcenika, BrojJedinstvenihZmajeva = brojZmajeva };
                }
                catch (Exception ex)
                {
                    throw new Exception(ex.Message);
                }
            }
        }

        public static void SacuvajTrenera(DTOs.TrenerDetalji trenerDTO)
        {
            using (NHibernate.ISession s = DataLayer.GetSession())
            using (ITransaction tx = s.BeginTransaction())
            {
                try
                {
                    if (trenerDTO.Id == 0)
                    {
                        var trener = new Trener();
                        PopuniTrenera(trener, trenerDTO);
                        s.Save(trener);
                        s.Flush();
                        KreirajSpecijalizaciju(s, trener, trenerDTO);
                    }
                    else
                    {
                        using (NHibernate.ISession cleanupSession = DataLayer.GetSession())
                        using (ITransaction cleanupTx = cleanupSession.BeginTransaction())
                        {
                            cleanupSession.CreateSQLQuery($"DELETE FROM STALNO_ZAPOSLEN_TRENER WHERE ID_TRENERA = {trenerDTO.Id}").ExecuteUpdate();
                            cleanupSession.CreateSQLQuery($"DELETE FROM GOSTUJUCI_TRENER WHERE ID_TRENERA = {trenerDTO.Id}").ExecuteUpdate();
                            cleanupSession.CreateSQLQuery($"DELETE FROM PENZIONISANI_TRENER WHERE ID_TRENERA = {trenerDTO.Id}").ExecuteUpdate();
                            cleanupTx.Commit();
                        }

                        var trener = s.Get<Trener>(trenerDTO.Id);
                        PopuniTrenera(trener, trenerDTO);
                        s.Update(trener);
                        s.Flush();
                        KreirajSpecijalizaciju(s, trener, trenerDTO);
                    }

                    tx.Commit();
                }
                catch (Exception ex)
                {
                    tx.Rollback();
                    throw new Exception($"Greška pri čuvanju trenera: {ex.Message}");
                }
            }
        }

        private static void PopuniTrenera(Trener trener, DTOs.TrenerDetalji dto)
        {
            trener.Ime = dto.Ime;
            trener.Nadimak = dto.Nadimak;
            trener.MagijskaSpecijalnost = dto.MagijskaSpecijalnost;
            trener.GodineIskustva = dto.GodineIskustva;
            trener.TipTrenera = dto.TipTrenera;
        }

        private static void KreirajSpecijalizaciju(NHibernate.ISession s, Trener trener, DTOs.TrenerDetalji dto)
        {
            switch (trener.TipTrenera)
            {
                case "stalno_zaposlen":
                    var szt = new StalnoZaposlenTrener
                    {
                        IdTrenera = trener.IdTrenera,
                        GodisnjaPlata = dto.GodisnjaPlata,
                        DatumZaposlenja = dto.DatumZaposlenja,
                        Trener = trener
                    };
                    s.Merge(szt);
                    break;

                case "gostujuci":
                    var gt = new GostujuciTrener
                    {
                        IdTrenera = trener.IdTrenera,
                        ZemljaPorekla = dto.ZemljaPorekla,
                        Akademija = dto.Akademija,
                        Trener = trener
                    };
                    s.Merge(gt);
                    break;

                case "penzionisani":
                    var pt = new PenzionisaniTrener
                    {
                        IdTrenera = trener.IdTrenera,
                        GodinaPenzionisanja = dto.GodinaPenzionisanja,
                        Trener = trener
                    };
                    s.Merge(pt);
                    break;
            }
        }

        public static List<DTOs.TrenerPregled> VratiSveTrenere()
        {
            List<DTOs.TrenerPregled> treneri = new List<DTOs.TrenerPregled>();
            using (NHibernate.ISession s = DataLayer.GetSession())
            {
                try
                {
                    var sviTreneri = s.Query<Trener>().ToList();

                    foreach (var t in sviTreneri)
                    {
                        treneri.Add(new DTOs.TrenerPregled
                        {
                            Id = t.IdTrenera,
                            Ime = t.Ime,
                            Nadimak = t.Nadimak,
                            TipTrenera = t.TipTrenera
                        });
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception($"Greška pri učitavanju trenera: {ex.Message}");
                }
            }
            return treneri;
        }

        public static void ObrisiTrenera(int idTrenera)
        {
            using (NHibernate.ISession s = DataLayer.GetSession())
            using (ITransaction tx = s.BeginTransaction())
            {
                try
                {
                    var brojTreninga = s.CreateSQLQuery("SELECT COUNT(*) FROM TRENING WHERE ID_TRENERA = :id")
                                      .SetParameter("id", idTrenera)
                                      .UniqueResult<long>();

                    if (brojTreninga > 0)
                    {
                        throw new Exception($"Ne možete obrisati trenera jer ima {brojTreninga} treninga.");
                    }

                    var brojIstorija = s.CreateSQLQuery("SELECT COUNT(*) FROM ZMAJ_ISTORIJA_TRENERA WHERE ID_TRENERA = :id")
                                      .SetParameter("id", idTrenera)
                                      .UniqueResult<long>();

                    if (brojIstorija > 0)
                    {
                        throw new Exception($"Ne možete obrisati trenera jer ima {brojIstorija} istorijskih zapisa sa zmajevima.");
                    }

                    s.CreateSQLQuery("DELETE FROM STALNO_ZAPOSLEN_TRENER WHERE ID_TRENERA = :id")
                     .SetParameter("id", idTrenera).ExecuteUpdate();
                    s.CreateSQLQuery("DELETE FROM GOSTUJUCI_TRENER WHERE ID_TRENERA = :id")
                     .SetParameter("id", idTrenera).ExecuteUpdate();
                    s.CreateSQLQuery("DELETE FROM PENZIONISANI_TRENER WHERE ID_TRENERA = :id")
                     .SetParameter("id", idTrenera).ExecuteUpdate();

                    s.CreateSQLQuery("DELETE FROM TRENER WHERE ID_TRENERA = :id")
                     .SetParameter("id", idTrenera).ExecuteUpdate();

                    tx.Commit();
                }
                catch (Exception ex)
                {
                    tx.Rollback();
                    throw new Exception($"Greška pri brisanju trenera: {ex.Message}");
                }
            }
        }

        #endregion

        #region Arena i Trening

        public static List<DTOs.ArenaPregled> VratiSveArene()
        {
            List<DTOs.ArenaPregled> arene = new List<DTOs.ArenaPregled>();
            using (NHibernate.ISession s = DataLayer.GetSession())
            {
                try
                {
                    var sveArene = s.Query<Arena>().ToList();
                    foreach (var a in sveArene)
                    {
                        arene.Add(new DTOs.ArenaPregled
                        {
                            NazivArene = a.NazivArene,
                            TipTerena = a.TipTerena,
                            MaksimalniBrojZmajeva = a.MaksimalanBrojZmajeva
                        });
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception(ex.Message);
                }
            }
            return arene;
        }

        public static void ObrisiArenu(string naziv)
        {
            using (NHibernate.ISession s = DataLayer.GetSession())
            using (ITransaction tx = s.BeginTransaction())
            {
                try
                {
                    Arena a = s.Load<Arena>(naziv);
                    s.Delete(a);
                    tx.Commit();
                }
                catch (Exception ex)
                {
                    tx.Rollback();
                    throw new Exception(ex.Message);
                }
            }
        }

        public static DTOs.ArenaDetalji VratiArenu(string naziv)
        {
            using (NHibernate.ISession s = DataLayer.GetSession())
            {
                try
                {
                    Arena a = s.Get<Arena>(naziv);
                    if (a == null) return null;

                    return new DTOs.ArenaDetalji
                    {
                        NazivArene = a.NazivArene,
                        TipTerena = a.TipTerena,
                        MaksimalniBrojZmajeva = a.MaksimalanBrojZmajeva,
                        NivoBarijeraDef = a.NivoMagBarDefanzivnih,
                        NivoBarijeraOff = a.NivoMagBarOfanzivnih
                    };
                }
                catch (Exception ex)
                {
                    throw new Exception(ex.Message);
                }
            }
        }

        public static void SacuvajArenu(DTOs.ArenaDetalji arenaDTO)
        {
            using (NHibernate.ISession s = DataLayer.GetSession())
            using (ITransaction tx = s.BeginTransaction())
            {
                try
                {
                    Arena arena;
                    var postojeca = s.Get<Arena>(arenaDTO.NazivArene);
                    if (postojeca == null)
                    {
                        arena = new Arena();
                        arena.NazivArene = arenaDTO.NazivArene;
                    }
                    else
                    {
                        arena = postojeca;
                    }

                    arena.TipTerena = arenaDTO.TipTerena;
                    arena.MaksimalanBrojZmajeva = arenaDTO.MaksimalniBrojZmajeva;
                    arena.NivoMagBarDefanzivnih = arenaDTO.NivoBarijeraDef;
                    arena.NivoMagBarOfanzivnih = arenaDTO.NivoBarijeraOff;

                    s.SaveOrUpdate(arena);
                    tx.Commit();
                }
                catch (Exception ex)
                {
                    tx.Rollback();
                    throw new Exception(ex.Message);
                }
            }
        }

        public static List<DTOs.TreningPregled> VratiTreningeZaArenu(string nazivArene)
        {
            List<DTOs.TreningPregled> treninzi = new List<DTOs.TreningPregled>();
            using (NHibernate.ISession s = DataLayer.GetSession())
            {
                try
                {
                    var sviTreninzi = s.Query<Trening>()
                                       .Where(t => t.Arena.NazivArene == nazivArene)
                                       .Fetch(t => t.Ucenik)
                                       .Fetch(t => t.Zmaj)
                                       .Fetch(t => t.Trener)
                                       .ToList();

                    foreach (var t in sviTreninzi)
                    {
                        treninzi.Add(new DTOs.TreningPregled
                        {
                            Id = t.IdTreninga,
                            DatumPocetka = t.DatumPocetka,
                            ImeUcenika = $"{t.Ucenik?.Ime} {t.Ucenik?.Prezime}",
                            ImeZmaja = t.Zmaj?.ImeZmaja,
                            ImeTrenera = t.Trener?.Ime
                        });
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception(ex.Message);
                }
            }
            return treninzi;
        }

        public static List<DTOs.TreningPregled> VratiSveTreninge()
        {
            List<DTOs.TreningPregled> treninzi = new List<DTOs.TreningPregled>();
            using (NHibernate.ISession s = DataLayer.GetSession())
            {
                try
                {
                    var sviTreninzi = s.Query<Trening>()
                                       .Fetch(t => t.Ucenik)
                                       .Fetch(t => t.Zmaj)
                                       .Fetch(t => t.Trener)
                                       .Fetch(t => t.Arena)
                                       .ToList();

                    foreach (var t in sviTreninzi)
                    {
                        treninzi.Add(new DTOs.TreningPregled
                        {
                            Id = t.IdTreninga,
                            DatumPocetka = t.DatumPocetka,
                            ImeUcenika = $"{t.Ucenik?.Ime} {t.Ucenik?.Prezime}",
                            ImeZmaja = t.Zmaj?.ImeZmaja,
                            ImeTrenera = t.Trener?.Ime,
                            NazivArene = t.Arena?.NazivArene
                        });
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception(ex.Message);
                }
            }
            return treninzi;
        }

        public static void DodajTrening(DTOs.TreningDodaj treningDTO)
        {
            using (NHibernate.ISession s = DataLayer.GetSession())
            using (ITransaction tx = s.BeginTransaction())
            {
                try
                {
                    Trening noviTrening = new Trening
                    {
                        DatumPocetka = treningDTO.DatumPocetka,
                        TezinaTreninga = treningDTO.TezinaTreninga,
                        MagicniUslovi = treningDTO.MagicniUslovi,
                        Ucenik = s.Load<Ucenik>(treningDTO.IdUcenika),
                        Zmaj = s.Load<Zmaj>(treningDTO.ImeZmaja),
                        Trener = s.Load<Trener>(treningDTO.IdTrenera),
                        Arena = s.Load<Arena>(treningDTO.NazivArene)
                    };

                    s.Save(noviTrening);
                    tx.Commit();
                }
                catch (Exception ex)
                {
                    tx.Rollback();
                    throw new Exception(ex.Message);
                }
            }
        }

        #endregion

        #region Kraljevstvo

        public static List<DTOs.KraljevstvoPregled> VratiSvaKraljevstvaZaPrikaz()
        {
            List<DTOs.KraljevstvoPregled> kraljevstva = new List<DTOs.KraljevstvoPregled>();
            using (NHibernate.ISession s = DataLayer.GetSession())
            {
                try
                {
                    var sva = s.Query<Kraljevstvo>().ToList();
                    foreach (var k in sva)
                    {
                        kraljevstva.Add(new DTOs.KraljevstvoPregled { Naziv = k.Naziv, Kontinent = k.Kontinent });
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception(ex.Message);
                }
            }
            return kraljevstva;
        }

        public static DTOs.KraljevstvoDetalji VratiKraljevstvo(string naziv)
        {
            using (NHibernate.ISession s = DataLayer.GetSession())
            {
                try
                {
                    Kraljevstvo k = s.Get<Kraljevstvo>(naziv);
                    if (k == null) return null;
                    return new DTOs.KraljevstvoDetalji
                    {
                        Naziv = k.Naziv,
                        Kontinent = k.Kontinent,
                        TitulaVladara = k.TitulaVladara,
                        ImeVladara = k.ImeVladara
                    };
                }
                catch (Exception ex)
                {
                    throw new Exception(ex.Message);
                }
            }
        }

        public static void SacuvajKraljevstvo(DTOs.KraljevstvoDetalji dto)
        {
            using (NHibernate.ISession s = DataLayer.GetSession())
            using (ITransaction tx = s.BeginTransaction())
            {
                try
                {
                    Kraljevstvo k;
                    var postojeca = s.Get<Kraljevstvo>(dto.Naziv);
                    if (postojeca == null) { k = new Kraljevstvo { Naziv = dto.Naziv }; }
                    else { k = postojeca; }

                    k.Kontinent = dto.Kontinent;
                    k.TitulaVladara = dto.TitulaVladara;
                    k.ImeVladara = dto.ImeVladara;

                    s.SaveOrUpdate(k);
                    tx.Commit();
                }
                catch (Exception ex)
                {
                    tx.Rollback();
                    throw new Exception(ex.Message);
                }
            }
        }

        public static void ObrisiKraljevstvo(string naziv)
        {
            using (NHibernate.ISession s = DataLayer.GetSession())
            using (ITransaction tx = s.BeginTransaction())
            {
                try
                {
                    Kraljevstvo k = s.Load<Kraljevstvo>(naziv);
                    s.Delete(k);
                    tx.Commit();
                }
                catch (Exception ex)
                {
                    tx.Rollback();
                    throw new Exception(ex.Message);
                }
            }
        }

        #endregion

        #region Magijska Specijalnost

        public static List<DTOs.MagijskaSpecijalnostPregled> VratiSveSpecijalnostiZaPrikaz()
        {
            List<DTOs.MagijskaSpecijalnostPregled> specijalnosti = new List<DTOs.MagijskaSpecijalnostPregled>();
            using (NHibernate.ISession s = DataLayer.GetSession())
            {
                try
                {
                    var sve = s.Query<MagijskaSpecijalnost>().ToList();
                    foreach (var ms in sve)
                    {
                        specijalnosti.Add(new DTOs.MagijskaSpecijalnostPregled { Id = ms.IdSpecijalnosti, Naziv = ms.NazivSpecijalnosti });
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception(ex.Message);
                }
            }
            return specijalnosti;
        }

        public static DTOs.MagijskaSpecijalnostDetalji VratiSpecijalnost(int id)
        {
            using (NHibernate.ISession s = DataLayer.GetSession())
            {
                try
                {
                    var ms = s.Get<MagijskaSpecijalnost>(id);
                    if (ms == null) return null;
                    return new DTOs.MagijskaSpecijalnostDetalji { Id = ms.IdSpecijalnosti, NazivSpecijalnosti = ms.NazivSpecijalnosti };
                }
                catch (Exception ex)
                {
                    throw new Exception(ex.Message);
                }
            }
        }

        public static void SacuvajSpecijalnost(DTOs.MagijskaSpecijalnostDetalji dto)
        {
            using (NHibernate.ISession s = DataLayer.GetSession())
            using (ITransaction tx = s.BeginTransaction())
            {
                try
                {
                    MagijskaSpecijalnost ms;
                    if (dto.Id == 0) { ms = new MagijskaSpecijalnost(); }
                    else { ms = s.Get<MagijskaSpecijalnost>(dto.Id); }

                    ms.NazivSpecijalnosti = dto.NazivSpecijalnosti;

                    s.SaveOrUpdate(ms);
                    tx.Commit();
                }
                catch (Exception ex)
                {
                    tx.Rollback();
                    throw new Exception(ex.Message);
                }
            }
        }

        public static void ObrisiSpecijalnost(int id)
        {
            using (NHibernate.ISession s = DataLayer.GetSession())
            using (ITransaction tx = s.BeginTransaction())
            {
                try
                {
                    var ms = s.Load<MagijskaSpecijalnost>(id);
                    s.Delete(ms);
                    tx.Commit();
                }
                catch (Exception ex)
                {
                    tx.Rollback();
                    throw new Exception(ex.Message);
                }
            }
        }

        #endregion

        #region Rasa Zmaja

        public static List<DTOs.RasaPregled> VratiSveRaseZaPrikaz()
        {
            List<DTOs.RasaPregled> rase = new List<DTOs.RasaPregled>();
            using (NHibernate.ISession s = DataLayer.GetSession())
            {
                try
                {
                    var sve = s.Query<ZmajevaRasa>().ToList();
                    foreach (var r in sve)
                    {
                        rase.Add(new DTOs.RasaPregled { Id = r.IdRase, Naziv = r.NazivRase });
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception(ex.Message);
                }
            }
            return rase;
        }

        public static DTOs.RasaDetalji VratiRasu(int id)
        {
            using (NHibernate.ISession s = DataLayer.GetSession())
            {
                try
                {
                    var r = s.Get<ZmajevaRasa>(id);
                    if (r == null) return null;
                    return new DTOs.RasaDetalji
                    {
                        Id = r.IdRase,
                        NazivRase = r.NazivRase,
                        AlternativniNazivi = r.AlternativniNazivi,
                        PravilaCuvanjaIshrane = r.PravilaCuvanjaIshrane,
                        MagijskeSposobnosti = r.MagijskeSposobnosti
                    };
                }
                catch (Exception ex)
                {
                    throw new Exception(ex.Message);
                }
            }
        }

        public static void SacuvajRasu(DTOs.RasaDetalji dto)
        {
            using (NHibernate.ISession s = DataLayer.GetSession())
            using (ITransaction tx = s.BeginTransaction())
            {
                try
                {
                    ZmajevaRasa r;
                    if (dto.Id == 0) { r = new ZmajevaRasa(); }
                    else { r = s.Get<ZmajevaRasa>(dto.Id); }

                    r.NazivRase = dto.NazivRase;
                    r.AlternativniNazivi = dto.AlternativniNazivi;
                    r.PravilaCuvanjaIshrane = dto.PravilaCuvanjaIshrane;
                    r.MagijskeSposobnosti = dto.MagijskeSposobnosti;

                    s.SaveOrUpdate(r);
                    tx.Commit();
                }
                catch (Exception ex)
                {
                    tx.Rollback();
                    throw new Exception(ex.Message);
                }
            }
        }

        public static void ObrisiRasu(int id)
        {
            using (NHibernate.ISession s = DataLayer.GetSession())
            using (ITransaction tx = s.BeginTransaction())
            {
                try
                {
                    var r = s.Load<ZmajevaRasa>(id);
                    s.Delete(r);
                    tx.Commit();
                }
                catch (Exception ex)
                {
                    tx.Rollback();
                    throw new Exception(ex.Message);
                }
            }
        }

        #endregion

        #region Molba

        public static List<DTOs.MolbaPregled> VratiSveMolbeZaUcenika(int idUcenika)
        {
            List<DTOs.MolbaPregled> molbe = new List<DTOs.MolbaPregled>();
            using (NHibernate.ISession s = DataLayer.GetSession())
            {
                try
                {
                    var sveMolbe = s.Query<Molba>().Where(m => m.Ucenik.IdUcenika == idUcenika).ToList();

                    foreach (var m in sveMolbe)
                    {
                        molbe.Add(new DTOs.MolbaPregled
                        {
                            Id = m.IdMolbe,
                            DatumSlanja = m.DatumSlanja,
                            Primljen = m.Primljen,
                            MestoNaRangu = m.MestoNaRangListi
                        });
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception(ex.Message);
                }
            }
            return molbe;
        }

        public static DTOs.MolbaDetalji VratiMolbu(int id)
        {
            using (NHibernate.ISession s = DataLayer.GetSession())
            {
                try
                {
                    Molba m = s.Get<Molba>(id);
                    if (m == null) return null;

                    var zeljeniZmajeviDTO = m.MolbaZmajevi.Select(mz => new DTOs.ZmajPregled { ImeZmaja = mz.Zmaj.ImeZmaja }).ToList();

                    return new DTOs.MolbaDetalji
                    {
                        Id = m.IdMolbe,
                        IdUcenika = m.Ucenik.IdUcenika,
                        DatumSlanja = m.DatumSlanja,
                        Sadrzaj = m.Sadrzaj,
                        OcenaMagijskogPotencijala = m.OcenaMagijskogPotencijala,
                        Primljen = m.Primljen,
                        SkolskaGodina = m.SkolskaGodina,
                        MestoNaRangListi = m.MestoNaRangListi,
                        ObrazlozenjeOdbijanja = m.ObrazlozenjeOdbijanja,
                        ZeljeniZmajevi = zeljeniZmajeviDTO
                    };
                }
                catch (Exception ex)
                {
                    throw new Exception(ex.Message);
                }
            }
        }

        public static void SacuvajMolbu(DTOs.MolbaDetalji dto)
        {
            using (NHibernate.ISession s = DataLayer.GetSession())
            using (ITransaction tx = s.BeginTransaction())
            {
                try
                {
                    Molba m;

                    if (dto.Id == 0)
                    {
                        m = new Molba();
                        m.Ucenik = s.Get<Ucenik>(dto.IdUcenika);
                    }
                    else
                    {
                        m = s.Get<Molba>(dto.Id);

                        s.CreateSQLQuery("DELETE FROM MOLBA_ZMAJEVI WHERE ID_MOLBE = :id")
                         .SetParameter("id", dto.Id).ExecuteUpdate();
                    }

                    m.DatumSlanja = dto.DatumSlanja;
                    m.Sadrzaj = dto.Sadrzaj;
                    m.OcenaMagijskogPotencijala = dto.OcenaMagijskogPotencijala;
                    m.Primljen = dto.Primljen;
                    m.SkolskaGodina = dto.SkolskaGodina;
                    m.MestoNaRangListi = dto.MestoNaRangListi;
                    m.ObrazlozenjeOdbijanja = dto.ObrazlozenjeOdbijanja;

                    s.SaveOrUpdate(m);
                    s.Flush();

                    int redosled = 1;
                    foreach (var zmajDto in dto.ZeljeniZmajevi)
                    {
                        s.CreateSQLQuery(@"INSERT INTO MOLBA_ZMAJEVI (ID_MOLBE, IME_ZMAJA, REDOSLED_ZELJI) 
                                   VALUES (:idMolbe, :imeZmaja, :redosled)")
                         .SetParameter("idMolbe", m.IdMolbe)
                         .SetParameter("imeZmaja", zmajDto.ImeZmaja)
                         .SetParameter("redosled", redosled++)
                         .ExecuteUpdate();
                    }

                    tx.Commit();
                }
                catch (Exception ex)
                {
                    tx.Rollback();
                    throw new Exception($"Greška pri čuvanju molbe: {ex.Message}");
                }
            }
        }

        public static void ObrisiMolbu(int id)
        {
            using (NHibernate.ISession s = DataLayer.GetSession())
            using (ITransaction tx = s.BeginTransaction())
            {
                try
                {
                    Molba m = s.Load<Molba>(id);
                    s.Delete(m);
                    tx.Commit();
                }
                catch (Exception ex)
                {
                    tx.Rollback();
                    throw new Exception(ex.Message);
                }
            }
        }

        #endregion

        #region Izvestaji

        public static List<DTOs.KraljevstvoStatistika> VratiStatistikuKraljevstava()
        {
            List<DTOs.KraljevstvoStatistika> statistika = new List<DTOs.KraljevstvoStatistika>();
            using (NHibernate.ISession s = DataLayer.GetSession())
            {
                try
                {
                    var osnovnaStatistika = s.Query<Ucenik>()
                                            .GroupBy(u => u.Kraljevstvo.Naziv)
                                            .Select(g => new
                                            {
                                                Naziv = g.Key,
                                                BrojUcenika = g.Count(),
                                                ProsecnaOcena = g.SelectMany(u => u.Molbe).Average(m => (double?)m.OcenaMagijskogPotencijala) ?? 0.0,
                                            })
                                            .ToList();

                    var brojZmajevaPoKraljevstvu = s.Query<Zmaj>()
                                                    .Where(z => z.TrenutniUcenik != null)
                                                    .GroupBy(z => z.TrenutniUcenik.Kraljevstvo.Naziv)
                                                    .Select(g => new
                                                    {
                                                        NazivKraljevstva = g.Key,
                                                        BrojZmajeva = g.Count()
                                                    })
                                                    .ToList()
                                                    .ToDictionary(x => x.NazivKraljevstva, x => (long)x.BrojZmajeva);

                    foreach (var stat in osnovnaStatistika)
                    {
                        long brojZmajeva = 0;
                        if (brojZmajevaPoKraljevstvu.ContainsKey(stat.Naziv))
                        {
                            brojZmajeva = brojZmajevaPoKraljevstvu[stat.Naziv];
                        }

                        statistika.Add(new DTOs.KraljevstvoStatistika
                        {
                            NazivKraljevstva = stat.Naziv,
                            BrojUcenika = stat.BrojUcenika,
                            ProsecnaOcena = stat.ProsecnaOcena,
                            BrojZmajevaKojeTreniraju = brojZmajeva
                        });
                    }

                    statistika = statistika.OrderByDescending(s => s.ProsecnaOcena).ToList();
                }
                catch (Exception ex)
                {
                    throw new Exception(ex.ToString());
                }
            }
            return statistika;
        }

        #endregion 
    }
}