using System;


namespace FirstC_Page
{

    
    internal class Program
    {

        //struct Person
        //{
        //    public int Id;
        //    public string Name;
        //    public string Title;
        //}

        //enum WeekDays
        //{
        //    Monday,
        //    Tuesday,
        //    Wednesday,
        //    Thursday,
        //    Friday,
        //    Saturday,
        //    Sunday
        //}

        //enum UserRole
        //{
        //    User,
        //    Admin,
        //    Manager
        //}

        enum Permessions
        {
            read=1,
            write=2,
            edit=3,
            overview=4,
            publish=5
        }

        static void fun(string Name1 , string Name2 ,string Name3)
        {
            Console.WriteLine($"{Name1}, is Name1");
            Console.WriteLine($"{Name2}, is Name2");
            Console.WriteLine($"{Name3}, is Name3");

        }


        static void Main(string[] args)
        {
            //DateTime dateTime = DateTime.Now;

            ////assigns default value 01/01/0001 00:00:00
            //DateTime dt1 = new DateTime();

            ////assigns year, month, day
            //DateTime dt2 = new DateTime(2023, 12, 31);

            ////assigns year, month, day, hour, min, seconds
            //DateTime dt3 = new DateTime(2023, 12, 31, 5, 10, 20);

            ////assigns year, month, day, hour, min, seconds, UTC timezone
            //DateTime dt4 = new DateTime(2023, 12, 31, 5, 10, 20, DateTimeKind.Utc);

            //Console.WriteLine(dt1);
            //Console.WriteLine(dt2);
            //Console.WriteLine(dt3);
            //Console.WriteLine(dt4);
            //Console.WriteLine(dateTime);

            //long ticks = 639949314937880933;

            //DateTime date = new DateTime(ticks);

            //Console.WriteLine(date);

            //DateTime dt = new DateTime(2023, 2, 21);

            //// Hours, Minutes, Seconds
            //TimeSpan ts = new TimeSpan(49, 25, 34);
            //Console.WriteLine(ts);
            //Console.WriteLine(ts.Days);
            //Console.WriteLine(ts.Hours);
            //Console.WriteLine(ts.Minutes);
            //Console.WriteLine(ts.Seconds);

            ////this will add time span to the date.
            //DateTime newDate = dt.Add(ts);

            //Console.WriteLine(newDate);


            //var str = "6/12/2023";
            //DateTime dt;

            //var isValidDate = DateTime.TryParse(str, out dt);

            //if (isValidDate)
            //    Console.WriteLine(dt);
            //else
            //    Console.WriteLine($"{str} is not a valid date string");

            ////invalid string date
            //var str2 = "6/65/2023";
            //DateTime dt2;

            //var isValidDate2 = DateTime.TryParse(str2, out dt2);

            //if (isValidDate2)
            //    Console.WriteLine(dt2);
            //else
            //    Console.WriteLine($"{str2} is not a valid date string");

            //string s1 = "Mohamed,19,zagazig,cs,Egypt";

            //string username = "Mohammed";

            //string[] splitArr = s1.Split(',');

            //for (int i = 0; i < splitArr.Length; i++)
            //{
            //    Console.WriteLine(splitArr[i]);
            //}

            //Console.WriteLine($"Welcome, {username}");

            //Console.WriteLine(WeekDays.Friday);

            //var day = (WeekDays)6;

            //Console.WriteLine(day);

            //var userAge = Console.ReadLine();

            //int Age;

            //bool isInt= int.TryParse(userAge, out Age);

            //Console.WriteLine(isInt);
            //Console.WriteLine(Age);


            //int Day = (int) WeekDays.Monday;

            //WeekDays DayName = (WeekDays)3;

            //WeekDays DayNam =WeekDays.Sunday ;

            //Console.WriteLine(Day);
            //Console.WriteLine(DayName);
            //Console.WriteLine(DayNam);

            //Console.Write("Enter Age: ");

            //string input = Console.ReadLine();

            //int age;

            //if (int.TryParse(input, out age))
            //{
            //    double salary = age;

            //    int roundedSalary = (int)salary;

            //    UserRole role = (UserRole)1;

            //    Console.WriteLine($"Age = {age}");
            //    Console.WriteLine($"Salary = {salary}");
            //    Console.WriteLine($"Role = {role}");
            //}
            //else
            //{
            //    Console.WriteLine("Invalid Number");
            //}


            /* read=1,
            write=2,
            edit=3,
            overview=4,
            publish=5*/

            //initializing 2D array
            //int[,] numbers = { { 12, 13 }, { 55, 77 } };

            //// access first element from the first row
            //Console.WriteLine("Element at index [0, 0] : " + numbers[0, 0]);

            //// access first element from second row
            //Console.WriteLine("Element at index [1, 0] : " + numbers[1, 0]);

            //fun(Name3:"Mo", Name2:"Zo",Name1:"Yo");

            //int[] myNumbers = { 1, 2, 3 };

            //try
            //{
            //    Console.WriteLine(myNumbers[10]);
            //}
            //catch (Exception e)
            //{
            //    Console.WriteLine(e.Message);
            //}

            //try
            //{
            //    Console.Write("Enter Age: ");

            //    int age =
            //        Convert.ToInt32(Console.ReadLine());

            //    Console.WriteLine(age);
            //}
            //catch (Exception e)
            //{
            //    Console.WriteLine(e.Message);
            //}


            //try
            //{
            //    Console.Write("Enter Number 1: ");
            //    int num1 = Convert.ToInt32(Console.ReadLine());

            //    Console.Write("Enter Number 2: ");
            //    int num2 = Convert.ToInt32(Console.ReadLine());

            //    Console.WriteLine(num1 / num2);
            //}
            //catch (Exception e)
            //{
            //    Console.WriteLine("Error: " + e.Message);
            //}

            Random ran = new Random();

            Console.Write(ran.Next(10,100));

            //Console.ReadKey();

        }
    }


}
