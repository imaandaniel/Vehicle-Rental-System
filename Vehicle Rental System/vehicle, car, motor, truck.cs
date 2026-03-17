using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vehicle_Rental_System
{
    internal class vehicle__car__motor__truck
    {
        public abstract class Vehicle
        {
            private string make;
            private string model;
            private int year;
            private double dailyRate;

            public string Make { get => make; set => make = value; }
            public string Model { get => model; set => model = value; }
            public int Year { get => year; set => year = value; }
            public double DailyRate
            {
                get => dailyRate;
                set
                {
                    if (value <= 0)
                        throw new ArgumentException("Daily rate must be greater than 0.");
                    dailyRate = value;
                }
            }

            public Vehicle(string make, string model, int year, double dailyRate)
            {
                Make = make;
                Model = model;
                Year = year;
                DailyRate = dailyRate;
            }

            public abstract double CalculateRentalCost(int days);

            public virtual string GetDescription()
            {
                return $"{Year} {Make} {Model} - RM {DailyRate:F2}/day";
            }
        }

        // --- Part 2: Derived Classes ---
        public class Car : Vehicle
        {
            private int numPassengers;
            public Car(string make, string model, int year, double dailyRate, int numPassengers)
                : base(make, model, year, dailyRate)
            {
                this.numPassengers = numPassengers;
            }

            public override double CalculateRentalCost(int days) => DailyRate * days;

            public override string GetDescription()
            {
                return $"{Year} {Make} {Model} ({numPassengers} passengers) - RM {DailyRate:F2}/day";
            }
        }

        public class Motorcycle : Vehicle
        {
            private bool hasSidecar;
            public Motorcycle(string make, string model, int year, double dailyRate, bool hasSidecar)
                : base(make, model, year, dailyRate)
            {
                this.hasSidecar = hasSidecar;
            }

            public override double CalculateRentalCost(int days)
            {
                double cost = DailyRate * days;
                return hasSidecar ? cost : cost * 0.9;
            }

            public override string GetDescription()
            {
                string sidecarInfo = hasSidecar ? "with sidecar" : "no sidecar";
                return $"{Year} {Make} {Model} ({sidecarInfo}) - RM {DailyRate:F2}/day";
            }
        }

        public class Truck : Vehicle
        {
            private double payloadTons;
            public Truck(string make, string model, int year, double dailyRate, double payloadTons)
                : base(make, model, year, dailyRate)
            {
                this.payloadTons = payloadTons;
            }

            public override double CalculateRentalCost(int days)
            {
                return (DailyRate + (30 * payloadTons)) * days;
            }

            public override string GetDescription()
            {
                return $"{Year} {Make} {Model} ({payloadTons} tons) - RM {DailyRate:F2}/day";
            }
        }
    }
}
