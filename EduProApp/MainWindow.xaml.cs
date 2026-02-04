using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
namespace EduProApp
{
    public partial class MainWindow : Window
    {
        private bool _isManager;
        private List<Course> _allCourses = new List<Course>();

        public MainWindow(bool isManager)
        {
            InitializeComponent();
            _isManager = isManager;
            ManagerPanel.Visibility = _isManager ? Visibility.Visible : Visibility.Collapsed;

            LoadCourses();
        }
        private void LoadCourses()
        {
            try
            {
                _allCourses.Clear();
                using (var conn = DB.GetConnection())
                {
                    conn.Open();
                    string sql = @"SELECT c.*, d.DirectionName 
                           FROM Courses c 
                           JOIN CourseDirections d ON c.DirectionID = d.DirectionID";

                    var cmd = new SqlCommand(sql, conn);
                    using (var reader = cmd.ExecuteReader())
                    {
                        int colCourseID = reader.GetOrdinal("CourseID");
                        int colCourseName = reader.GetOrdinal("CourseName");
                        int colDirectionName = reader.GetOrdinal("DirectionName");
                        int colCost = reader.GetOrdinal("Cost");
                        int colStartDate = reader.GetOrdinal("StartDate");
                        int colDurationHours = reader.GetOrdinal("DurationHours");
                        int colGroupCapacity = reader.GetOrdinal("GroupCapacity");
                        int colFreeSeats = reader.GetOrdinal("FreeSeats");
                        int colImage = reader.GetOrdinal("ImageFileName");
                        bool hasDiscount = false;
                        for (int i = 0; i < reader.FieldCount; i++)
                        {
                            if (reader.GetName(i).Equals("Discount", StringComparison.OrdinalIgnoreCase))
                            {
                                hasDiscount = true;
                                break;
                            }
                        }

                        while (reader.Read())
                        {
                            _allCourses.Add(new Course
                            {
                                CourseID = reader.GetInt32(colCourseID),
                                CourseName = reader.GetString(colCourseName),
                                DirectionName = reader.GetString(colDirectionName),
                                Cost = reader.GetDecimal(colCost),
                                StartDate = reader.GetDateTime(colStartDate),
                                DurationHours = reader.GetInt32(colDurationHours),
                                GroupCapacity = reader.GetInt32(colGroupCapacity),
                                FreeSeats = reader.GetInt32(colFreeSeats),
                                ImageFileName = reader.IsDBNull(colImage) ? null : reader.GetString(colImage),
                                Discount = hasDiscount ? Convert.ToDouble(reader["Discount"]) : 0
                            });
                        }
                    }
                }
                ApplyFilters();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка БД: " + ex.Message);
            }
        }

        private void ApplyFilters()
        {
            var filtered = _allCourses.AsEnumerable();
            if (!string.IsNullOrWhiteSpace(TxtSearch.Text))
            {
                filtered = filtered.Where(p => p.CourseName.ToLower().Contains(TxtSearch.Text.ToLower()));
            }
            if (CmbSort.SelectedIndex == 1) 
                filtered = filtered.OrderBy(p => p.Cost);
            else if (CmbSort.SelectedIndex == 2) 
                filtered = filtered.OrderByDescending(p => p.Cost);

            ListCourses.ItemsSource = filtered.ToList();
        }
        private void FilterChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }
        private void BtnRequests_Click(object sender, RoutedEventArgs e)
        {
            new RequestsWindow().Show();
            this.Close();
        }
    }
}