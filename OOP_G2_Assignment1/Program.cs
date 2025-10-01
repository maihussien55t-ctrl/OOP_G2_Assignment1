using OOP_G2_Assignment1.UserDefineDataType;

namespace OOP_G2_Assignment1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //1)
            Console.WriteLine("The Week days");
            foreach (WeekDays day in Enum.GetValues(typeof(WeekDays)))
            {
                Console.WriteLine(day);
            }
            
            Console.WriteLine("The week days");
            string[] days = Enum.GetNames(typeof(WeekDays));
            for (int i = 0; i < days.Length; i++)   
            {
                Console.WriteLine(days[i]);
               
            }
            /////////////////////////////////////////////////////////////////
            //2)
            Person[] people = new Person[3];

            Console.WriteLine("Enter details for 3 persons:");

            for (int i = 0; i < people.Length; i++)
            {
                Console.WriteLine($"\nPerson {i + 1}:");

                Console.Write("Enter name: ");
                string name = Console.ReadLine();

                int age;
                bool validInput;
                do
                {
                    Console.Write("Enter age: ");
                    validInput = int.TryParse(Console.ReadLine(), out age);

                    if (!validInput)
                    {
                        Console.WriteLine("Invalid input. Please enter a valid number.");
                    }

                } while (!validInput);

                people[i] = new Person(name, age);
            }

            Console.WriteLine("\nDetails of all persons:");
            for (int i = 0; i < people.Length; i++)
            {
                Console.WriteLine($"Person {i + 1}: Name = {people[i].Name}, Age = {people[i].Age}");
            }
            /////////////////////////////////////////////////////////////////
            //3)
            Console.Write("Enter a season name (Spring, Summer, Autumn, Winter): ");
            string input = Console.ReadLine();

            
            bool isValidSeason = Enum.TryParse(typeof(Season), input, true, out object result);

            if (isValidSeason)
            {
                Season season = (Season)result;

                switch (season)
                {
                    case Season.Spring:
                        Console.WriteLine("Spring: March to May");
                        break;

                    case Season.Summer:
                        Console.WriteLine("Summer: June to August");
                        break;

                    case Season.Autumn:
                        Console.WriteLine("Autumn: September to November");
                        break;

                    case Season.Winter:
                        Console.WriteLine("Winter: December to February");
                        break;
                }
            }
            else
            {
                Console.WriteLine("Invalid season name. Please enter one of the following: Spring, Summer, Autumn, Winter.");
            }
            /////////////////////////////////////////////////////////////////
            //4)
            Permissions userPermissions = Permissions.Read;
            Console.WriteLine("Current Permissions: " + userPermissions);

            // إضافة صلاحية الكتابة
            userPermissions = userPermissions | Permissions.Write;
            Console.WriteLine("After Adding Write: " + userPermissions);

            // إزالة صلاحية القراءة
            userPermissions = userPermissions & ~Permissions.Read;
            Console.WriteLine("After Removing Read: " + userPermissions);

            // التحقق هل Execute موجودة؟
            if ((userPermissions & Permissions.Execute) == Permissions.Execute)
            {
                Console.WriteLine("Execute is allowed");
            }
            else
            {
                Console.WriteLine("Execute is NOT allowed");
            }
            /////////////////////////////////////////////////////////////////
            //5)
            Console.Write("Enter a color name: ");
            string inputs = Console.ReadLine();

            // نحاول نحول النص إلى قيمة من enum Colors
            bool isPrimary = Enum.TryParse(inputs, true, out Colors color);

            if (isPrimary)
            {
                Console.WriteLine($"{color} is a primary color.");
            }
            else
            {
                Console.WriteLine($"{inputs} is NOT a primary color.");
            }
            /////////////////////////////////////////////////////////////////
            //6)
            Point p1, p2;

            Console.Write("Enter X1: ");
            p1.X = double.Parse(Console.ReadLine());

            Console.Write("Enter Y1: ");
            p1.Y = double.Parse(Console.ReadLine());

            Console.Write("Enter X2: ");
            p2.X = double.Parse(Console.ReadLine());

            Console.Write("Enter Y2: ");
            p2.Y = double.Parse(Console.ReadLine());

            double dx = p2.X - p1.X;
            double dy = p2.Y - p1.Y;
            double distance = Math.Sqrt(dx * dx + dy * dy);

            Console.WriteLine("Distance = " + distance);
            /////////////////////////////////////////////////////////////////
            //7)
            Persons oldest = new Persons();
            oldest.Age = -1; // نبدأ بقيمة صغيرة

            for (int i = 1; i <= 3; i++)
            {
                Persons p = new Persons();

                Console.Write("Enter name of person " + i + ": ");
                p.Name = Console.ReadLine();

                int age;
                bool valid;

                // استخدام do-while للتأكد من إدخال عمر صحيح وموجب
                do
                {
                    Console.Write("Enter age of person " + i + ": ");
                    valid = int.TryParse(Console.ReadLine(), out age) && age >= 0;

                    if (!valid)
                    {
                        Console.WriteLine("Invalid age. Please enter a valid positive number.");
                    }

                } while (!valid);

                p.Age = age;

                if (p.Age > oldest.Age)
                {
                    oldest = p;
                }
            }

            Console.WriteLine("The oldest person is: " + oldest.Name + " (" + oldest.Age + " years old)");

        }
    }
}
