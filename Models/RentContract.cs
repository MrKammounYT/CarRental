using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projet2.Models
{
    public class RentContract
    {
        public string ContractId { get; set; }
        public Car RentedCar { get; set; }
        public User Client { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal TotalPrice { get; private set; }

        public RentContract()
        {
            ContractId = Guid.NewGuid().ToString();
        }

        public RentContract(Car car, User client, DateTime start, DateTime end)
        {
            ContractId = Guid.NewGuid().ToString();
            RentedCar = car;
            Client = client;
            StartDate = start;
            EndDate = end;
            CalculateTotalPrice();
        }

        public void CalculateTotalPrice()
        {
            if (RentedCar != null)
            {
                int days = (EndDate - StartDate).Days;
                if (days < 1) days = 1;
                TotalPrice = days * RentedCar.DailyRate;
            }
        }
    }
}