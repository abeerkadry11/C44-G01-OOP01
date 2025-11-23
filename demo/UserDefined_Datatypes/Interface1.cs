using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace demo.UserDefined_Datatypes
{
    // What Can You Write Inside interface ?
    //  1. Signature For Property => C# 7
    //  1. Signature For Method => C# 7
    //  =3. Default Implemented Method => C# 8.0

    // Access Modifier Allowed Inside class ?
    // Member Without Default Implemented => any Except Private
    // Member With Default Implemented => any Access Modifier

    // Default Access Modifier Allowed Inside class ?
    // public 

    // Default Access Modifier Allowed With class Itself ?
    // Internal 
    internal interface IMyInterface1
    {
        //Signature For Property
        public int MyProperty { get; set; }

        // Signature For Method
        public void MuFun();

        // Default Implemented Method

        public void MyFun02()
        {
            Console.WriteLine(MyProperty);
        }
    }
}
