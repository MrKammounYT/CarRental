using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using Projet2.Models;

namespace Projet2.ADO
{
    public static class RentContractADO
    {
        public static void Add(RentContract contract)
        {
            using (SqlConnection connection = new SqlConnection(Database.ConnectionString))
            {
                string query = "INSERT INTO RentContracts (ContractId, CarLicensePlate, UserId, StartDate, EndDate, TotalPrice) " +
                               "VALUES (@ContractId, @CarLicensePlate, @UserId, @StartDate, @EndDate, @TotalPrice)";

                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@ContractId", contract.ContractId);
                // We save the Foreign Keys (LicensePlate and User ID)
                command.Parameters.AddWithValue("@CarLicensePlate", contract.RentedCar.LicensePlate);
                command.Parameters.AddWithValue("@UserId", contract.Client.Id);
                command.Parameters.AddWithValue("@StartDate", contract.StartDate);
                command.Parameters.AddWithValue("@EndDate", contract.EndDate);
                command.Parameters.AddWithValue("@TotalPrice", contract.TotalPrice);

                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        public static List<RentContract> GetAll()
        {
            List<RentContract> contracts = new List<RentContract>();

            using (SqlConnection connection = new SqlConnection(Database.ConnectionString))
            {
                string query = @"
                    SELECT 
                        rc.ContractId, rc.StartDate, rc.EndDate, rc.TotalPrice,
                        c.LicensePlate, c.Name AS CarName, c.Model, c.Year, c.Seats, c.Horsepower, c.DailyRate, c.IsAvailable,
                        u.Id AS UserId, u.FullName, u.PhoneNumber, u.DrivingLicenseNumber, u.Email
                    FROM RentContracts rc
                    INNER JOIN Cars c ON rc.CarLicensePlate = c.LicensePlate
                    INNER JOIN Users u ON rc.UserId = u.Id";

                SqlCommand command = new SqlCommand(query, connection);

                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    Car car = new Car
                    {
                        LicensePlate = reader["LicensePlate"].ToString(),
                        Name = reader["CarName"].ToString(),
                        Model = reader["Model"].ToString(),
                        Year = Convert.ToInt32(reader["Year"]),
                        Seats = Convert.ToInt32(reader["Seats"]),
                        Horsepower = Convert.ToInt32(reader["Horsepower"]),
                        DailyRate = Convert.ToDecimal(reader["DailyRate"]),
                        IsAvailable = Convert.ToBoolean(reader["IsAvailable"])
                    };

                    // Reconstruct User Object
                    User user = new User
                    {
                        Id = reader["UserId"].ToString(),
                        FullName = reader["FullName"].ToString(),
                        PhoneNumber = reader["PhoneNumber"].ToString(),
                        DrivingLicenseNumber = reader["DrivingLicenseNumber"].ToString(),
                        Email = reader["Email"].ToString()
                    };

                    RentContract contract = new RentContract(car, user, Convert.ToDateTime(reader["StartDate"]), Convert.ToDateTime(reader["EndDate"]))
                    {
                        ContractId = reader["ContractId"].ToString()
                    };

                    contracts.Add(contract);
                }
            }
            return contracts;
        }

        public static void Delete(string contractId)
        {
            using (SqlConnection connection = new SqlConnection(Database.ConnectionString))
            {
                string query = "DELETE FROM RentContracts WHERE ContractId = @ContractId";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@ContractId", contractId);

                connection.Open();
                command.ExecuteNonQuery();
            }
        }
    }
}