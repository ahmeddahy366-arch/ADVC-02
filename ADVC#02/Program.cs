namespace ADVC_02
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
            #region Question1


            //  List<Product> product1 = ProductSearch.SearchProducts(catalog, p=>p.Category== "Electronics");
            //  Console.WriteLine("........Electronics---");
            //foreach(var product in product1)
            //  {
            //    Console.WriteLine($" {product.Name}-${product.Price} -$( stock:{product.Stock})");
            //  }
            //  Console.WriteLine("........Under $50---");

            //  List<Product> product2 = ProductSearch.SearchProducts(catalog, p => p.Price<50);
            //  foreach (var product in product2)
            //  {
            //      Console.WriteLine($" {product.Name}-${product.Price} -$( stock:{product.Stock})");
            //  }
            //  Console.WriteLine("........in stock---");

            //  List<Product> product3 = ProductSearch.SearchProducts(catalog, p => p.Stock > 0 && p.Id <= 4);
            //  foreach (var product in product3)
            //  {
            //      Console.WriteLine($" {product.Name}-${product.Price} -$( stock:{product.Stock})");
            //  }
            //  Console.WriteLine("........Clothing--");
            //  List<Product> product4 = ProductSearch.SearchProducts(catalog, p => p.Price <100&&p.Category== "Clothing");
            //  foreach (var product in product4)
            //  {
            //      Console.WriteLine($" {product.Name}-${product.Price} -$( stock:{product.Stock})");
            //  }


            #endregion
            #region Question2 
        //    Console.WriteLine("....Short Report--");
        //    Print_Reports.PrintReport(catalog,
        //  p =>
        //  {
        //      if (p.Id <= 6)
        //          Console.WriteLine($"{p.Name}-${p.Price} ");

        //  });
        //    Console.WriteLine("....Detailed Reportt--");
        //    Print_Reports.PrintReport(catalog, p =>
        //    {
        //        if (p.Id <= 7)
        //            Console.WriteLine($"[{p.Category}]{p.Name} | Price:${p.Price}| Stock:${p.Stock}");

        //});




                
            
            #endregion


        }
    }
}
