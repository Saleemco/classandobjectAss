namespace ProductApp;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== Product Inventory System ===");
        
        Product product = new Product { Name = "Laptop", Quantity = 50, Price = 999.99 };
        
        Console.WriteLine($"Product: {product.Name} | Initial Stock: {product.Quantity} | Price: \n");
        
        product.UpdateStock(20);
        product.UpdateStock(10);
        product.UpdateStock(-15);
        product.UpdateStock(-5);
        
        Console.WriteLine($"\nFinal Stock: {product.Quantity}");
    }
}
