using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows;
using System.Windows.Controls;
namespace EduProApp
{
    public partial class RequestsWindow : Window
    {
        private string connString = @"Server=WIN-SHTGM5MQ7L1\SQLLUMPICSRU;Database=EduProCenter;Trusted_Connection=True;";
        public RequestsWindow()
        {
            InitializeComponent();
            LoadRequests();
        }
        private void LoadRequests()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    conn.Open();
                    string sql = @"SELECT r.RequestID, r.Status, r.RequestDate, 
                                   c.CourseName AS CourseTitle, u.FIO AS ClientFIO 
                                   FROM Requests r
                                   JOIN Courses c ON r.CourseID = c.CourseID
                                   JOIN Users u ON r.ClientID = u.UserID
                                   WHERE 1=1";
                    if (!string.IsNullOrWhiteSpace(TxtSearch.Text))
                        sql += " AND (u.FIO LIKE @search OR CAST(r.RequestID AS VARCHAR) LIKE @search)";
                    if (CmbStatus.SelectedItem is ComboBoxItem item && item.Content.ToString() != "Все")
                        sql += $" AND r.Status = '{item.Content}'";
                    sql += " ORDER BY r.RequestDate DESC"; 
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@search", "%" + TxtSearch.Text + "%");
                    SqlDataAdapter adp = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adp.Fill(dt);
                    GridRequests.ItemsSource = dt.DefaultView;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Критическая ошибка при загрузке данных: " + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void ChangeStatus(int reqId, string status)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    conn.Open();
                    if (status == "Подтверждена")
                    {
                        SqlCommand check = new SqlCommand(
                            "SELECT c.FreeSeats, c.CourseID FROM Requests r JOIN Courses c ON r.CourseID = c.CourseID WHERE r.RequestID = @id", conn);
                        check.Parameters.AddWithValue("@id", reqId);
                        using (SqlDataReader dr = check.ExecuteReader())
                        {
                            if (dr.Read())
                            {
                                int seats = (int)dr["FreeSeats"];
                                int cId = (int)dr["CourseID"];
                                if (seats <= 0)
                                {
                                    MessageBox.Show("Невозможно подтвердить: нет свободных мест!", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                                    return;
                                }
                                dr.Close();
                                new SqlCommand($"UPDATE Courses SET FreeSeats = FreeSeats - 1 WHERE CourseID = {cId}", conn).ExecuteNonQuery();
                            }
                        }
                    }
                    SqlCommand cmd = new SqlCommand("UPDATE Requests SET Status = @st WHERE RequestID = @id", conn);
                    cmd.Parameters.AddWithValue("@st", status);
                    cmd.Parameters.AddWithValue("@id", reqId);
                    cmd.ExecuteNonQuery();
                    LoadRequests(); 
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при изменении статуса: " + ex.Message);
            }
        }
        private void Filter_Changed(object sender, EventArgs e) => LoadRequests();
        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            new MainWindow(true).Show();
            this.Close();
        }
        private void BtnConfirm_Click(object sender, RoutedEventArgs e) => ChangeStatus(Convert.ToInt32((sender as Button).Tag), "Подтверждена");
        private void BtnCancel_Click(object sender, RoutedEventArgs e) => ChangeStatus(Convert.ToInt32((sender as Button).Tag), "Отменена");
    }
}