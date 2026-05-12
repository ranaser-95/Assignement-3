//write OOP code to simulate delivery service 
//this code simulates a simple delivery service using OOP principles.
//the code should be let the user enter two inputs (delivery type ( 1- Drone, 2- Car, 3- Bike)) and (Distance in Km)
// the user enter the inputs,
//the code should calculate the delivery cost based on the delivery type and distance, and display a message indicating the total cost of delivery.
//Each delivery type should have it's own class that implements a common interface for calulating delivery costs.

using OOP_ex2;

Console.WriteLine("Enter delivery type (1- Drone, 2- Car, 3- Bike): ");
int deliveryType = Convert.ToInt32(Console.ReadLine());

Console.WriteLine("Enter distance in Km: ");
decimal distance = Convert.ToDecimal(Console.ReadLine());

DeliveryService deliveryService;
switch (deliveryType)
{
    case 1:
        deliveryService = new Drone(distance);
        break;
    case 2:
        deliveryService = new Car(distance);
        break;
    case 3:
        deliveryService = new Bike(distance);
        break;
    default:
       throw new Exception("Invalid delivery type.");
}
deliveryService.CalculateCost();
