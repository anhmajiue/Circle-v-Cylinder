namespace Circle_Cylinder
{
    internal class Program
    {
        static void Main()
        {
            do {
                Console.WriteLine("Choose an option:");
                Console.WriteLine("1. Test Circle");
                Console.WriteLine("2. Test Cylinder");
                Console.WriteLine("3. Exit");
                string choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        CircleTest.Runtest();
                        break;
                    case "2":
                        CylinderTest.Runtest();
                        break;
                    case "3":
                        return;
                    default:
                        Console.WriteLine("Invalid choice. Please try again.");
                        break;
                }
                Console.WriteLine();
            } while (true);
        }
    }
    public class Circle
    {
        public double radius = 1.0;
        public const double Pi = Math.PI;
        public string Color = "red";
        public Circle()
        {
        }

        public Circle(double radius, string color)
        {
            this.radius = radius;
            this.Color = color;
        }
        public double GetArea()
        {
            return Pi * radius * radius;
        }
        public double GetPerimeter()
        {
            return 2 * Pi * radius;
        }
        public override string ToString()
        {
            return "A Circle with radius=" + radius + " and color=" + Color;
        }

    }
    public class CircleTest
            {
        public static void Runtest()
        {
            Circle circle = new ();
            Console.WriteLine(circle.ToString());
            Console.WriteLine("Area is: " + circle.GetArea());
            Console.WriteLine("Circumference is: " + circle.GetPerimeter());
            Circle circle1 = new (2.0, "blue");
            Console.WriteLine(circle1.ToString());
            Console.WriteLine("Area is: " + circle1.GetArea());
            Console.WriteLine("Circumference is: " + circle1.GetPerimeter());
        }
    }
    public class Cylinder : Circle
    {
        public double height = 1.0;
        public Cylinder()
        {
        }
        public Cylinder(double radius, string color, double height) : base(radius, color)
        {
            this.height = height;
        }
        public double GetVolume()
        {
            return GetArea() * height;
        }
        public override string ToString()
        {
            return "A Cylinder with radius=" + radius + ", height=" + height + " and color=" + Color;
        }
    }
    public class CylinderTest
    {
        public static void Runtest()
        {
            Cylinder cylinder = new ();
            Console.WriteLine(cylinder.ToString());
            Console.WriteLine("Volume is: " + cylinder.GetVolume());
            Cylinder cylinder1 = new (2.0, "blue", 5.0);
            Console.WriteLine(cylinder1.ToString());
            Console.WriteLine("Volume is: " + cylinder1.GetVolume());
        }
    }
}
