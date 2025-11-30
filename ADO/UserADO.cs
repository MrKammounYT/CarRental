using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using Projet2.Models;

namespace Projet2.ADO
{
    public static class UserADO
    {
        public static void Add(User user)
        {
            using (SqlConnection connection = new SqlConnection(Database.ConnectionString))
            {
                string query = "INSERT INTO Users (Id, FullName, PhoneNumber, DrivingLicenseNumber, Email) " +
                               "VALUES (@Id, @FullName, @PhoneNumber, @DrivingLicenseNumber, @Email)";

                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@Id", user.Id);
                command.Parameters.AddWithValue("@FullName", user.FullName);
                command.Parameters.AddWithValue("@PhoneNumber", user.PhoneNumber);
                command.Parameters.AddWithValue("@DrivingLicenseNumber", user.DrivingLicenseNumber);
                command.Parameters.AddWithValue("@Email", user.Email);

                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        public static List<User> GetAll()
        {
            List<User> users = new List<User>();

            using (SqlConnection connection = new SqlConnection(Database.ConnectionString))
            {
                string query = "SELECT * FROM Users";
                SqlCommand command = new SqlCommand(query, connection);

                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    User user = new User
                    {
                        Id = reader["Id"].ToString(),
                        FullName = reader["FullName"].ToString(),
                        PhoneNumber = reader["PhoneNumber"].ToString(),
                        DrivingLicenseNumber = reader["DrivingLicenseNumber"].ToString(),
                        Email = reader["Email"].ToString()
                    };
                    users.Add(user);
                }
            }
            return users;
        }

        public static void Delete(string id)
        {
            using (SqlConnection connection = new SqlConnection(Database.ConnectionString))
            {
                string query = "DELETE FROM Users WHERE Id = @Id";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@Id", id);

                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        public static void Update(User user)
        {
            using (SqlConnection connection = new SqlConnection(Database.ConnectionString))
            {
                string query = "UPDATE Users SET FullName=@FullName, PhoneNumber=@PhoneNumber, " +
                               "DrivingLicenseNumber=@DrivingLicenseNumber, Email=@Email WHERE Id=@Id";

                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@Id", user.Id);
                command.Parameters.AddWithValue("@FullName", user.FullName);
                command.Parameters.AddWithValue("@PhoneNumber", user.PhoneNumber);
                command.Parameters.AddWithValue("@DrivingLicenseNumber", user.DrivingLicenseNumber);
                command.Parameters.AddWithValue("@Email", user.Email);

                connection.Open();
                command.ExecuteNonQuery();
            }
        }
    }
}