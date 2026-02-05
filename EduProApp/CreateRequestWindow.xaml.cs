using System;
using System.Collections.Generic;
using System.Windows;
using Microsoft.Data.SqlClient;
namespace EduProApp
{
    public class ClientItem
    {
        public int UserID { get; set; }
        public string FIO { get; set; }
    }
    public partial class CreateRequestWindow : Window
    {
        private List<ClientItem> _clients = new List<ClientItem>();
        private List<Course> _courses = new List<Course>();
        public CreateRequestWindow()
        {
            InitializeComponent();
            LoadData();
        }
        private void LoadData()
        {
            try
            {
                using (var conn = DB.GetConnection())
                {
                    conn.Open();
                    string sql = "SELECT UserID, FIO FROM Users WHERE RoleID = 3";
                    var cmd = new SqlCommand(sql, conn);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            _clients.Add(new ClientItem
                            {
                                UserID = (int)reader["UserID"],
                                FIO = reader["FIO"].ToString()
                            });
                        }
                    }
                    sql = @"SELECT c.*, d.DirectionName 
                            FROM Courses c 
                            JOIN CourseDirections d ON c.DirectionID = d.DirectionID
                            WHERE c.FreeSeats > 0";
                    cmd = new SqlCommand(sql, conn);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            _courses.Add(new Course
                            {
                                CourseID = (int)reader["CourseID"],
                                CourseName = reader["CourseName"].ToString(),
                                DirectionName = reader["DirectionName"].ToString(),
                                DurationHours = (int)reader["DurationHours"],
                                StartDate = (DateTime)reader["StartDate"],
                                Cost = (decimal)reader["Cost"],
                                Discount = reader["Discount"] != DBNull.Value ? (decimal)reader["Discount"] : 0,
                                GroupCapacity = (int)reader["GroupCapacity"],
                                FreeSeats = (int)reader["FreeSeats"],
                                ImageFileName = reader["ImageFileName"]?.ToString()
                            });
                        }
                    }
                }
                CmbClients.ItemsSource = _clients;
                CmbCourses.ItemsSource = _courses;
                if (_clients.Count > 0) CmbClients.SelectedIndex = 0;
                if (_courses.Count > 0) CmbCourses.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки данных: " + ex.Message);
            }
        }
        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
        private void BtnCreate_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (CmbClients.SelectedItem == null || CmbCourses.SelectedItem == null)
                {
                    MessageBox.Show("Выберите клиента и курс");
                    return;
                }
                if (!int.TryParse(TxtSeatCount.Text, out int seatCount) || seatCount <= 0)
                {
                    MessageBox.Show("Введите корректное количество мест");
                    return;
                }
                var client = (ClientItem)CmbClients.SelectedItem;
                var course = (Course)CmbCourses.SelectedItem;
                if (seatCount > course.FreeSeats)
                {
                    MessageBox.Show($"Недостаточно мест! Доступно: {course.FreeSeats}");
                    return;
                }
                using (var conn = DB.GetConnection())
                {
                    conn.Open();
                    string maxIdSql = "SELECT ISNULL(MAX(RequestID), 0) FROM Requests";
                    var maxIdCmd = new SqlCommand(maxIdSql, conn);
                    int newRequestId = (int)maxIdCmd.ExecuteScalar() + 1;
                    decimal totalCost = course.DiscountedCost * seatCount;
                    string insertSql = @"INSERT INTO Requests 
                                        (RequestID, CourseID, ClientID, RequestDate, Status, 
                                         SeatCount, TotalCost) 
                                        VALUES 
                                        (@id, @courseId, @clientId, GETDATE(), 'Новая',
                                         @seats, @total)";
                    var insertCmd = new SqlCommand(insertSql, conn);
                    insertCmd.Parameters.AddWithValue("@id", newRequestId);
                    insertCmd.Parameters.AddWithValue("@courseId", course.CourseID);
                    insertCmd.Parameters.AddWithValue("@clientId", client.UserID);
                    insertCmd.Parameters.AddWithValue("@seats", seatCount);
                    insertCmd.Parameters.AddWithValue("@total", totalCost);
                    insertCmd.ExecuteNonQuery();
                    string updateSql = "UPDATE Courses SET FreeSeats = FreeSeats - @seats WHERE CourseID = @courseId";
                    var updateCmd = new SqlCommand(updateSql, conn);
                    updateCmd.Parameters.AddWithValue("@seats", seatCount);
                    updateCmd.Parameters.AddWithValue("@courseId", course.CourseID);
                    updateCmd.ExecuteNonQuery();
                    MessageBox.Show($"Заявка #{newRequestId} создана успешно!");
                    DialogResult = true;
                    Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка создания заявки: " + ex.Message);
            }
        }
    }
}