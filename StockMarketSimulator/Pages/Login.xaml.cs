using System.Windows;
using StockMarketSimulator.Pages;

namespace StockMarketSimulator.Pages
{
    public partial class Login : Window
    {
        public Login()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            string username = txtUsername.Text;
            string password = txtPassword.Password;

            if (username == "admin" && password == "admin")
            {
                Dashboard dashboard = new Dashboard();
                dashboard.Show();
                this.Close();
            }
            else
            {
                MessageBox.Show("Invalid username or password!\nTry: admin / admin",
                                "Login Failed",
                                MessageBoxButton.OK,
                                MessageBoxImage.Warning);
            }
        }
    }
}