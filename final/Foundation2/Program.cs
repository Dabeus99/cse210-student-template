namespace Sandbox.Encapsulation;

class Program
{
    static void Main(string[] args)
    {
        // Order 1: USA customer
        Address address1 = new Address("123 Main St", "Rexburg", "ID", "USA");
        Customer customer1 = new Customer("Alex Smith", address1);

        Order order1 = new Order(customer1);
        order1.AddProduct(new Product("Notebook", "N100", 3.50, 4));
        order1.AddProduct(new Product("Pen Pack", "P200", 6.25, 2));

        // Order 2: international customer
        Address address2 = new Address("45 Maple Ave", "Toronto", "ON", "Canada");
        Customer customer2 = new Customer("Jordan Lee", address2);

        Order order2 = new Order(customer2);
        order2.AddProduct(new Product("Backpack", "B300", 42.00, 1));
        order2.AddProduct(new Product("Water Bottle", "W400", 12.50, 3));

        DisplayOrder(order1);
        Console.WriteLine();
        DisplayOrder(order2);
    }

    static void DisplayOrder(Order order)
    {
        Console.WriteLine(order.GetPackingLabel());
        Console.WriteLine(order.GetShippingLabel());
        Console.WriteLine($"Total Cost: ${order.GetTotalCost():F2}");
    }
}