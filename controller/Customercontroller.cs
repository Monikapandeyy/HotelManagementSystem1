using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using HotelManagement.Model;

namespace HotelManagement.controller
{
    internal class Customercontroller
    {
        private Dictionary<int, Customer> customers = new Dictionary<int, Customer>();

        //Add
        public void Addcustomer(Customer cust)
        {
            if (!customers.ContainsKey(cust.Id))
            {
                customers.Add(cust.Id, cust);
                Console.WriteLine($"Customer {cust.Name} added sucessfuly");
            }
        }

        //update
        public void Updatecustomer(int id, string name, int age, long phonenum, string roomtype)
        {
            if (customers.ContainsKey(id))
            {
                customers[id].Name = name;
                customers[id].Age = age;
                customers[id].PhoneNum = phonenum;
                customers[id].RoomType = roomtype;
                Console.WriteLine("customer updated successfully");


            }
            else
            {
                Console.WriteLine("customers not updated");
            }

        }

        //Remove
        public void Removecustomer(int id)
        {
            if (customers.Remove(id))
            {
                Console.WriteLine("it is removed successfully");
            }
            else
            {
                Console.WriteLine("it is not removed");
            }
        }

            //Display

            public void Displaycustomer() {
                Console.WriteLine("all customers");
            foreach (var cust in customers) {
                Console.WriteLine($"Id: {cust.Key}, Name: {cust.Value.Name}, Age: {cust.Value.Age}, Room: {cust.Value.RoomType}, phonenum: {cust.Value.PhoneNum}");

            }
        }
    }
}