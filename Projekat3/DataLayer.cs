using FluentNHibernate.Cfg;
using FluentNHibernate.Cfg.Db;
using NHibernate;
using Projekat2.Entiteti;
using Projekat2.Mapiranja;
using Projekat2.Mapiranja.Projekat2.Mapiranja;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ISession = NHibernate.ISession;

namespace Projekat2
{
    class DataLayer
    {
        private static ISessionFactory _factory = null;
        private static object objLock = new object();

        // Function to open a session on demand
        public static ISession GetSession()
        {
            // If session factory is not created
            if (_factory == null)
            {
                lock (objLock)
                {
                    if (_factory == null)
                        _factory = CreateSessionFactory();
                }
            }

            return _factory.OpenSession(); // Return NHibernate.ISession directly
        }

        // Configuration and creation of session factory
        private static ISessionFactory CreateSessionFactory()
        {
            try
            {
                var cfg = OracleManagedDataClientConfiguration.Oracle10
                    .ShowSql()
                    .ConnectionString(c =>
                        c.Is("Data Source=gislab-oracle.elfak.ni.ac.rs:1521/SBP_PDB;User Id=S19233;Password=Jarvis123"));

                return Fluently.Configure()
                    .Database(cfg)
                    .Mappings(m => m.FluentMappings.AddFromAssemblyOf<KraljevstvoMapiranje>())
                    .BuildSessionFactory();
            }
            catch (Exception ec)
            {
                /* Logovanje greške!
                 * Console.ForegroundColor = ConsoleColor.Red;
                 * Console.Error.WriteLine(error);
                 * Nema potrebe, već se prikazuje identična greška.
                 */
                return null;
            }
        }
    }
}