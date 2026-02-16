using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using SampleAdo.Models;

namespace SampleAdo.Services
{
    public class UserService : IUserService
    {
        public readonly IConfiguration _configuration;

        public UserService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public string TestConnection()
        {
            string connectionString = _configuration.GetConnectionString("DefaultConnection");

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                return "CONNECTIO SUCCESSFULL";
            }
        }

        public List<UserDto> GetUser()
        {
            List<UserDto> users = new List<UserDto>();

            string connectionString = _configuration.GetConnectionString("DefaultConnection");

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT Id,Name,Place From Users";

                con.Open();

                using (SqlCommand cmd = new SqlCommand(query,con))
                {
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            users.Add(new UserDto
                            {
                                Id = Convert.ToInt32(reader["Id"]),
                                Name = reader["Name"]?.ToString(),
                                Place = reader["Place"]?.ToString()
                            });
                        }
                    }
                }
            }
            return users;
        }

        public UserDto GetUserById(int Id)
        {
            UserDto user = null;

            string cs = _configuration.GetConnectionString("DefaultConnection");

            using(SqlConnection con = new SqlConnection(cs))
            {
                string query = "Select Id,Name,Place From users Where Id = @Id";
                
                con.Open();

                using (SqlCommand cmd = new SqlCommand(query,con))
                {
                    cmd.Parameters.AddWithValue("@Id",Id);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            user = new UserDto
                            {
                                Id = Convert.ToInt32(reader["Id"]),
                                Name = reader["Name"]? .ToString(),
                                Place = reader["Place"]?.ToString()
                            };
                        }
                    }

                }
            }
            return user;
        }
        public int AddUser(UserDto user)
        {
            string cs = _configuration.GetConnectionString("DefaultConnection");

            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();

                string query = "Insert Into users(Name,Place) values(@Name,@Place)";

                using (SqlCommand cmd = new SqlCommand(query,con))
                {
                    cmd.Parameters.AddWithValue("@Name",user.Name);
                    cmd.Parameters.AddWithValue("@Place",user.Place);

                    return cmd.ExecuteNonQuery();

                }
            }
        }
        public int UpdateUser(UserDto user)
        {
            string cs = _configuration.GetConnectionString("DefaultConnection");
            
            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();
                string query = "Update Users Set Name = @Name ,Place=@Place where Id = @Id";
                using (SqlCommand cmd = new SqlCommand(query,con))
                {
                    cmd.Parameters.AddWithValue("@Id",user.Id);
                    cmd.Parameters.AddWithValue("@Name",user.Name);
                    cmd.Parameters.AddWithValue("@Place",user.Place);

                    return cmd.ExecuteNonQuery();
                }
            }
        }
        public int DeleteUser(int id)
        {
            string cs = _configuration.GetConnectionString("DefaultConnection");

            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();

                string query = "Delete From Users where Id = @id ";

                using (SqlCommand cmd = new SqlCommand(query,con))
                {
                    cmd.Parameters.AddWithValue("@Id" , id);

                    return cmd.ExecuteNonQuery();
                }
            }
        }
        
    }
}