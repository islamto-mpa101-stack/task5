
//1
/*int[] arr = { 4, -2, 7, 0, -7, -2 };

int max = arr.Max();
int min = arr.Min();

Console.WriteLine($"Max: {max}, Min: {min}");*/

//2
/*int[] arr = { 1, 2, 3, 4, 5 };
for (int i = 0; i < arr.Length / 2; i++)
{
    int temp = arr[i];
    arr[i] = arr[arr.Length - 1 - i];
    arr[arr.Length - 1 - i] = temp;
}
Console.WriteLine(string.Join(", ", arr));*/


//3
/*List<int> nums = new List<int> { 1, 2, 3, 4, 5, 6 };
List<int> evens = nums.Where(x => x % 2 == 0).ToList();
Console.WriteLine(string.Join(", ", evens));*/

//4
/*using System;

enum Weekday { Monday, Tuesday, Wednesday, Thursday, Friday, Saturday, Sunday }

public class Program
{
    public static void Main(string[] args)   
    {
        Weekday today = Weekday.Saturday;

        bool isWorkday;
        switch (today)
        {
            case Weekday.Saturday:
            case Weekday.Sunday:
                isWorkday = false;
                break;
            default:
                isWorkday = true;
                break;
        }

        Console.WriteLine($"Today {today}, work day: {isWorkday}");
    }
}
*/

//5

/*using System;

struct Point
{
    public int X, Y;

    public double Length() => Math.Sqrt(X * X + Y * Y);
}

class Program
{
    static void Main()
    {
        var p = new Point { X = 3, Y = 4 };
        Console.WriteLine(p.Length());
    }
}
*/
//6
/*using System;

interface IGreeter
{
    string Greet(string name);
}

class ConsoleGreeter : IGreeter
{
    public string Greet(string name) => $"Hello, {name}!";
}

class Program
{
    static void Main()
    {
        IGreeter greeter = new ConsoleGreeter();
        Console.WriteLine(greeter.Greet("Ramin"));
    }
}
*/

//7
/*string[] arr = { "salam", "hi", "world" };
bool exists = Array.Exists(arr, s => s == "hi");
Console.WriteLine(exists);*/

//8
/*List<int> nums = new List<int> { 1, 2, 2, 3, 3, 4 };
List<int> distinct = new List<int>();

foreach (int n in nums)
{
    if (!distinct.Contains(n))
        distinct.Add(n);
}

Console.WriteLine(string.Join(", ", distinct));*/

//9
/*List<int> nums = new List<int> { 1, 5, 3, 5, 2, 5 };
int value = 5;

List<int> indexes = new List<int>();
for (int i = 0; i < nums.Count; i++)
{
    if (nums[i] == value)
        indexes.Add(i);
}

Console.WriteLine(string.Join(", ", indexes));*/

//10

/*string text = "sALAM dUnYA";
string result = string.Join(" ",
    text.Split(' ')
        .Select(word => char.ToUpper(word[0]) + word.Substring(1).ToLower())
);

Console.WriteLine(result); */
//11
/*using System;

enum OrderStatus { Created, Paid, Shipped, Delivered, Cancelled }
enum OrderAction { Pay, Ship, Deliver, Cancel }

class Program
{
    static void Main()
    {
        var current = OrderStatus.Created;

        Console.WriteLine(Advance(current, OrderAction.Pay));      
        Console.WriteLine(Advance(current, OrderAction.Ship));     
        Console.WriteLine(Advance(OrderStatus.Paid, OrderAction.Ship));  
    }

    static object Advance(OrderStatus current, OrderAction action)
    {
        return (current, action) switch
        {
            (OrderStatus.Created, OrderAction.Pay) => OrderStatus.Paid,
            (OrderStatus.Paid, OrderAction.Ship) => OrderStatus.Shipped,
            (OrderStatus.Shipped, OrderAction.Deliver) => OrderStatus.Delivered,
            (_, OrderAction.Cancel) => OrderStatus.Cancelled,
            _ => false
        };
    }
}
*/

//12
/*using System;

readonly struct Point2D
{
    public int X { get; }
    public int Y { get; }

    public Point2D(int x, int y)
    {
        X = x;
        Y = y;
    }

    public Point2D Move(int dx, int dy)
        => new Point2D(X + dx, Y + dy);

    public override string ToString() => $"({X}, {Y})";
}

class Program
{
    static void Main()
    {
        var p1 = new Point2D(1, 1);
        var p2 = p1.Move(2, 3);

        Console.WriteLine($"Original: {p1}");
        Console.WriteLine($"Moved:    {p2}");
    }
}
*/

//13
/* using System;
using System.Collections.Generic;
using System.Linq;

interface IShape
{
   double Area();
   double Perimeter();
}

class Circle : IShape
{
   public double Radius { get; }

   public Circle(double radius)
   {
       Radius = radius;
   }

   public double Area() => Math.PI * Radius * Radius;

   public double Perimeter() => 2 * Math.PI * Radius;
}

class Rectangle : IShape
{
   public double Width { get; }
   public double Height { get; }

   public Rectangle(double width, double height)
   {
       Width = width;
       Height = height;
   }

   public double Area() => Width * Height;

   public double Perimeter() => 2 * (Width + Height);
}

class Program
{
   static void Main()
   {

       List<IShape> shapes = new List<IShape>
       {
           new Circle(3),
           new Circle(5),
           new Rectangle(4, 6)
       };


       double totalArea = shapes.Sum(s => s.Area());
       double totalPerimeter = shapes.Sum(s => s.Perimeter());

       Console.WriteLine($"Total Area: {totalArea:F2}");
       Console.WriteLine($"Total Perimeter: {totalPerimeter:F2}");
   }
}
*/



//14
/*using System;

enum OrderStatus { Created, Paid, Shipped, Delivered, Cancelled }

class Program
{
    static void Main()
    {
        Console.WriteLine(ParseStatus("paid")); 
        Console.WriteLine(ParseStatus("shipped"));  
        Console.WriteLine(ParseStatus("DeLiVeReD")); 
    }

    static OrderStatus? ParseStatus(string input)
    {
        if (Enum.TryParse<OrderStatus>(input, ignoreCase: true, out var status))
            return status;
        return null;
    }
}*/
//15
/*using System;
using System.Collections.Generic;
using System.Linq;

enum OrderStatus
{
    Pending,
    Paid,
    Shipped
}

class Order
{
    public int Id { get; set; }
    public string ProductName { get; set; }
    public OrderStatus Status { get; set; }
}

class Program
{
    static void Main()
    {
       
        List<Order> orders = new List<Order>
        {
            new Order { Id = 1, ProductName = "Phone", Status = OrderStatus.Paid },
            new Order { Id = 2, ProductName = "Laptop", Status = OrderStatus.Pending },
            new Order { Id = 3, ProductName = "Tablet", Status = OrderStatus.Paid },
            new Order { Id = 4, ProductName = "Headphones", Status = OrderStatus.Shipped }
        };

      
        var grouped = orders
            .GroupBy(o => o.Status)
            .ToDictionary(g => g.Key, g => g.ToList());

        Console.WriteLine("Əvvəl:");
        PrintCounts(grouped);

     
        if (grouped.ContainsKey(OrderStatus.Paid))
        {
     
            var paidOrders = grouped[OrderStatus.Paid];

     
            if (!grouped.ContainsKey(OrderStatus.Shipped))
                grouped[OrderStatus.Shipped] = new List<Order>();

    
            foreach (var order in paidOrders)
            {
                order.Status = OrderStatus.Shipped;
                grouped[OrderStatus.Shipped].Add(order);
            }

    
            grouped[OrderStatus.Paid].Clear();
        }

        Console.WriteLine("\nSonra:");
        PrintCounts(grouped);
    }

    
    static void PrintCounts(Dictionary<OrderStatus, List<Order>> grouped)
    {
        foreach (var kvp in grouped)
        {
            Console.WriteLine($"{kvp.Key}: {kvp.Value.Count} sifariş");
        }
    }
}
*/
//16
/*using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        List<string> items = new List<string>
        {
            "apple", "Apricot", "Avocado", "Adam", "Banana", "app", "Apricot", "alpha", "Aardvark"
        };

        var result = items
            .Distinct(StringComparer.OrdinalIgnoreCase) 
            .Where(s => s.Length >= 4)                  
            .Where(s => s.StartsWith("A", StringComparison.OrdinalIgnoreCase)) 
            .OrderBy(s => s)                             
            .Select(s => s.ToUpper())                    
            .ToList();

        
        result.ForEach(Console.WriteLine);
    }
}
*/

//17
/*using System;
using System.Collections.Generic;
using System.Linq;

class Product
{
    public string Name { get; set; }
    public double Price { get; set; }
}

class Program
{
    static void Main()
    {
        List<Product> products = new List<Product>
        {
            new Product { Name = "Phone", Price = 900 },
            new Product { Name = "Laptop", Price = 1500 },
            
        };

        var mostExpensive = products
            .OrderByDescending(p => p.Price)
            .FirstOrDefault();

        Console.WriteLine($"En bahalı mehsul: {mostExpensive?.Name}");
    }
}*/

// 18

/*using System;
using System.Collections.Generic;
using System.Linq;

class Student
{
    public string Name { get; set; }
    public List<int> Grades { get; set; }

 
    public double GetAverage()
    {
        return Grades.Average();
    }
}

class Program
{
    static void Main()
    {
 
        List<Student> students = new List<Student>
        {
            new Student { Name = "Aysel", Grades = new List<int> { 70, 80, 65 } },
            new Student { Name = "Murad", Grades = new List<int> { 55, 60, 50 } },
            new Student { Name = "Nigar", Grades = new List<int> { 90, 85, 95 } },
            new Student { Name = "Emin",  Grades = new List<int> { 40, 45, 50 } }
        };

 
        var passedStudents = students
            .Where(s => s.GetAverage() > 60)
            .ToList();

 
        Console.WriteLine("Ortalaması 60-dan yuxarı olan tələbələr:");
        foreach (var student in passedStudents)
        {
            Console.WriteLine($"{student.Name} → Orta: {student.GetAverage():F2}");
        }
    }
}

*/

//19
/*using System;
using System.Collections.Generic;
using System.Linq;

class Product
{
    public string Name { get; set; }
    public double Price { get; set; }
}

class Program
{
    static void Main()
    {
       
        List<Product> products = new List<Product>
        {
            new Product { Name = "Phone", Price = 1200 },
            new Product { Name = "Laptop", Price = 2500 },
            new Product { Name = "Tablet", Price = 900 },
            new Product { Name = "Headphones", Price = 300 }
        };

        Console.Write("Məhsul adını daxil edin: ");
        string input = Console.ReadLine();

          var foundProduct = products
            .FirstOrDefault(p => p.Name.Equals(input, StringComparison.OrdinalIgnoreCase));

        if (foundProduct != null)
        {
            Console.WriteLine($"\"{foundProduct.Name}\" məhsulunun qiyməti: {foundProduct.Price} AZN");
        }
        else
        {
            Console.WriteLine(" Məhsul tapılmadı.");
        }
    }
} */

//20
/*
using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        
        string[] days = { "Bazar ertəsi", "Çərşənbə axşamı", "Çərşənbə", "Cümə axşamı", "Cümə", "Şənbə", "Bazar" };

        
        List<double> temperatures = new List<double>();

        
        for (int i = 0; i < days.Length; i++)
        {
            Console.Write($"{days[i]} üçün temperaturu daxil edin (°C): ");
            double temp = Convert.ToDouble(Console.ReadLine());
            temperatures.Add(temp);
        }

        Console.WriteLine("\n------ Nəticələr ------");

        
        double average = temperatures.Average();

        
        double maxTemp = temperatures.Max();
        double minTemp = temperatures.Min();

        string hottestDay = days[temperatures.IndexOf(maxTemp)];
        string coldestDay = days[temperatures.IndexOf(minTemp)];

        
        Console.WriteLine($"Orta temperatur: {average:F1}°C");
        Console.WriteLine($"Ən isti gün: {hottestDay}, {maxTemp}°C");
        Console.WriteLine($"Ən soyuq gün: {coldestDay}, {minTemp}°C");
    }
}

*/

