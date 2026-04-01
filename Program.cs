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
            List<Product> SearchProducts(List<Product> products , Func<Product, bool> Filter)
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
        }

       
    }
}
