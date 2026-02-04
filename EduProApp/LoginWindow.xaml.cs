using System;
using System.Data.SqlClient;
using System.Windows;
namespace EduProApp
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }
        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtLogin.Text) || string.IsNullOrWhiteSpace(TxtPassword.Password))
            {
                MessageBox.Show("Введите логин и пароль!", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            try
            {
                using (var conn = DB.GetConnection())
                {
                    conn.Open();
                    string sql = "SELECT RoleID FROM Users WHERE Login = @l AND Password = @p";
                    var cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@l", TxtLogin.Text.Trim());
                    cmd.Parameters.AddWithValue("@p", TxtPassword.Password.Trim());

                    object result = cmd.ExecuteScalar();

                    if (result != null)
                    {
                        int roleId = Convert.ToInt32(result);
                        bool isManagerOrAdmin = (roleId == 1 || roleId == 2);
                        MainWindow main = new MainWindow(isManagerOrAdmin);
                        main.Show();
                        this.Close(); 
                    }
                    else
                    {
                        MessageBox.Show("Неверный логин или пароль!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Технические подробности ошибки");
            }
        }
        private void BtnGuest_Click(object sender, RoutedEventArgs e)
        {
            new MainWindow(false).Show();
            this.Close();
        }
    }
}