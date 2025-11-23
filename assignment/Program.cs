namespace assignment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q01

            //WeekDays[] arr = (WeekDays[])Enum.GetValues(typeof(WeekDays));

            //foreach (var item in arr)
            //{
            //    Console.WriteLine(item);
            //}

            #endregion

            #region Q02 

            //Season season;
            //bool flag;

            //do
            //{
            //    Console.WriteLine("Enter A Season (Winter - Spring - Summer - Autumn)");
            //     flag = Enum.TryParse(Console.ReadLine(), out season) && Enum.IsDefined(typeof(Season), season); ;
            //} while (!flag);

            //string TheRane = season switch
            //{
            //    Season.Spring => "Spring Rang: March to May",
            //    Season.Summer => "Summer Range: June to August",
            //    Season.Autumn => "Autumn Range: September to November ",
            //    Season.Winter => "Winter Range: December to February",
            //};

            //Console.WriteLine(TheRane);


            #endregion

            #region Q03

            //Permissions permission = new Permissions();

            //// Add Permissions
            //permission |= Permissions.Read;
            //permission |= Permissions.Write;

            //// Remove Permission
            //permission ^= Permissions.Read;

            //// Check And Do operation

            //if ((permission & Permissions.Read) == Permissions.Read)
            //    Console.WriteLine("User Has Read Permission");
            //else
            //    permission |= Permissions.Read;

            //Console.WriteLine(permission); // Read , Write

            #endregion

            #region Q04

            //Console.Write("Enter a color name: ");
            //string input = Console.ReadLine() ?? "None";

            //Colors color;
            //bool isValid = Enum.TryParse(input, true, out color) && Enum.IsDefined(typeof(Colors), color);

            //if (isValid)
            //{
            //    Console.WriteLine($"{color} is a primary color.");
            //}
            //else
            //{
            //    Console.WriteLine($"{input} is not a primary color.");
            //}

            #endregion
        }
    }
}
