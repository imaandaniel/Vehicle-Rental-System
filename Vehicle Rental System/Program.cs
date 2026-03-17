using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Vehicle_Rental_System.vehicle__car__motor__truck;

namespace Vehicle_Rental_System
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Vehicle> inventory = new List<Vehicle>
        {
            new Car("Toyota", "Camry", 2022, 150.00, 5),
            new Motorcycle("Honda", "CBR", 2021, 80.00, false),
            new Truck("Volvo", "FH", 2020, 200.00, 8.5)
        };

            foreach (var v in inventory)
            {
                Console.WriteLine(v.GetDescription());
                Console.WriteLine($"  5-day rental cost: RM {v.CalculateRentalCost(5):N2}\n");
            }

            var mostExpensive = inventory.OrderByDescending(v => v.CalculateRentalCost(5)).First();

            Console.WriteLine($"Most expensive: {mostExpensive.Year} {mostExpensive.Make} {mostExpensive.Model} - RM {mostExpensive.CalculateRentalCost(5):N2}");
        }
    }
}
