using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projet2.Models
{
    public class Car
    {
        public string LicensePlate { get; set; } // acts as a unique ID often
        public string Name { get; set; }
        public string Model { get; set; }
        public int Year { get; set; }
        public int Seats { get; set; }
        public int Horsepower { get; set; }
        public decimal DailyRate { get; set; }
        public bool IsAvailable { get; set; } = true;

        public Car() { }

        public Car(string name, string model, int year, string licensePlate, int seats, int power, decimal dailyRate)
        {
            Name = name;
            Model = model;
            Year = year;
            LicensePlate = licensePlate;
            Seats = seats;
            Horsepower = power;
            DailyRate = dailyRate;
            IsAvailable = true;
        }

        public override string ToString()
        {
            return $"{Name} {Model} ({Year}) - {LicensePlate}";
        }
    }
}