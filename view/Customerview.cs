using HotelManagement.controller; 
using HotelManagement.Model;
using System;

namespace HotelManagement
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Create controller object
            Customercontroller controller = new Customercontroller();

            while (true) // Loop until user exits
            {
                // Display menu
                Console.WriteLine("\n--- HOTEL CUSTOMER MANAGEMENT ---");
                Console.WriteLine("1. Add Customer");
                Console.WriteLine("2. Update Customer");
                Console.WriteLine("3. Remove Customer");
                Console.WriteLine("4. Display All Customers");
                Console.WriteLine("5. Exit");
                Console.Write("Select an option: ");

                string choice = Console.ReadLine()!;


                switch (choice)
                {
                    case "1": // Add Customer
                        Console.Write("Enter Id: ");
                        int id = int.Parse(Console.ReadLine()!);

                        Console.Write("Enter Name: ");
                        string name = Console.ReadLine()!;

                        Console.Write("Enter Age: ");
                        int age = int.Parse(Console.ReadLine()!);

                        Console.Write("Enter Phone Number: ");
                        long phone = long.Parse(Console.ReadLine()!);


                        Console.Write("Enter Room Type: ");
                        string room = Console.ReadLine()!;

                        controller.Addcustomer(new Customer
                        {
                            Id = id,
                            Name = name,
                            Age = age,
                            PhoneNum = phone,
                            RoomType = room
                        });
                        break;

                    case "2": // Update Customer
                        Console.Write("Enter Id to update: ");
                        int updateId = int.Parse(Console.ReadLine()!);

                        Console.Write("Enter New Name: ");
                        string newName = Console.ReadLine()!;

                        Console.Write("Enter New Age: ");
                        int newAge = int.Parse(Console.ReadLine()!);

                        Console.Write("Enter New Phone Number: ");
                        int newPhone = int.Parse(Console.ReadLine()!);

                        Console.Write("Enter New Room Type: ");
                        string newRoom = Console.ReadLine()!;

                        controller.Updatecustomer(updateId, newName, newAge, newPhone, newRoom);
                        break;

                    case "3": // Remove Customer
                        Console.Write("Enter Id to remove: ");
                        int removeId = int.Parse(Console.ReadLine()!);
                        controller.Removecustomer(removeId);
                        break;

                    case "4": // Display Customers
                        controller.Displaycustomer();
                        break;

                    case "5": // Exit
                        Console.WriteLine("Exiting... Goodbye!");
                        return;

                    default:
                        Console.WriteLine("Invalid option! Try again.");
                        break;
                }
            }
        }
    }
}
