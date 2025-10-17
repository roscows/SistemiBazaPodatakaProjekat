using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projekat2.Entiteti
{
    public class CuvarArene
    {
        public virtual int IdCuvara { get; set; }
        public virtual string TipCuvara { get; set; }
        public virtual int BrojCuvara { get; set; }

        public virtual Arena Arena { get; set; }
    }
}
