/*using System;
using System.Collections.Generic;

public interface IPayment
{
    void Pay(decimal amount);
    string GetPaymentInfo();
}
public class CardPayment : IPayment
{ public void Pay(decimal amount)
    {
        Console.WriteLine($" Payment accepted. Price: {amount} AZN");
    }
    public string GetPaymentInfo()
    {
        return "Payment method: Card";
    }
}
public class CashPayment : IPayment
{    public void Pay(decimal amount)
    {
        Console.WriteLine($"Cash accepted. Amount: {amount} AZN");
    }

    public string GetPaymentInfo()
    {
        return "Payment method: Cash";
    }
}

class Program
{
    static void Main(string[] args)
    {
        List<IPayment> payments = new List<IPayment>
        {
            new CardPayment(),
            new CashPayment()
        };

        foreach (var payment in payments)
        {
            Console.WriteLine(payment.GetPaymentInfo());
            payment.Pay(50);
            Console.WriteLine();
        }

        Console.ReadLine();
    }
}
*/

/*
using System;
using System.Collections.Generic;

public interface IRepository<T>
{
    void Add(T item);
    void Remove(T item);
    List<T> GetAll();
}

public class InMemoryRepository<T> : IRepository<T>
{
    private List<T> _items = new List<T>();

    public void Add(T item)
    {
        _items.Add(item);
    }

    public void Remove(T item)
    {
        _items.Remove(item);
    }

    public List<T> GetAll()
    {
        return new List<T>(_items); 
    }
}


public class Student
{
    public int Id { get; set; }
    public string Name { get; set; }

    public override string ToString()
    {
        return $"Id: {Id}, Name: {Name}";
    }
}


class Program
{
    static void Main(string[] args)
    {
        IRepository<Student> repo = new InMemoryRepository<Student>();

        repo.Add(new Student { Id = 1, Name = "Ali" });
        repo.Add(new Student { Id = 2, Name = "Aysel" });
        repo.Add(new Student { Id = 3, Name = "Murad" });


        var murad = new Student { Id = 3, Name = "Murad" };



        var allStudents = repo.GetAll();

        Console.WriteLine("Students in repository:");
        foreach (var s in allStudents)
        {
            Console.WriteLine(s);
        }

        Console.ReadLine();
    }
}
*/

using System;
using System.Collections.Generic;


public class Product
{
    public string Name { get; set; }
    public decimal Price { get; set; }

    public override string ToString()
    {
        return $"{Name} - {Price} AZN";
    }
}


public delegate bool ProductFilter(Product product);


public class ProductService
{
    public static List<Product> FilterProducts(List<Product> products, ProductFilter filter)
    {
        var result = new List<Product>();

        foreach (var p in products)
        {
            if (filter(p))        
                result.Add(p);
        }

        return result;
    }
}


class Program
{
    static void Main(string[] args)
    {
       
        List<Product> products = new List<Product>
        {
            new Product { Name = "Apple", Price = 15 },
            new Product { Name = "Banana", Price = 8 },
            new Product { Name = "TV", Price = 700 },
            new Product { Name = "Laptop", Price = 1500 },
            new Product { Name = "Avocado", Price = 20 }
        };

             
        ProductFilter expensive = p => p.Price > 50;

        
        ProductFilter startsWithA = p => p.Name.StartsWith("A");

        
        ProductFilter cheap = p => p.Price < 20;

       

        var expensiveProducts = ProductService.FilterProducts(products, expensive);
        var aProducts = ProductService.FilterProducts(products, startsWithA);
        var cheapProducts = ProductService.FilterProducts(products, cheap);

         Console.WriteLine("Products with price > 50:");
        expensiveProducts.ForEach(p => Console.WriteLine(p));
        Console.WriteLine();

        Console.WriteLine("Products starting with 'A':");
        aProducts.ForEach(p => Console.WriteLine(p));
        Console.WriteLine();

        Console.WriteLine("Cheap products (< 20):");
        cheapProducts.ForEach(p => Console.WriteLine(p));
        Console.WriteLine();

        Console.ReadLine();
    }
}
