using System.Collections;
using System.Reflection.Emit;
using System.Runtime.InteropServices.JavaScript;
using System.Text;
using System.Xml.Linq;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Advanced2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Task 1 
            List<Product> catalog = new List<Product>
            {
                       new Product{Id=1,Name="Laptop",Category="Electronics",Price=1200,Stock=10},
                       new Product{Id=2,Name="Phone",Category="Electronics",Price=800,Stock=25},
                       new Product{Id=3,Name="T-shirt",Category="Clothing",Price=30,Stock=100},
                       new Product{Id=4,Name="jeans",Category="Clothing",Price=60,Stock=50},
                       new Product{Id=5,Name="Chocolate",Category="Food",Price=5,Stock=200},
                       new Product{Id=6,Name="CoffeeBeans",Category="Food",Price=15,Stock=80},
                       new Product{Id=7,Name="C#Book",Category="Books",Price=45,Stock=30},
                       new Product{Id=8,Name="Novel",Category="Electronics",Price=20,Stock=60},
                       new Product{Id=9,Name="HeadPhones",Category="Electronics",Price=150,Stock=40},
                       new Product{Id=10,Name="Jacket",Category="Clothing",Price=120,Stock=15}
            };
            List<Product> SearchProducts(List<Product> products, Func<Product, bool> Filter)
            {
                List<Product> result = new List<Product>();

                foreach (var product in products)
                {
                    if (Filter(product))
                    {
                        result.Add(product);
                    }
                }

                return result;
            }
            var electronics = SearchProducts(catalog, p => p.Category == "Electronics");

            var cheapProducts = SearchProducts(catalog, p => p.Price < 50);

            var inStock = SearchProducts(catalog, p => p.Stock > 0);

            var clothingUnder100 = SearchProducts(catalog, p => p.Category == "Clothing" && p.Price < 100);

            Console.WriteLine("--- Electronics ---");
            electronics.ForEach(p => Console.WriteLine(p.Name));

            Console.WriteLine("--- Under $50 ---");
            cheapProducts.ForEach(p => Console.WriteLine(p.Name));

            Console.WriteLine("--- In Stock ---");
            inStock.ForEach(p => Console.WriteLine(p.Name));

            Console.WriteLine("--- Clothing Under $100 ---");
            clothingUnder100.ForEach(p => Console.WriteLine(p.Name));
            #endregion

            #region Task 3 
            //            Task 03 : Custom Report Generator

            //Manager: "We need different reports from the same data - a quick summary, a detailed breakdown, a low-stock alert. Build one reporting engine where the caller controls the format. Use the built-in delegates this time."


            //3.1  Print Reports
            //Write a method called PrintReport that accepts the product list and an Action.The method loops through all products and calls the action on each one. The caller decides what to print by passing a lambda. 
            //Scenario 1  Short Report: Print each product as Name - $Price
            //Scenario 2  Detailed Report: Print each product as [Category] Name | Price: $X | Stock: Y

            //Expected Output:

            //            3.2.Transform Products
            //            Write a method called TransformProducts that accepts the product list and a Func. 
            //The method returns a List by applying the function to each product. 
            //Scenario 3 Summary List: Transform each product into a string like "Laptop ($1200)".Print all results. 
            //Scenario 4 Price Label: Transform each product into "Expensive!" if Price > $100, or "Affordable" otherwise.Print each as Name: Label.

            //Expected Output: 

            // Uses Action<Product> to allow caller-defined printing logic
            void PrintReport(List<Product> products, Action<Product> formatter)
            {
                foreach (var product in products)
                    formatter(product);
            }

            Console.WriteLine("--- Short Report ---");
            PrintReport(catalog, p => Console.WriteLine($"{p.Name} - ${p.Price}"));

            Console.WriteLine("--- Detailed Report ---");
            PrintReport(catalog, p => Console.WriteLine($"[{p.Category}] {p.Name} | Price: ${p.Price} | Stock: {p.Stock}"));

            List<T> TransformProducts<T>(List<Product> products, Func<Product, T> transformer)
            {
                return products.Select(transformer).ToList();
            }

            Console.WriteLine("--- Summary List ---");
            var summaries = TransformProducts(catalog, p => $"{p.Name} (${p.Price})");
            summaries.ForEach(s => Console.WriteLine(s));

            Console.WriteLine("--- Price Labels ---");
            var labels = TransformProducts(catalog, p => $"{p.Name}: {(p.Price > 100 ? "Expensive!" : "Affordable")}");
            labels.ForEach(label => Console.WriteLine(label));


            List<Product> FilterProducts(List<Product> products, Predicate<Product> condition)
            {
                return products.FindAll(condition);
            }

            Console.WriteLine("--- Low-Stock Alert ---");
            var lowStock = FilterProducts(catalog, p => p.Stock < 20);
            lowStock.ForEach(p => Console.WriteLine($"[LOW STOCK] {p.Name}: only {p.Stock} left!"));


            #endregion
        }


    }
}
