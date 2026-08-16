using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SWA
{
    public class clsTables
    {
        // constructor
        public clsTables(string col0 = null, string col1 = null, string col2 = null)
        {
            this.Column0 = col0;
            this.Column1 = col1;
            this.Column2 = col2;
        }

        // properties
        public string Column0 { get; set; }
        public string Column1 { get; set; }
        public string Column2 { get; set; }
    }

}
