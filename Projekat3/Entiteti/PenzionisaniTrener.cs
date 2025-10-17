using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projekat2.Entiteti
{
    public class PenzionisaniTrener
    {
        public virtual int IdTrenera { get; set; }
        public virtual int GodinaPenzionisanja { get; set; }

        public virtual Trener Trener { get; set; }
    }
}
