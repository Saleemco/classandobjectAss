namespace CartApp;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== E-Commerce Cart System ===\n");
        
        Cart cart = new Cart();
        
        cart.AddProduct(new Product { Name = "Laptop", Price = 999.99 });
        cart.AddProduct(new Product { Name = "Mouse", Price = 29.99 });
        cart.AddProduct(new Product { Name = "Keyboard", Price = 79.99 });
        
        cart.DisplayCart();
        
        cart.RemoveProduct("Mouse");
        cart.DisplayCart();
        
        cart.RemoveProduct("Monitor");
        
        cart.AddProduct(new Product { Name = "Headphones", Price = 149.99 });
        cart.DisplayCart();
        
        // Test null
        cart.AddProduct(null);
    }
}
