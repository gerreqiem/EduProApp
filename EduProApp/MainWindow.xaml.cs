using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Data.SqlClient;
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
                    string sql = @"SELECT c.CourseID, c.CourseName, d.DirectionName, 
                                          c.DurationHours, c.StartDate, c.Cost, c.Discount,
                                          c.GroupCapacity, c.FreeSeats, c.ImageFileName
                                   FROM Courses c
                                   JOIN CourseDirections d ON c.DirectionID = d.DirectionID";
                    var cmd = new SqlCommand(sql, conn);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            _allCourses.Add(new Course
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
                ApplyFilters();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки данных: " + ex.Message);
            }
        }
        private void ApplyFilters()
        {
            if (TxtSearch == null || CmbSort == null || ListCourses == null)
                return;
            var filtered = _allCourses.AsEnumerable();
            if (_isManager)
            {
                if (!string.IsNullOrWhiteSpace(TxtSearch.Text))
                    filtered = filtered.Where(c => c.CourseName.ToLower().Contains(TxtSearch.Text.ToLower()));
                if (CmbSort.SelectedIndex == 1)
                    filtered = filtered.OrderBy(c => c.DiscountedCost);
                else if (CmbSort.SelectedIndex == 2)
                    filtered = filtered.OrderByDescending(c => c.DiscountedCost);
            }
            ListCourses.ItemsSource = filtered.ToList();
        }
        private void FilterChanged(object sender, RoutedEventArgs e)
        {
            ApplyFilters();
        }
        private void BtnRequests_Click(object sender, RoutedEventArgs e)
        {
            RequestsWindow requestsWindow = new RequestsWindow();
            requestsWindow.Show();
            this.Close();
        }
    }
}