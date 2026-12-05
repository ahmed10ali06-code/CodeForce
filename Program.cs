namespace CodeForce
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DeliveryAddress deliveryAddress = new DeliveryAddress() 
            {
                BuildingNumber = 1,
                Street = "ElTnani",
                City = "Imbaba"
            };
            DeliveryAddress address1 = deliveryAddress;
            Console.WriteLine(deliveryAddress.GetFullAddress());
            Console.WriteLine(address1.GetFullAddress());
            Console.WriteLine("------------");
            address1.BuildingNumber = 2;
            address1.City = "Eldoki";
            address1.Street = "Al-Tahrir";
            Console.WriteLine(deliveryAddress.GetFullAddress());
            Console.WriteLine(address1.GetFullAddress());
        
        }
    }
}
