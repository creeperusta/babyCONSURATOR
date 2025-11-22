using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baby
{
    public class baby
    {
        public string name { get; set; }
        public DateTime dateTime { get; set; }
        public baby()
        {
            dateTime = DateTime.Now;
        }
    }
}
