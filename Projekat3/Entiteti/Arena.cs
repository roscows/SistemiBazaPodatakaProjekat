using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projekat2.Entiteti
{
    public class Arena
    {
        public virtual string NazivArene { get; set; }
        public virtual string TipTerena { get; set; }
        public virtual int MaksimalanBrojZmajeva { get; set; }
        public virtual int NivoMagBarDefanzivnih { get; set; }
        public virtual int NivoMagBarOfanzivnih { get; set; }

        public virtual IList<CuvarArene> Cuvari { get; set; } = new List<CuvarArene>();
        public virtual IList<Trening> Treninzi { get; set; } = new List<Trening>();
    }
}
