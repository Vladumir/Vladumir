using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using AutoservisApp.Models;

namespace AutoservisApp.Data
{
    public static class DatabaseHelper
    {
        private static string _connectionString = "Server=DESKTOP-VJ8IPOA\\SQLEXPRESS;Database=autoservis_db;Trusted_Connection=True;";

        public static void SetConnectionString(string connectionString)
        {
            _connectionString = connectionString;
        }

        public static bool TestConnection()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }


        public static User Authenticate(string username, string password)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = "SELECT id, username, full_name, role FROM users WHERE username = @username AND password = @password AND is_active = 1";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@username", username);
                    cmd.Parameters.AddWithValue("@password", password);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new User
                            {
                                Id = reader.GetInt32(0),
                                Username = reader.GetString(1),
                                FullName = reader.GetString(2),
                                Role = ParseRole(reader.GetString(3))
                            };
                        }
                    }
                }
            }
            return null;
        }

        public static List<User> GetAllUsers()
        {
            List<User> users = new List<User>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = "SELECT id, username, full_name, role FROM users WHERE is_active = 1";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        users.Add(new User
                        {
                            Id = reader.GetInt32(0),
                            Username = reader.GetString(1),
                            FullName = reader.GetString(2),
                            Role = ParseRole(reader.GetString(3))
                        });
                    }
                }
            }
            return users;
        }

        public static List<User> GetMasters()
        {
            List<User> masters = new List<User>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = "SELECT id, username, full_name, role FROM users WHERE role IN ('Receiver', 'RepairMaster') AND is_active = 1";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        masters.Add(new User
                        {
                            Id = reader.GetInt32(0),
                            Username = reader.GetString(1),
                            FullName = reader.GetString(2),
                            Role = ParseRole(reader.GetString(3))
                        });
                    }
                }
            }
            return masters;
        }

        public static void AddUser(User user)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = @"INSERT INTO users (username, password, full_name, role, is_active) 
                                 VALUES (@username, @password, @full_name, @role, 1);
                                 SELECT SCOPE_IDENTITY();";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@username", user.Username);
                    cmd.Parameters.AddWithValue("@password", user.Password);
                    cmd.Parameters.AddWithValue("@full_name", user.FullName);
                    cmd.Parameters.AddWithValue("@role", user.Role.ToString());

                    user.Id = Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }


        public static List<Order> GetAllOrders()
        {
            List<Order> orders = new List<Order>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = @"SELECT o.id, o.client_name, o.client_phone, o.car_model, o.license_plate, 
                                        o.repair_type, o.standard_hours, o.status, o.description, 
                                        o.created_date, o.due_date, o.assigned_master_id, u.full_name as master_name
                                 FROM orders o
                                 LEFT JOIN users u ON o.assigned_master_id = u.id
                                 ORDER BY o.created_date DESC";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        orders.Add(new Order
                        {
                            Id = reader.GetInt32(0),
                            ClientName = reader.GetString(1),
                            ClientPhone = reader.GetString(2),
                            CarModel = reader.GetString(3),
                            LicensePlate = reader.GetString(4),
                            RepairType = reader.GetString(5),
                            StandardHours = Convert.ToDouble(reader.GetDecimal(6)),
                            Status = ParseStatus(reader.GetString(7)),
                            Description = reader.IsDBNull(8) ? "" : reader.GetString(8),
                            CreatedDate = reader.GetDateTime(9),
                            DueDate = reader.IsDBNull(10) ? (DateTime?)null : reader.GetDateTime(10),
                            AssignedMasterId = reader.IsDBNull(11) ? (int?)null : reader.GetInt32(11),
                            AssignedMasterName = reader.IsDBNull(12) ? "" : reader.GetString(12)
                        });
                    }
                }
            }
            return orders;
        }

        public static List<Order> GetOrdersByMaster(int masterId)
        {
            List<Order> orders = new List<Order>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = @"SELECT o.id, o.client_name, o.client_phone, o.car_model, o.license_plate, 
                                        o.repair_type, o.standard_hours, o.status, o.description, 
                                        o.created_date, o.due_date, o.assigned_master_id
                                 FROM orders o
                                 WHERE o.assigned_master_id = @master_id
                                 ORDER BY o.created_date DESC";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@master_id", masterId);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            orders.Add(new Order
                            {
                                Id = reader.GetInt32(0),
                                ClientName = reader.GetString(1),
                                ClientPhone = reader.GetString(2),
                                CarModel = reader.GetString(3),
                                LicensePlate = reader.GetString(4),
                                RepairType = reader.GetString(5),
                                StandardHours = Convert.ToDouble(reader.GetDecimal(6)),
                                Status = ParseStatus(reader.GetString(7)),
                                Description = reader.IsDBNull(8) ? "" : reader.GetString(8),
                                CreatedDate = reader.GetDateTime(9),
                                DueDate = reader.IsDBNull(10) ? (DateTime?)null : reader.GetDateTime(10),
                                AssignedMasterId = reader.IsDBNull(11) ? (int?)null : reader.GetInt32(11)
                            });
                        }
                    }
                }
            }
            return orders;
        }

        public static Order GetOrderById(int id)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = @"SELECT o.id, o.client_name, o.client_phone, o.car_model, o.license_plate, 
                                        o.repair_type, o.standard_hours, o.status, o.description, 
                                        o.created_date, o.due_date, o.assigned_master_id
                                 FROM orders o WHERE o.id = @id";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Order
                            {
                                Id = reader.GetInt32(0),
                                ClientName = reader.GetString(1),
                                ClientPhone = reader.GetString(2),
                                CarModel = reader.GetString(3),
                                LicensePlate = reader.GetString(4),
                                RepairType = reader.GetString(5),
                                StandardHours = Convert.ToDouble(reader.GetDecimal(6)),
                                Status = ParseStatus(reader.GetString(7)),
                                Description = reader.IsDBNull(8) ? "" : reader.GetString(8),
                                CreatedDate = reader.GetDateTime(9),
                                DueDate = reader.IsDBNull(10) ? (DateTime?)null : reader.GetDateTime(10),
                                AssignedMasterId = reader.IsDBNull(11) ? (int?)null : reader.GetInt32(11)
                            };
                        }
                    }
                }
            }
            return null;
        }

        public static void AddOrder(Order order)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = @"INSERT INTO orders (client_name, client_phone, car_model, license_plate, 
                                                      repair_type, standard_hours, status, description, 
                                                      due_date, assigned_master_id, created_date)
                                 VALUES (@client_name, @client_phone, @car_model, @license_plate,
                                         @repair_type, @standard_hours, 'Created', @description,
                                         @due_date, @assigned_master_id, @created_date);
                                 SELECT SCOPE_IDENTITY();";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@client_name", order.ClientName);
                    cmd.Parameters.AddWithValue("@client_phone", order.ClientPhone);
                    cmd.Parameters.AddWithValue("@car_model", order.CarModel);
                    cmd.Parameters.AddWithValue("@license_plate", order.LicensePlate);
                    cmd.Parameters.AddWithValue("@repair_type", order.RepairType);
                    cmd.Parameters.AddWithValue("@standard_hours", (decimal)order.StandardHours);
                    cmd.Parameters.AddWithValue("@description", order.Description ?? "");
                    cmd.Parameters.AddWithValue("@due_date", order.DueDate.HasValue ? (object)order.DueDate.Value : DBNull.Value);
                    cmd.Parameters.AddWithValue("@assigned_master_id", order.AssignedMasterId.HasValue ? (object)order.AssignedMasterId.Value : DBNull.Value);
                    cmd.Parameters.AddWithValue("@created_date", DateTime.Now);

                    order.Id = Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        public static void UpdateOrder(Order order)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = @"UPDATE orders SET 
                                    client_name = @client_name,
                                    client_phone = @client_phone,
                                    car_model = @car_model,
                                    license_plate = @license_plate,
                                    repair_type = @repair_type,
                                    standard_hours = @standard_hours,
                                    description = @description,
                                    due_date = @due_date,
                                    assigned_master_id = @assigned_master_id
                                 WHERE id = @id";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", order.Id);
                    cmd.Parameters.AddWithValue("@client_name", order.ClientName);
                    cmd.Parameters.AddWithValue("@client_phone", order.ClientPhone);
                    cmd.Parameters.AddWithValue("@car_model", order.CarModel);
                    cmd.Parameters.AddWithValue("@license_plate", order.LicensePlate);
                    cmd.Parameters.AddWithValue("@repair_type", order.RepairType);
                    cmd.Parameters.AddWithValue("@standard_hours", (decimal)order.StandardHours);
                    cmd.Parameters.AddWithValue("@description", order.Description ?? "");
                    cmd.Parameters.AddWithValue("@due_date", order.DueDate.HasValue ? (object)order.DueDate.Value : DBNull.Value);
                    cmd.Parameters.AddWithValue("@assigned_master_id", order.AssignedMasterId.HasValue ? (object)order.AssignedMasterId.Value : DBNull.Value);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static void UpdateOrderStatus(int orderId, OrderStatus status, int userId = 1)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();

                using (SqlCommand cmd = new SqlCommand("sp_change_order_status", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@p_order_id", orderId);
                    cmd.Parameters.AddWithValue("@p_new_status", status.ToString());
                    cmd.Parameters.AddWithValue("@p_user_id", userId);
                    cmd.Parameters.AddWithValue("@p_comment", DBNull.Value);

                    cmd.ExecuteNonQuery();
                }
            }
        }


        public static List<Shift> GetAllShifts()
        {
            List<Shift> shifts = new List<Shift>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = @"SELECT s.id, s.shift_date, s.master_id, u.full_name, 
                                        s.start_time, s.end_time, s.is_active,
                                        (SELECT COUNT(*) FROM orders o WHERE o.shift_id = s.id) as orders_count
                                 FROM shifts s
                                 LEFT JOIN users u ON s.master_id = u.id
                                 ORDER BY s.shift_date DESC";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        shifts.Add(new Shift
                        {
                            Id = reader.GetInt32(0),
                            ShiftDate = reader.GetDateTime(1),
                            MasterId = reader.GetInt32(2),
                            MasterName = reader.IsDBNull(3) ? "" : reader.GetString(3),
                            StartTime = reader.GetDateTime(4),
                            EndTime = reader.IsDBNull(5) ? DateTime.Now : reader.GetDateTime(5),
                            IsActive = reader.GetBoolean(6),
                            OrdersCount = reader.GetInt32(7)
                        });
                    }
                }
            }
            return shifts;
        }

        public static Shift GetActiveShiftForMaster(int masterId)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = @"SELECT s.id, s.shift_date, s.master_id, u.full_name, s.start_time, s.end_time, s.is_active
                                 FROM shifts s
                                 LEFT JOIN users u ON s.master_id = u.id
                                 WHERE s.master_id = @master_id AND s.is_active = 1";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@master_id", masterId);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Shift
                            {
                                Id = reader.GetInt32(0),
                                ShiftDate = reader.GetDateTime(1),
                                MasterId = reader.GetInt32(2),
                                MasterName = reader.IsDBNull(3) ? "" : reader.GetString(3),
                                StartTime = reader.GetDateTime(4),
                                EndTime = reader.IsDBNull(5) ? DateTime.Now : reader.GetDateTime(5),
                                IsActive = reader.GetBoolean(6)
                            };
                        }
                    }
                }
            }
            return null;
        }

        public static void AddShift(Shift shift)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = @"INSERT INTO shifts (shift_date, master_id, start_time, end_time, is_active)
                                 VALUES (@shift_date, @master_id, @start_time, @end_time, @is_active);
                                 SELECT SCOPE_IDENTITY();";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@shift_date", shift.ShiftDate);
                    cmd.Parameters.AddWithValue("@master_id", shift.MasterId);
                    cmd.Parameters.AddWithValue("@start_time", shift.StartTime);
                    cmd.Parameters.AddWithValue("@end_time", shift.EndTime);
                    cmd.Parameters.AddWithValue("@is_active", shift.IsActive);

                    shift.Id = Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        public static void EndShift(int shiftId)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("sp_end_shift", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@p_shift_id", shiftId);
                    cmd.ExecuteNonQuery();
                }
            }
        }


        private static UserRole ParseRole(string role)
        {
            switch (role)
            {
                case "Administrator": return UserRole.Administrator;
                case "Receiver": return UserRole.Receiver;
                case "RepairMaster": return UserRole.RepairMaster;
                default: return UserRole.RepairMaster;
            }
        }

        private static OrderStatus ParseStatus(string status)
        {
            switch (status)
            {
                case "Created": return OrderStatus.Created;
                case "InRepair": return OrderStatus.InRepair;
                case "Ready": return OrderStatus.Ready;
                default: return OrderStatus.Created;
            }
        }

        public static DataTable GetServiceTypes()
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = "SELECT id, service_name, default_hours, base_price FROM service_types WHERE is_active = 1";
                using (SqlDataAdapter da = new SqlDataAdapter(query, conn))
                {
                    da.Fill(dt);
                }
            }
            return dt;
        }

        public static DataTable GetOrderStats()
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = "SELECT * FROM v_order_stats ORDER BY order_date DESC";
                using (SqlDataAdapter da = new SqlDataAdapter(query, conn))
                {
                    da.Fill(dt);
                }
            }
            return dt;
        }
    }
}