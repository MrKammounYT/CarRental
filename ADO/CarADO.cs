using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using Projet2.Models;

namespace Projet2.ADO
{
    public static class CarADO
    {
        public static void Add(Car car)
        {
            using (SqlConnection connection = new SqlConnection(Database.ConnectionString))
            {
                string query = "INSERT INTO Cars (LicensePlate, Name, Model, Year, Seats, Horsepower, DailyRate, IsAvailable) " +
                               "VALUES (@LicensePlate, @Name, @Model, @Year, @Seats, @Horsepower, @DailyRate, @IsAvailable)";

                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@LicensePlate", car.LicensePlate);
                command.Parameters.AddWithValue("@Name", car.Name);
                command.Parameters.AddWithValue("@Model", car.Model);
                command.Parameters.AddWithValue("@Year", car.Year);
                command.Parameters.AddWithValue("@Seats", car.Seats);
                command.Parameters.AddWithValue("@Horsepower", car.Horsepower);
                command.Parameters.AddWithValue("@DailyRate", car.DailyRate);
                command.Parameters.AddWithValue("@IsAvailable", car.IsAvailable);

                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        public static List<Car> GetAll()
        {
            List<Car> cars = new List<Car>();

            using (SqlConnection connection = new SqlConnection(Database.ConnectionString))
            {
                string query = "SELECT * FROM Cars";
                SqlCommand command = new SqlCommand(query, connection);

                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    Car car = new Car
                    {
                        LicensePlate = reader["LicensePlate"].ToString(),
                        Name = reader["Name"].ToString(),
                        Model = reader["Model"].ToString(),
                        Year = Convert.ToInt32(reader["Year"]),
                        Seats = Convert.ToInt32(reader["Seats"]),
                        Horsepower = Convert.ToInt32(reader["Horsepower"]),
                        DailyRate = Convert.ToDecimal(reader["DailyRate"]),
                        IsAvailable = Convert.ToBoolean(reader["IsAvailable"])
                    };
                    cars.Add(car);
                }
            }
            return cars;
        }

        public static void Delete(string licensePlate)
        {
            using (SqlConnection connection = new SqlConnection(Database.ConnectionString))
            {
                string query = "DELETE FROM Cars WHERE LicensePlate = @LicensePlate";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@LicensePlate", licensePlate);

                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        public static void Update(Car car)
        {
            using (SqlConnection connection = new SqlConnection(Database.ConnectionString))
            {
                string query = "UPDATE Cars SET Name=@Name, Model=@Model, Year=@Year, Seats=@Seats, " +
                               "Horsepower=@Horsepower, DailyRate=@DailyRate, IsAvailable=@IsAvailable " +
                               "WHERE LicensePlate=@LicensePlate";

                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@LicensePlate", car.LicensePlate);
                command.Parameters.AddWithValue("@Name", car.Name);
                command.Parameters.AddWithValue("@Model", car.Model);
                command.Parameters.AddWithValue("@Year", car.Year);
                command.Parameters.AddWithValue("@Seats", car.Seats);
                command.Parameters.AddWithValue("@Horsepower", car.Horsepower);
                command.Parameters.AddWithValue("@DailyRate", car.DailyRate);
                command.Parameters.AddWithValue("@IsAvailable", car.IsAvailable);

                connection.Open();
                command.ExecuteNonQuery();
            }
        }
    }
}