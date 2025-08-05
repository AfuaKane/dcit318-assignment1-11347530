using System;

class TriangleIdentifier
{
    static void Main()
    {
        Console.Write("Enter side 1: ");
        int side1 = Convert.ToInt32(Console.ReadLine());

        Console.Write("Enter side 2: ");
        int side2 = Convert.ToInt32(Console.ReadLine());

        Console.Write("Enter side 3: ");
        int side3 = Convert.ToInt32(Console.ReadLine());

        // Optional: Check if it can form a triangle
        if (side1 + side2 > side3 && side1 + side3 > side2 && side2 + side3 > side1)
        {
            if (side1 == side2 && side2 == side3)
            {
                Console.WriteLine("This is an Equilateral triangle.");
            }
            else if (side1 == side2 || side1 == side3 || side2 == side3)
            {
                Console.WriteLine("This is an Isosceles triangle.");
            }
            else
            {
                Console.WriteLine("This is a Scalene triangle.");
            }
        }
        else
        {
            Console.WriteLine("The sides entered cannot form a valid triangle.");
        }
    }
}
