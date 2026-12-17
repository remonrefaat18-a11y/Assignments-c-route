namespace Assignment_11
{
    internal class Program
    {
       
        static void Main(string[] args)
        {
            List<Product> catalog = new()
            {
                new Product { Id=1, Name="Laptop", Category="Electronics", Price=1200, Stock=10 },
                new Product { Id=2, Name="Phone", Category="Electronics", Price=800, Stock=25 },
                new Product { Id=3, Name="T-Shirt", Category="Clothing", Price=30, Stock=100 },
                new Product { Id=4, Name="Jeans", Category="Clothing", Price=60, Stock=50 },
                new Product { Id=5, Name="Chocolate", Category="Food", Price=5, Stock=200 },
                new Product { Id=6, Name="Coffee Beans", Category="Food", Price=15, Stock=80 },
                new Product { Id=7, Name="C# Book", Category="Books", Price=45, Stock=30 },
                new Product { Id=8, Name="Novel", Category="Books", Price=20, Stock=60 },
                new Product { Id=9, Name="Headphones", Category="Electronics", Price=150, Stock=40 },
                new Product { Id=10, Name="Jacket", Category="Clothing", Price=120, Stock=15 }
            };

            List<Product> electronicsCategory= SearchProducts(catalog,
                (product) =>
                {
                    if (product.Category == "Electronics") return true;
                    else return false;
                }
                );

            List<Product> productsCheaperThan50 = SearchProducts(catalog,
               (product) =>
               {
                   if (product.Price < 50) return true;
                   else return false;
               }
               );

            List<Product> productsInStock = SearchProducts(catalog,
               (product) =>
               {
                   if (product.Stock > 0) return true;
                   else return false;
               }
               );

            List<Product> clothingUnder100 = SearchProducts(catalog,
                (product) =>
                {
                    if (product.Category == "Clothing" && product.Price < 100) return true;
                    else return false;
                }
                );

            Console.WriteLine("---------Electronics---------\n");


            foreach(Product product in electronicsCategory)
            {
                Console.WriteLine($"{product.Name} - ${product.Price} (stock:{product.Stock})");
            }

            Console.WriteLine("\n");
            Console.WriteLine("---------under 50---------\n");

            foreach (Product product in productsCheaperThan50)
            {
                Console.WriteLine($"{product.Name} - ${product.Price} (stock:{product.Stock})");
            }

            Console.WriteLine("\n");
            Console.WriteLine("-------in stock---------\n");

            foreach (Product product in productsInStock)
            {
                Console.WriteLine($"{product.Name} - ${product.Price} (stock:{product.Stock})");
            }

            Console.WriteLine("\n");
            Console.WriteLine("---------clothing Under $100---------\n");

            foreach (Product product in clothingUnder100)
            {
                Console.WriteLine($"{product.Name} - ${product.Price} (stock:{product.Stock})");
            }

            Console.WriteLine("\n");
            Console.WriteLine("--------short report-----------\n");


            PrintReport(catalog,
                (product) =>
                {
                    Console.WriteLine($"{product.Name} - ${product.Price}");
                }
                );

            Console.WriteLine("\n");
            Console.WriteLine("--------Detailed report-----------\n");

            PrintReport(catalog,
                (product) =>
                {
                    Console.WriteLine($"[{product.Category}] {product.Name} | Price: ${product.Price} | Stock : {product.Stock}");
                }
                );

            Console.WriteLine("\n");
            Console.WriteLine("---------summary list-----------\n");

            List<string> summaryList= TransformProducts(catalog,
                 (product) =>
                 {
                     return $"{product.Name} (${product.Price}) ";
                 }
               );

            foreach(string summary in summaryList)
            {
                Console.WriteLine(summary);
            }


            Console.WriteLine("\n");
            Console.WriteLine("---------price labels-----------\n");

            List<string> priceLabels = TransformProducts(catalog,
                 (product) =>
                 {
                     if (product.Price > 100) return $"{product.Name} : Expensive!";
                     else return $"{product.Name} : Affordable";
                 }
               );

            foreach (string label in priceLabels)
            {
                Console.WriteLine(label);
            }

            Console.WriteLine("\n");
            Console.WriteLine("---------Low-stock alert-----------\n");

            List<Product> lowStock = FilterProducts(catalog,
                (product) =>
                {
                    if (product.Stock < 20) return true;
                    else return false;
                }
                );

            foreach(Product lowStockProduct in lowStock)
            {
                Console.WriteLine($"[LOW STOCK] {lowStockProduct.Name} : only {lowStockProduct.Stock} left");
            }

        }
       
        public static List<Product> SearchProducts(List<Product> products, Func<Product, bool> Search)
        {
            List<Product> SearchedProducts = new List<Product>();
            foreach(Product product in products)
            {
               bool isTrue= Search(product);
               if (isTrue == true) SearchedProducts.Add(product);
            }
            return SearchedProducts;

        }

        public static void PrintReport(List<Product> products, Action<Product> action)
        {
            foreach (Product product in products)
            {
                action(product);
            }
        }

        public static List<string> TransformProducts(List<Product> products,Func<Product,string> Transform )
        {
            List<string> tranformedProducts = new List<string>();
            foreach (Product product in products)
            {
                string tranformedProduct=Transform(product);
                tranformedProducts.Add(tranformedProduct);
            }
            return tranformedProducts;
        }

        public static List<Product> FilterProducts(List<Product> products, Predicate<Product> Filter)
        {
            List<Product> filterdProducts = new List<Product>();
            foreach (Product product in products)
            {
                bool isTrue = Filter(product);
                if (isTrue == true) filterdProducts.Add(product);
            }
            return filterdProducts;

        }




    }
}
