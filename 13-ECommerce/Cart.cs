namespace CartApp;

public class Cart
{
    private List<Product> products = new List<Product>();

    public void AddProduct(Product product)
    {
        if (product == null)
        {
            Console.WriteLine("[ERROR] Cannot add null product");
            return;
        }
        products.Add(product);
        Console.WriteLine($"[ADDED] {product.Name}");
    }

    public void RemoveProduct(string productName)
    {
        if (string.IsNullOrEmpty(productName))
        {
            Console.WriteLine("[ERROR] Product name cannot be empty");
            return;
        }
        
        var product = products.FirstOrDefault(p => p.Name == productName);
        if (product != null)
        {
            products.Remove(product);
            Console.WriteLine($"[REMOVED] {productName}");
        }
        else
        {
            Console.WriteLine($"[NOT FOUND] {productName}");
        }
    }

    public double GetTotalPrice()
    {
        return products.Sum(p => p.Price);
    }

    public void DisplayCart()
    {
        Console.WriteLine("\n========== CART CONTENTS ==========");
        if (products.Count == 0)
        {
            Console.WriteLine("Cart is empty");
        }
        else
        {
            foreach (var p in products)
            {
                p.DisplayInfo();
            }
            Console.WriteLine("----------------------------------");
            Console.WriteLine($"TOTAL: ");
        }
        Console.WriteLine("==================================\n");
    }
}
