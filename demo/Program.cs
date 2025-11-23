//#nullable disable

using Common;
using System.ComponentModel.Design;
namespace demo
{
    // What Can You Write Inside Namespace ?
    //  1. Class
    //  2. Struct
    //  3. Enum
    //  4. interface
    
    // Access Modifier Allowed Inside namespace ?
    // 1. Public
    // 2. Internal
    
    // Default Access Modifier Allowed Inside namespace?
    // Internal

    // There Is No Access Modifier With namespace Itself
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Boxing & UnBoxing

            #region Boxing [Value Type => Reference Type ] ( Implicit Casting - Safe)

            //int x = 100;
            //object obj = x;
            //// Boxing
            //// Implicit
            //// Take Copy From Value and Wrapping The Value In An Object

            //obj = 12.3; // Casting From Value Type [Double] => To Reference Type [Object] -> Boxing
            //obj = 'A'; // Casting From Value Type [Char] => To Reference Type [Object] -> Boxing
            //obj = 12.5f;// Casting From Value Type [float] => To Reference Type [Object] -> Boxing

            //Console.WriteLine(obj.GetType());
            #endregion

            #region UnBoxing [Reference Type => Value Type ] ( Explicit Casting - UnSafe)

            ////object obj = "Aliaa";
            ////int x = (int) obj; // InvalidCastException:
            ////obj = new int[] { 1, 2, 3 };
            ////int x = (int) obj; // InvalidCastException
            //// UnBoxing - Explicit - UnSafe

            //// object obj = "123";
            ////int x = (int) obj; // InvalidCastException


            ////object obj = "123";
            ////Console.WriteLine(obj.GetType()); // System.String
            ////int.TryParse(obj, out int x); // Compilation Error obj Is Not null Here

            //object obj = "123";
            //Console.WriteLine(obj.GetType()); // System.String
            //int.TryParse((string?)obj, out int x); // 123
            //Console.WriteLine(x);

            #endregion

            #endregion

            #region Nullable Type

            #region Nullable Value Type

            #region Example 01
            ////int x = 10;
            ////x = null; // InValid

            ////Nullable<int> y = 10;
            //Nullable<int> y = null; // Valid

            //int? z = null; // Valid

            #endregion

            #region Example 02
            ////int x = 10;
            ////int? y = x; // Valid - implicit Casting
            ////// X Can Hold Int Values Only
            ////// y Can Hold Int Values and null

            ////int? A = x; 
            ////int B = (int)A; // Valid - Explicit Casting

            ////int? c = null;
            ////int d = (int)c;
            ////// System.InvalidOperationException: Nullable object must have a value.
            ////// RunTime Error 
            //int? A = 10;
            //int B;
            ////Solutions
            //// 1
            //if(A is not null)
            //{
            //    B = (int)A;
            //}
            //else
            //{
            //    B = 0;
            //}

            //// 2
            //if(A.HasValue)
            //{
            //    B = A.Value;
            //}else
            //{
            //    B = 0;
            //}

            //// 3
            //B = A.HasValue ? A.Value : 0;

            //// 4 [Null Coalesing Operator ]
            //B = A ?? 0;

            //// 5
            //B = A.GetValueOrDefault();
            //Console.WriteLine(B);

            #endregion

            #endregion

            #region Nullable Reference Type
            ////#nullable disable
            //            string name01 = null; // warning
            //            Console.WriteLine(name01);
            ////#nullable enable
            //            string? name02 = null; // No warning - No Checks
            //            Console.WriteLine(name02);

            //            // Null Forgiving Operator
            //            string x = null!;

            #endregion

            #region Null-Condotional | Propagation Operator

            #region Example 01
            //int[] number = { 1, 2, 3 };

            //for (int i = 0; i < number.Length; i++)
            //{
            //    Console.WriteLine(number[i]);
            //}

            //int[] number = null;

            //for (int i = 0; i < number.Length; i++)
            //{
            //    Console.WriteLine(number[i]);
            //} // System.NullReferenceException:

            //int[] number = null;

            //// 1 (Better)
            //if(number is not null)
            //{ 
            //    for (int i = 0; i < number.Length; i++)
            //    {
            //        Console.WriteLine(number[i]);
            //    }
            //}
            //else
            //{
            //    // the Rest of Actions
            //}

            //    // 2
            //    for (int i = 0; i < number?.Length; i++)
            //    {
            //        Console.WriteLine(number[i]);
            //    }
            //// number?.Length
            //// numbers is null => return null
            //// numbers Value => return numbers.Length

            #endregion

            #region Example 02
            ////int[] numbers = null; // warning
            //int[]? numbers = null; // No warning


            ////int length = numbers.Length; // System.NullReferenceException:

            ////int length = numbers?.Length;
            //// numbers maybe null and it will be return null
            //// length can not hold null

            //// 1
            ////int? length = numbers?.Length;
            //// numbers maybe null and it will be return null
            //// length can hold null

            //// 2 [Null-Conditional + Null Coalesing]
            //int length = numbers?.Length ?? 0;
            //// numbers maybe null and it will be return null
            //// length  = 0

            #endregion
            #endregion

            #endregion

            #region Class Library
            //Product pro = new Product();
            //pro.ID = 10;
            //Console.WriteLine(pro.ID);

            #endregion

            #region Access Modifiers

            //TypeA typeA = new TypeA();

            ////typeA.x = 1 // Invalid Because It's private is Accessable within Its Scope Only
            ////typeA.y = 1; // Invalid internal is Accessable within Its Scope And in same Project Only
            //typeA.z = 2; //  Valid public is Accessable within Its Scope And in same Project and Anywhere


            #endregion

            #region Enum

            #region Example 01
            //Person person = new Person();
            //person.Id = 1;
            //person.Name = "Ahmed";

            ////person.Gender = "Male";
            //person.Gender = Gender.Male;

            //Console.WriteLine(person.Gender); // Male
            //Console.WriteLine(Gender.Male); // Male 
            #endregion

            #region Example 02
            ////Grades Grd01;
            ////Console.WriteLine(Grd01); // You Need To Assign

            //Grades Grd01 = new Grades();
            //// Don't Forget Enum IS Struct Data Type (Value Type)
            //// new => Will Put Only The Default Value
            //// Default Value For int = 0
            //Console.WriteLine(Grd01); // 0 => A

            //// If You Made A = 1 In Enum 
            ////Console.WriteLine(Grd01); // 0 => 0


            //Grd01 = Grades.A;

            //if(Grd01 == Grades.A || Grd01 == Grades.B )
            //{
            //    Console.WriteLine("Brave!");
            //}else
            //    Console.WriteLine("(:");

            ////Grd01 = 4; // Error Cannot Conver int To Grades

            //Grd01 = (Grades)4;
            //Console.WriteLine(Grd01); // E

            //Grd01 = (Grades)9;
            //Console.WriteLine(Grd01); // 9
            //// There Is No In Grades Value = 9 





            #endregion

            #region Example 03

            //Student student01 = new Student()
            //{
            //    Id = 1, // 1 In DB  => 4 Bytes
            //    Name = "Ahmed", // Ahmed  => 8 Bytes
            //    Gender = Gender.Male, // 1 => 4 Bytes
            //    Branch = Branches.Dokki, // 10 // => 1 Byte (: Byte )
            //    Grade = Grades.B // 1  => 4 Bytes
            //};




            #endregion

            #region Example 04

            //Student stud02 = new Student();
            //Console.WriteLine("Please Enter Data Of Student");

            //int stdId;
            //bool flag;
            //do
            //{

            //    Console.Write("Id: ");
            //   flag =  int.TryParse(Console.ReadLine(), out  stdId);

            //} while (!flag);

            //stud02.Id = stdId;

            //Console.Write("Name: ");
            //stud02.Name = Console.ReadLine()?? "none" ;

            //// Non Generic Enum.TryParse(Enum Type , string To Convert , object var To Hold The Vale)
            //Console.Write("Gender: ");
            ////stud02.Gender = Console.ReadLine(); // InValid
            //object stdGender;
            //do
            //{
            //    flag = Enum.TryParse(typeof(Gender),Console.ReadLine(), out stdGender);

            //} while (!flag || stdGender is null);

            //stud02.Gender = (Gender)stdGender;

            //// Generic Enum.TryParse<T>
            //Console.Write("Branch: ");

            //Branches stdBranch;
            //do
            //{
            //    flag = Enum.TryParse<Branches>(Console.ReadLine(), out stdBranch);
            //} while (!flag);

            //// No Need To Explicit
            //stud02.Branch = stdBranch;
            //// 10 => Dokki Also Dokki => Dokki

            //// Also Generic Without Generic type
            //// Enum.TryParse<T>(Value To Convert ,out (Generic type) var)
            //Console.Write("Grade: ");
            //Grades stdGrade;
            //do
            //{
            //    flag = Enum.TryParse(Console.ReadLine(), out stdGrade);
            //} while (!flag);

            //// No Need To Explicit
            //stud02.Grade = stdGrade;

            //// 1 => A , A => A

            //Console.Clear();

            //Console.WriteLine($"Welcome {stud02.Name}, \n Welcome To Route \n Your Branch Is {stud02.Branch}\n Your Grade = {stud02.Grade}");

            #endregion

            #region Example 05

            #region Permossions Without Enum => 8 Bytes For Each
            //User user = new User();
            //user.ID = 10;
            //user.Permissions[0] = true; // Write
            //user.Permissions[1] = false; // Read
            //user.Permissions[2] = true; // Execute
            //user.Permissions[3] = false; // Delete

            //// Data For Each User 8 Bytes [4 => ID , 4 For Permissions ]

            //User user02 = new User();
            //user.Permissions[0] = true; // Write
            //user.Permissions[1] = false; // Read
            //user.Permissions[2] = true; // Execute
            //user.Permissions[3] = false; // Delete
            //// Data For Each User 8 Bytes [4 => ID , 4 For Permissions ]

            #endregion

            #region Permisssions [Flags]
            //User user01 = new User();
            //user01.ID = 10; // 4 Bytes
            //user01.Permission = Permissions.Write; // 1 Byte    

            //user01.Permission = (Permissions)4; // Read
            //Console.WriteLine(user01.Permission); // Read

            //User user02 = new User();
            //user02.ID = 20;
            //user02.Permission = (Permissions) 10;

            //// Decimal To Binary
            //// 10 => 0000 0010

            //// permission + permission = 10 ?
            //// (Write)8 +(Execute) 2
            //Console.WriteLine(user02.Permission); // Execute, Write

            //user02.Permission = (Permissions)11;

            //// permission + permission = 11 ?
            //// (Write)8 +(Execute) 2  + (Delete) 1
            //Console.WriteLine(user02.Permission); // Execute, Write , Delete


            //user02.Permission = (Permissions)50;

            //// permission + permission = 50 ?
            //// There Is No Compination = 50
            //Console.WriteLine(user02.Permission); // 50



            //User user03 = new User();
            //user03.ID = 30;
            //user03.Permission = (Permissions)3;

            //Console.WriteLine(user03.Permission); // Delete ,  Execute

            ////Bitwise Operators [& -> And , ^ -> XOR , | -> OR]

            //// [1] To Add Any Flag [Permission] => [XOR]
            //// To Deny | Remove Flag [Permission] => [XOR]
            //// [XOR] =>  ^
            //// If Exists It Will Be Removed
            //// If Not Exists It Will Be Added 

            //// Add Permission Read To user
            //user03.Permission = user03.Permission ^ Permissions.Read;
            //Console.WriteLine(user03.Permission); // Delete, Execute, Read 

            //// 3 ^ 4
            //// 0011 ^ 0100 = 0111 [7]

            //// Deny | Remove Permission Read From User

            //user03.Permission ^= Permissions.Read;
            //Console.WriteLine(user03.Permission); // Delete, Execute
            //// 7 ^ 4 
            //// 0111 ^ 0100 = 0011 [3]

            //// =========================================== //

            //// [2] And [&] => Check If The Flag Exists
            //// If Exists Put This Flag in It

            //// Check If User Has [Execute] Or Not 

            //if ((user03.Permission & Permissions.Execute) == Permissions.Execute)
            //    Console.WriteLine("User Has Execute Expression"); /// <<<<
            //else
            //    Console.WriteLine("User Doesn't Have Execute Expression");

            //// 3 & 1
            //// 0000 0011 & 0000 0001 = 0000 0010 [Execute]

            //if ((user03.Permission & Permissions.Execute) == Permissions.Write)
            //    Console.WriteLine("User Has Write Expression");
            //else
            //    Console.WriteLine("User Doesn't Have Write Expression"); /// <<<<

            //// Check If User Has [Execute] Or Not 
            //// If Not Add It

            //if ((user03.Permission & Permissions.Execute) == Permissions.Execute)
            //    Console.WriteLine("User Has Execute Expression");
            //else
            //    user03.Permission ^= Permissions.Execute;


            //// Another Way To Check

            //bool HasExecute = user03.Permission.HasFlag(Permissions.Execute);
            //if(HasExecute)
            //    Console.WriteLine("User Has Execute Expression");
            //else
            //    user03.Permission ^= Permissions.Execute;

            //// [3] OR [ | ] 
            //// If You Want To Add Permission 
            //// IF Permission Existed => Do Nothin
            //// IF Permission not Existed => Will Be Added

            //Console.WriteLine(user03.Permission); // Delete, Execute

            //// Check If User Has Delete
            //// If Existed Do Nothing
            //// If Not Existed => Add it
            //// Do | Or 

            //user03.Permission |= Permissions.Delete;

            //// 3 | 1 
            //// 0011 | 0001 = 0011 [3]

            //Console.WriteLine(user03.Permission); // Delete, Execute


            //// Check If User Has Write
            //// If Existed Do Nothing
            //// If Not Existed => Add it
            //// Do | Or 

            //user03.Permission |= Permissions.Write;

            //// 3 | 8
            //// 0011 | 1000 = 1011 [11]


            //Console.WriteLine(user03.Permission); // Delete, Execute , Write 
            #endregion


            #endregion


            #endregion


        }
    }
}
