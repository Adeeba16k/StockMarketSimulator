using System.Linq;
using System.Windows;

namespace StockMarketSimulator.Pages
{
    public partial class Portfolio : Window
    {
        public Portfolio()
        {
            InitializeComponent();
            LoadPortfolio();
        }

        private void LoadPortfolio()
        {
            try
            {
                // Market se owned stocks le lo
                var portfolioItems = Market.MyPortfolio;

                lvPortfolio.ItemsSource = null;
                lvPortfolio.ItemsSource = portfolioItems;

                int totalShares = portfolioItems.Sum(s => s.Quantity);
                txtTotalStocks.Text = totalShares.ToString();

                double portfolioValue = portfolioItems.Sum(s => s.TotalInvestment);
                txtPortfolioValue.Text = $"${portfolioValue:N2}";
            }
            catch (System.Exception ex)
            {
                MessageBox.Show("Error loading portfolio: " + ex.Message);
            }
        }

        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            Dashboard dashboard = new Dashboard();
            dashboard.Show();
            this.Close();
        }
    }
}