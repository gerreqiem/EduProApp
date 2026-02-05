using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Windows;
using System.Windows.Controls;

namespace EduProApp
{
    public partial class RequestsWindow : Window
    {
        private string connString = @"Server=WIN-SHTGM5MQ7L1\SQLLUMPICSRU;Database=EduProCenter;Trusted_Connection=True;TrustServerCertificate=True;";

        public RequestsWindow()
        {
            InitializeComponent();
            LoadRequests();
        }

        // Добавляем метод для создания новой заявки
        private void BtnNewRequest_Click(object sender, RoutedEventArgs e)
        {
            var createWindow = new CreateRequestWindow();
            if (createWindow.ShowDialog() == true)
            {
                LoadRequests();
            }
        }

        private void LoadRequests()
        {
            if (GridRequests == null || TxtSearch == null || CmbStatus == null)
                return;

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
                    {
                        sql += " AND u.FIO LIKE @search";
                    }

                    if (CmbStatus.SelectedItem is ComboBoxItem item && item.Content.ToString() != "Все")
                    {
                        sql += " AND r.Status = @status";
                    }

                    sql += " ORDER BY r.RequestDate DESC";

                    SqlCommand cmd = new SqlCommand(sql, conn);

                    if (sql.Contains("@search"))
                        cmd.Parameters.AddWithValue("@search", "%" + TxtSearch.Text + "%");

                    if (sql.Contains("@status"))
                        cmd.Parameters.AddWithValue("@status", ((ComboBoxItem)CmbStatus.SelectedItem).Content.ToString());

                    SqlDataAdapter adp = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adp.Fill(dt);

                    GridRequests.ItemsSource = dt.DefaultView;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ошибка загрузки: " + ex.Message);
            }
        }

        private void ChangeStatus(int reqId, string status)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    conn.Open();
                    SqlCommand getInfoCmd = new SqlCommand(
                        @"SELECT r.SeatCount, c.FreeSeats, c.CourseID, r.Status 
                          FROM Requests r 
                          JOIN Courses c ON r.CourseID = c.CourseID 
                          WHERE r.RequestID = @id", conn);
                    getInfoCmd.Parameters.AddWithValue("@id", reqId);

                    int seatCount = 0, freeSeats = 0, courseId = 0;
                    string currentStatus = "";

                    using (SqlDataReader dr = getInfoCmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            seatCount = (int)dr["SeatCount"];
                            freeSeats = (int)dr["FreeSeats"];
                            courseId = (int)dr["CourseID"];
                            currentStatus = dr["Status"].ToString();
                        }
                    }

                    if (status == "Подтверждена" && currentStatus != "Подтверждена")
                    {
                        if (freeSeats < seatCount)
                        {
                            MessageBox.Show($"Мест нет! Нужно: {seatCount}, есть: {freeSeats}");
                            return;
                        }
                        UpdateSeats(conn, courseId, -seatCount);
                    }
                    else if (status == "Отменена" && currentStatus == "Подтверждена")
                    {
                        UpdateSeats(conn, courseId, seatCount);
                    }

                    SqlCommand updateStatusCmd = new SqlCommand("UPDATE Requests SET Status = @st WHERE RequestID = @id", conn);
                    updateStatusCmd.Parameters.AddWithValue("@st", status);
                    updateStatusCmd.Parameters.AddWithValue("@id", reqId);
                    updateStatusCmd.ExecuteNonQuery();

                    LoadRequests();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private void UpdateSeats(SqlConnection conn, int courseId, int amount)
        {
            SqlCommand cmd = new SqlCommand("UPDATE Courses SET FreeSeats = FreeSeats + @amt WHERE CourseID = @cid", conn);
            cmd.Parameters.AddWithValue("@amt", amount);
            cmd.Parameters.AddWithValue("@cid", courseId);
            cmd.ExecuteNonQuery();
        }

        private void Filter_Changed(object sender, EventArgs e)
        {
            LoadRequests();
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            new MainWindow(true).Show();
            this.Close();
        }

        private void BtnConfirm_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag != null)
                ChangeStatus(Convert.ToInt32(btn.Tag), "Подтверждена");
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag != null)
                ChangeStatus(Convert.ToInt32(btn.Tag), "Отменена");
        }
    }
}