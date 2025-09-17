//Variables
using System.Security.Principal;

int length;
int width;
double resultArea;
double resultPerimeter;
int figur;
// Apparantly when using classes you dont need to declare variables at the start of the program, but i will do it anyway for clarity
Console.WriteLine("Välkommen till Area och Omkrets räknare!");
Console.WriteLine("Välj figur: 1. Rektangel 2. Triangel 3. Cirkel 4. Square");
while (!int.TryParse(Console.ReadLine(), out figur) || figur < 1 || figur > 4)
{
    Console.WriteLine("Ogiltig inmatning. Vänligen ange ett tal mellan 1 och 4: ");
}
Console.Clear();
if (figur == 1)
{
    Myclass.GetRectangleDimensions(out length, out width);
    Console.Clear();
    resultArea = Myclass.Area(length, width);
    resultPerimeter = Myclass.Perimeter(length, width);
    Console.WriteLine($"Area: {resultArea}");
    Console.WriteLine($"Omkrets: {resultPerimeter}");
}
else if (figur == 2)
{
    Myclass.GetTriangleDimensions(out double baseLength, out double height, out double side1, out double side2);
    Console.Clear();
    resultArea = 0.5 * baseLength * height;
    Console.WriteLine($"Area: {resultArea}");
    resultPerimeter = baseLength + side1 + side2;
    Console.WriteLine($"Omkrets: {resultPerimeter}");
}
else if (figur == 3)
{
    Myclass.GetCircleDimensions(out double radius);
    Console.Clear();
    resultArea = Math.PI * Math.Pow(radius, 2); // Area = πr²
    Console.WriteLine($"Area: {resultArea}");
    resultPerimeter = 2 * Math.PI * radius; // Omkrets = 2πr
    Console.WriteLine($"Omkrets: {resultPerimeter}");
}
else if (figur == 4)
{
    Myclass.GetSquareDimensions(out int side);
    Console.Clear();
    resultArea = Myclass.Area(side, side);
    resultPerimeter = Myclass.Perimeter(side, side);
    Console.WriteLine($"Area: {resultArea}");
    Console.WriteLine($"Omkrets: {resultPerimeter}");
}
Console.ReadLine(); // So the console doesnt close immediately
/*
Console.WriteLine("Ange längd: ");
while (!int.TryParse(Console.ReadLine(), out length) || length <= 0) // Input validation for length
{
    Console.WriteLine("Ogiltig inmatning. Vänligen ange ett positivt heltal för längd: ");
}
Console.WriteLine("Ange bredd: ");
while (!int.TryParse(Console.ReadLine(), out width) || width <= 0) // Input validation for width
{
    Console.WriteLine("Ogiltig inmatning. Vänligen ange ett positivt heltal för bredd: ");
}
*/

public class Myclass
{
    public static int Area(int length, int width)// Area
    {
        return length * width;
    }

    public static int Perimeter(int length, int width)// Omkrets
    {
        return 2 * (length + width);
    }
    public static void GetRectangleDimensions(out int length, out int width) // Metod för att hämta rektangelns dimensioner. Reccomendation by copilot(i was trying to do it anyways so why not)
    {
        Console.Write("Ange längd: ");
        while (!int.TryParse(Console.ReadLine(), out length) || length <= 0)
        {
            Console.WriteLine("Ogiltig inmatning. Vänligen ange ett positivt heltal för längd: ");
        }
        Console.Write("Ange bredd: ");
        while (!int.TryParse(Console.ReadLine(), out width) || width <= 0)
        {
            Console.WriteLine("Ogiltig inmatning. Vänligen ange ett positivt heltal för bredd: ");
        }
    }
    public static void GetSquareDimensions(out int side) // Metod för att hämta kvadratens dimensioner.
    {
        Console.Write("Ange sida: ");
        while (!int.TryParse(Console.ReadLine(), out side) || side <= 0)
        {
            Console.WriteLine("Ogiltig inmatning. Vänligen ange ett positivt heltal för sida: ");
        }
    }
    public static void GetCircleDimensions(out double radius) // Metod för att hämta cirkelns dimensioner.
    {
        Console.Write("Ange radie: ");
        while (!double.TryParse(Console.ReadLine(), out radius) || radius <= 0)
        {
            Console.WriteLine("Ogiltig inmatning. Vänligen ange ett positivt tal för radie: ");
        }
    }
    public static void GetTriangleDimensions(out double baseLength, out double height, out double side1, out double side2) // Metod för att hämta triangelns dimensioner.
    {
        Console.Write("Ange baslängd/sida 3: ");
        while (!double.TryParse(Console.ReadLine(), out baseLength) || baseLength <= 0)
        {
            Console.WriteLine("Ogiltig inmatning. Vänligen ange ett positivt tal för baslängd: ");
        }
        Console.Write("Ange höjd: ");
        while (!double.TryParse(Console.ReadLine(), out height) || height <= 0)
        {
            Console.WriteLine("Ogiltig inmatning. Vänligen ange ett positivt tal för höjd: ");
        }
        Console.WriteLine("Ange sida 1");
        while (!double.TryParse(Console.ReadLine(), out side1) || side1 <= 0)
        {
            Console.WriteLine("Ogiltig inmatning. Vänligen ange ett positivt tal för sida 1: ");
        }
        Console.WriteLine("Ange sida 2");
        while (!double.TryParse(Console.ReadLine(), out side2) || side2 <= 0)
        {
            Console.WriteLine("Ogiltig inmatning. Vänligen ange ett positivt tal för sida 2: ");
        }
    }
}


