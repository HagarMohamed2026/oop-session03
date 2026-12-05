//Q1:

//a) Method Overloading means multiple methods with the same name but different parameter lists,it is resolved at compile time.
//b) Method Overriding allows a derived class to provide a specfic implementation of a method that is already defined in its base class using override and virtua,it is resolved at runtime.


//Q2:

//a) a sealed class cannot be inherited(no more inheritance).
//b) sealed class prevents inheritance of the whole class,but sealed method prevents further overriding in derived classes.
//c) no,sealed ends the override chain,so trying to override it in a derived class causes a compile time error.


//part2:
using Ass7;

internal class Program
{
    static void Main(string[] args)
    {
        Driver driver = new Driver(1, "Ahmed Mohamed", "012355666666");

        DeliveryCenter center = new DeliveryCenter("Cairo Center");

      center.driver = driver;

        DeliveryAddress address = new DeliveryAddress("cairo","Tahreer street",15);

        StandardShipment standard = new StandardShipment( "SH001","Laptop",3,80,address);

        ExpressShipment express = new ExpressShipment("SH002","Mobile Phone",2,60,address,30);

        InternationalShipment international = new InternationalShipment("SH003","Television",8,120,address,"Germany",100);

        center.AddShipment(standard);
        center.AddShipment(express);
        center.AddShipment(international);

        Console.WriteLine("========================================");
        Console.WriteLine("Delivery Center");
        Console.WriteLine("========================================");
        Console.WriteLine();
        Console.WriteLine("Driver : " + center.driver.FullName);
        Console.WriteLine();
        Console.WriteLine("----------------------------------------");
        Console.WriteLine();
        center.PrintAllShipments();
        Console.WriteLine("========================================");

        Console.WriteLine();
        Console.WriteLine("Printing Using DeliveryHelper...");

        DeliveryHelper.PrintShipmentDetails(standard);
        Console.WriteLine(standard.ShipmentType + " Printed Successfully.");
        Console.WriteLine();

        DeliveryHelper.PrintShipmentDetails(express);
        Console.WriteLine(express.ShipmentType + " Printed Successfully.");
        Console.WriteLine();

        DeliveryHelper.PrintShipmentDetails(international);
        Console.WriteLine(international.ShipmentType + " Printed Successfully.");
        Console.WriteLine();
        Console.WriteLine("========================================");

        Console.WriteLine();
        Console.WriteLine("Updating Weight...");
        Console.WriteLine();
        Console.WriteLine("Original Weight : " + standard.Weight + " KG");

        standard.UpdateWeight(5);
        Console.WriteLine("Updated Weight : " + standard.Weight + " KG");

        standard.UpdateWeight(5, 0.5m);
        Console.WriteLine("Updated Weight After Packing : " + standard.Weight + " KG");
        Console.WriteLine();
        Console.WriteLine("========================================");

        Console.WriteLine();
        Console.WriteLine("Printing Using Shipment[]...");

        Shipment[] shipments = { standard, express, international };

        foreach (Shipment s in shipments)
        {
            Console.WriteLine();
            Console.WriteLine(s.ShipmentType + "...");
        }

        Console.WriteLine();
        Console.WriteLine("========================================");

    }
}
//Sealed class:no other class can inhirt from it,Ex:CompletedShipment.
//Sealed Method:cannot be overriden again in derived class,Ex:GenerateCustomsReport().

