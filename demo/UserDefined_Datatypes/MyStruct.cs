using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace demo.UserDefined_Datatypes
{
    // What Can You Write Inside struct ?
    //  1. Attributes [Fields] => Member Variable
    //  2. Functions [Constructor , Getter Setter , Method]
    //  3. Properties [Full Property , Automatic Property , Indexer]
    //  4. Events

    // Access Modifier Allowed Inside struct ?
    // 1. Private [ Default Inside ]
    // 4. Internal [default for class itself]
    // 6. Public


    // Default Access Modifier Allowed Inside struct ?
    // private

    // Default Access Modifier Allowed With struct Itself ?
    // Internal  
    internal class MyStruct
    {
        // 1.Attribute
        int MyAttribute; //  Attribute With Private Access Modifier [Default]

        // 2. Functions
        internal void MyFun()
        {
            Console.WriteLine("Helli");
        }

        // 2. Properties

        public int MyProperty { get; set; } // Propertu With public Access Modifier

        // 4. Events
    }
}
