using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace demo
{
    internal class User
    {
        public int ID {  get; set; }
        //public bool[] Permissions { get; set; } = new bool[4];

        public Permissions Permission { get; set; }
    }
}
