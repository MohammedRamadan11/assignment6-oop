using assingnment6_oop.firstProject;
using assingnment6_oop.secondproject;
using assingnment6_oop.thirdProject;

namespace assingnment6_oop
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region one

            Point3D P = new Point3D(10, 10, 10);
            Console.WriteLine(P.ToString());

            // Read two points from user
            Console.Write("Enter coordinates for P1 (x y z): ");
            string[] input1 = Console.ReadLine().Split();
            int.TryParse(input1[0], out int x1);
            int.TryParse(input1[1], out int y1);
            int.TryParse(input1[2], out int z1);

            Console.Write("Enter coordinates for P2 (x y z): ");
            string[] input2 = Console.ReadLine().Split();
            int.TryParse(input2[0], out int x2);
            int.TryParse(input2[1], out int y2);
            int.TryParse(input2[2], out int z2);

            Point3D P1 = new Point3D(x1, y1, z1);
            Point3D P2 = new Point3D(x2, y2, z2);

            Console.WriteLine(P1 == P2 ? "Points are equal" : "Points are different");

            // Array of points + sorting
            Point3D[] points = {
            new Point3D(3,2,1),
            new Point3D(1,5,2),
            new Point3D(2,2,2)
        };
            Array.Sort(points);
            Console.WriteLine("Sorted Points:");
            foreach (var point in points)
                Console.WriteLine(point);

            // Cloning
            Point3D clone = (Point3D)P1.Clone();
            Console.WriteLine("Cloned: " + clone);

            #endregion

            #region two
            Console.WriteLine("Add: " + Maths.Add(10, 5));
            Console.WriteLine("Subtract: " + Maths.Subtract(10, 5));
            Console.WriteLine("Multiply: " + Maths.Multiply(10, 5));
            Console.WriteLine("Divide: " + Maths.Divide(10, 5));
            #endregion

            #region three 
            Console.Write("Enter user type (Regular, Premium, Guest): ");
            string userType = Console.ReadLine();

            User user = userType.ToLower() switch
            {
                "regular" => new RegularUser { Name = "Regular User" },
                "premium" => new PremiumUser { Name = "Premium User" },
                _ => new GuestUser { Name = "Guest User" }
            };
            #endregion





        }
    }
}
