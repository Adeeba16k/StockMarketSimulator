using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;

namespace StockMarketSimulator.Pages
{
    public partial class Market : Window
    {
        public class Stock
        {
            public string Company { get; set; } = "";
            public string Symbol { get; set; } = "";
            public double Price { get; set; }
            public string Change { get; set; } = "";
            public string Trend { get; set; } = "";
        }

        public class PortfolioItem
        {
            public string Company { get; set; } = "";
            public string Symbol { get; set; } = "";
            public int Quantity { get; set; }
            public double BuyPrice { get; set; }
            public double TotalInvestment { get; set; }
        }

        public static double UserBalance = 10000;
        public static double TotalProfit = 0;
        public static List<PortfolioItem> MyPortfolio = new List<PortfolioItem>();
        public static List<Stock> stocksList = new List<Stock>();

        public Market()
        {
            InitializeComponent();
            LoadStocks();
            LoadBuyCombo();
            LoadSellCombo();
            UpdateBalance();
        }

        private void LoadStocks()
        {
            stocksList = new List<Stock>
            {
                new Stock { Company = "Apple Inc.", Symbol = "AAPL", Price = 220.50, Change = "+2.5%", Trend = "📈" },
                new Stock { Company = "Tesla Inc.", Symbol = "TSLA", Price = 180.75, Change = "-1.2%", Trend = "📉" },
                new Stock { Company = "Nvidia Corp.", Symbol = "NVDA", Price = 300.25, Change = "+3.8%", Trend = "📈" },
                new Stock { Company = "Microsoft", Symbol = "MSFT", Price = 350.00, Change = "+1.2%", Trend = "📈" },
                new Stock { Company = "Amazon", Symbol = "AMZN", Price = 140.30, Change = "-0.5%", Trend = "📉" },
                new Stock { Company = "Google", Symbol = "GOOGL", Price = 130.80, Change = "+0.8%", Trend = "📈" },
                new Stock { Company = "Meta", Symbol = "META", Price = 290.40, Change = "-0.3%", Trend = "📉" }
            };
            lvStocks.ItemsSource = stocksList;
        }

        private void LoadBuyCombo()
        {
            cmbBuyStock.ItemsSource = stocksList;
            cmbBuyStock.DisplayMemberPath = "Company";
            if (stocksList.Count > 0)
                cmbBuyStock.SelectedIndex = 0;
        }

        private void LoadSellCombo()
        {
            var owned = MyPortfolio.Where(x => x.Quantity > 0).ToList();
            cmbSellStock.ItemsSource = owned;
            cmbSellStock.DisplayMemberPath = "Company";

            if (owned.Count > 0)
                cmbSellStock.SelectedIndex = 0;
            else
                cmbSellStock.ItemsSource = null;
        }

        private void UpdateBalance()
        {
            txtBalance.Text = UserBalance.ToString("F2");
        }

        private void btnBuy_Click(object sender, RoutedEventArgs e)
        {
            if (cmbBuyStock.SelectedItem == null)
            {
                txtMessage.Text = "❌ Select a stock first!";
                return;
            }

            if (!int.TryParse(txtBuyQuantity.Text, out int qty) || qty <= 0)
            {
                txtMessage.Text = "❌ Enter a valid quantity!";
                return;
            }

            Stock selected = (Stock)cmbBuyStock.SelectedItem;
            double totalCost = selected.Price * qty;

            if (totalCost > UserBalance)
            {
                txtMessage.Text = $"❌ Need ${totalCost}, you have ${UserBalance}";
                return;
            }

            // Add to portfolio
            var existing = MyPortfolio.FirstOrDefault(x => x.Symbol == selected.Symbol);
            if (existing != null)
            {
                existing.Quantity += qty;
                existing.TotalInvestment += totalCost;
            }
            else
            {
                MyPortfolio.Add(new PortfolioItem
                {
                    Company = selected.Company,
                    Symbol = selected.Symbol,
                    Quantity = qty,
                    BuyPrice = selected.Price,
                    TotalInvestment = totalCost
                });
            }

            UserBalance -= totalCost;
            UpdateBalance();
            LoadSellCombo();  // Refresh sell combo
            txtBuyQuantity.Text = "";
            txtMessage.Text = $"✅ Bought {qty} {selected.Company} shares!";
        }

        private void btnSell_Click(object sender, RoutedEventArgs e)
        {
            // Check if portfolio is empty
            if (MyPortfolio.Count == 0)
            {
                txtMessage.Text = "❌ You don't own any stocks! Buy something first.";
                return;
            }

            if (cmbSellStock.SelectedItem == null)
            {
                txtMessage.Text = "❌ Select a stock to sell!";
                return;
            }

            if (!int.TryParse(txtSellQuantity.Text, out int qty) || qty <= 0)
            {
                txtMessage.Text = "❌ Enter a valid quantity!";
                return;
            }

            PortfolioItem selected = (PortfolioItem)cmbSellStock.SelectedItem;

            if (qty > selected.Quantity)
            {
                txtMessage.Text = $"❌ You only have {selected.Quantity} shares of {selected.Company}!";
                return;
            }

            // Get current price
            Stock current = stocksList.First(x => x.Symbol == selected.Symbol);
            double sellValue = current.Price * qty;
            double avgPrice = selected.TotalInvestment / selected.Quantity;
            double profitLoss = sellValue - (avgPrice * qty);

            // Update portfolio
            selected.Quantity -= qty;
            selected.TotalInvestment -= avgPrice * qty;

            if (selected.Quantity == 0)
                MyPortfolio.Remove(selected);

            // Update balance and profit
            UserBalance += sellValue;
            TotalProfit += profitLoss;

            UpdateBalance();
            LoadSellCombo();  // Refresh sell combo after sell
            txtSellQuantity.Text = "";

            string profitMsg = profitLoss >= 0 ? $"Profit +${profitLoss:F2}" : $"Loss -${Math.Abs(profitLoss):F2}";
            txtMessage.Text = $"✅ Sold {qty} {selected.Company} shares! {profitMsg}";
        }

        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            Dashboard.UserBalance = UserBalance;
            Dashboard.TotalProfit = TotalProfit;
            Dashboard.TotalStocksOwned = MyPortfolio.Sum(x => x.Quantity);
            Dashboard.MyPortfolio = MyPortfolio;

            Dashboard dashboard = new Dashboard();
            dashboard.Show();
            this.Close();
        }
    }
}