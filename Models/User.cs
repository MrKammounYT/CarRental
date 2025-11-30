using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projet2.Models
{
    public class User
    {
        public string Id { get; set; } 
        public string FullName { get; set; }
        public string PhoneNumber { get; set; }
        public string DrivingLicenseNumber { get; set; }
        public string Email { get; set; }

        public User()
        {
            Id = Guid.NewGuid().ToString();
        }

        public User(string fullName, string phone, string licenseNumber, string email)
        {
            Id = Guid.NewGuid().ToString();
            FullName = fullName;
            PhoneNumber = phone;
            DrivingLicenseNumber = licenseNumber;
            Email = email;
        }

        public override string ToString()
        {
            return $"{FullName} ({DrivingLicenseNumber})";
        }
    }
}