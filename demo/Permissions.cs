using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace demo
{
    // deal with Thim In single Bits
    // Byte = 8 Bits
    [Flags]
    internal enum Permissions : Byte
    {
        // first 1 is active
        Delete = 1, // 0000 0001
        
        // second 1 is active
        Execute = 2, // 0000 0010
        
        // Third 1 is active
        Read = 4, // 0000 0100

        // Fourth 1 is active
        Write = 8 // 0000 1000

    }
}
