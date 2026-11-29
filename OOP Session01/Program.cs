#region Quistion 1
//Question 1 Consider the following code: 
//public struct DeliveryAddress
//{
//    public string City;
//    public string Street;
//}
//public class Customer
//{
//    public string Name;
//}
//a) What happens when a DeliveryAddress variable is copied into another variable and the copy is modified? 
//b) What happens when a Customer variable is copied into another variable and one variable modifies the object? in arabic

//a) لن تتاثر النسخه الاصليه لان struct value type
//b) لو عدلنا في متغير هيتعدل في المتغير الاخر class referenec type



#endregion

#region Quistion 2
//Consider the following class: 
//public class Shipment
//{
//    public string Description;
//    public double Weight;
//    public decimal DeliveryFee;
//}
//a) Identify at least three problems with this design from an encapsulation perspective. 
//b) How can private fields and public properties improve this design ?

//a_1 Public Fields
//2 No Data Validation
//3 No Control Over Data

//b) هنحولهم ل private ونستخدم public properties للوصل اليهم

#endregion

#region Quistion 3
//Smart Delivery Management System 
//User Story: You are building a simple Smart Delivery Management System for a delivery company. The system man
//ages shipment data, delivery addresses, prices, and shipment searching. Build it as a Console Application that reads data 
//from the user and prints shipment information.

public struct DeliveryAddress
{
    public string City;
    public string Street;
    public int BuildingNumber;

    public DeliveryAddress(string city, string street, int buildingNumber)
    {
        City = city;
        Street = street;
        BuildingNumber = buildingNumber;
    }

    public string GetFullAddress()
    {
        return $"{BuildingNumber} {Street}, {City}";
    }
}

public class Shipment
{
    private string trackingCode;
    private string description;
    private double weight;
    private decimal deliveryFee;
    private DeliveryAddress destination;

    public string TrackingCode
    {
        get { return trackingCode; }
        set
        {
            if (!string.IsNullOrWhiteSpace(value))
                trackingCode = value;
        }
    }

    public string Description
    {
        get { return description; }
        set
        {
            if (!string.IsNullOrWhiteSpace(value))
                description = value;
        }
    }

    public double Weight
    {
        get { return weight; }
        set
        {
            if (value > 0)
                weight = value;
        }
    }

    public decimal DeliveryFee
    {
        get { return deliveryFee; }
        set
        {
            if (value > 0)
                deliveryFee = value;
        }
    }

    public DeliveryAddress Destination
    {
        get { return destination; }
        set { destination = value; }
    }

    public decimal EstimatedCost
    {
        get { return DeliveryFee + ((decimal)Weight * 5); }
    }

    public Shipment(string trackingCode)
    {
        if (string.IsNullOrWhiteSpace(trackingCode))
            throw new ArgumentException("Invalid tracking code");

        TrackingCode = trackingCode;
        Description = "Unknown";
        Weight = 1;
        DeliveryFee = 50;
        Destination = new DeliveryAddress();
    }

    public Shipment(
        string trackingCode,
        string description,
        double weight,
        decimal deliveryFee,
        DeliveryAddress destination)
        : this(trackingCode)
    {
        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("Invalid description");

        if (weight <= 0)
            throw new ArgumentException("Weight must be greater than 0");

        if (deliveryFee <= 0)
            throw new ArgumentException("Delivery fee must be greater than 0");

        Description = description;
        Weight = weight;
        DeliveryFee = deliveryFee;
        Destination = destination;
    }

    public void UpdateDeliveryFee(decimal newFee)
    {
        if (newFee > 0)
            DeliveryFee = newFee;
    }

    public void PrintShipment()
    {
        Console.WriteLine($"Tracking Code: {TrackingCode}");
        Console.WriteLine($"Description: {Description}");
        Console.WriteLine($"Weight: {Weight}");
        Console.WriteLine($"Delivery Fee: {DeliveryFee}");
        Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
        Console.WriteLine($"Estimated Cost: {EstimatedCost}");
        Console.WriteLine("--------------------------------");
    }
}

public class DeliveryCenter
{
    private Shipment[] shipments = new Shipment[10];

    public Shipment this[int index]
    {
        get
        {
            if (index >= 0 && index < shipments.Length)
                return shipments[index];

            return null;
        }

        set
        {
            if (index >= 0 && index < shipments.Length)
                shipments[index] = value;
        }
    }

    public Shipment this[string trackingCode]
    {
        get
        {
            foreach (Shipment shipment in shipments)
            {
                if (shipment != null &&
                    shipment.TrackingCode == trackingCode)
                {
                    return shipment;
                }
            }

            return null;
        }
    }


    public bool AddShipment(Shipment shipment)
    {
        if (shipment == null)
            return false;

        for (int i = 0; i < shipments.Length; i++)
        {
            if (shipments[i] == null)
            {
                shipments[i] = shipment;
                return true;
            }
        }

        return false;
    }
}

class Program
{
    static void Main()
    {
        DeliveryCenter center = new DeliveryCenter();

        for (int i = 1; i <= 3; i++)
        {
            Console.WriteLine($"\nEnter Shipment {i} Data");

            Console.Write("Tracking Code: ");
            string code = Console.ReadLine();

            Console.Write("Description: ");
            string description = Console.ReadLine();

            double weight;
            Console.Write("Weight: ");
            while (!double.TryParse(Console.ReadLine(), out weight) || weight <= 0)
            {
                Console.Write("Enter a valid weight greater than 0: ");
            }

            decimal fee;
            Console.Write("Delivery Fee: ");
            while (!decimal.TryParse(Console.ReadLine(), out fee) || fee <= 0)
            {
                Console.Write("Enter a valid fee greater than 0: ");
            }

            Console.Write("City: ");
            string city = Console.ReadLine();

            Console.Write("Street: ");
            string street = Console.ReadLine();

            int buildingNumber;
            Console.Write("Building Number: ");
            while (!int.TryParse(Console.ReadLine(), out buildingNumber))
            {
                Console.Write("Enter a valid building number: ");
            }

            DeliveryAddress address =
                new DeliveryAddress(city,,treet, buildingNumber);

            Shipment shipment = new Shipment(
                code,
                description,
                weight,
                fee,
                address
            );

            if (center.AddShipment(shipment))
                Console.WriteLine("Shipment added successfully.");
            else
                Console.WriteLine("Delivery Center is full.");
        }

        Console.WriteLine("\n========== All Shipments ==========");

        for (int i = 0; i < 3; i++)
        {
            Shipment shipment = center[i];

            if (shipment != null)
                shipment.PrintShipment();
        }

        Console.Write("\nEnter a tracking code to search: ");
        string searchCode = Console.ReadLine();

        Shipment foundShipment = center[searchCode];

        if (foundShipment != null)
        {
            Console.WriteLine("\nShipment found:");
            foundShipment.PrintShipment();
        }
        else
        {
            Console.WriteLine("Shipment not found.");
        }

        Console.WriteLine("\n========== Struct Copy Test ==========");

        DeliveryAddress originalAddress =
            new DeliveryAddress("Cairo", "Tahrir Street", 15);

        DeliveryAddress copiedAddress = originalAddress;

        copiedAddress.City = "Cairo";
        copiedAddress.Street = "Makram Ebeid Street";
        copiedAddress.BuildingNumber = 20;

        Console.WriteLine(
            "Original Address: " +
            originalAddress.GetFullAddress()
        );

        Console.WriteLine("Copied Address: " + copiedAddress.GetFullAddress());
    }
}


#endregion


