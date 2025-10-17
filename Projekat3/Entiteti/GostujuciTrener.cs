using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projekat2.Entiteti
{
    public class GostujuciTrener
    {
        public virtual int IdTrenera { get; set; }
        public virtual string ZemljaPorekla { get; set; }
        public virtual string Akademija { get; set; }

        public virtual Trener Trener { get; set; }
    }
}
