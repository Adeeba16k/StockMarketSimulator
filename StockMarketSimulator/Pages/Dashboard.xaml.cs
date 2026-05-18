using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace StockMarketSimulator.Pages
{
    public partial class Dashboard : Window
    {
        public static double UserBalance = 10000;
        public static double TotalProfit = 0;
        public static int TotalStocksOwned = 0;
        public static System.Collections.Generic.List<Market.PortfolioItem> MyPortfolio =
            new System.Collections.Generic.List<Market.PortfolioItem>();

        // Market prices from Market page
        private double[] marketPrices = { 220.50, 180.75, 300.25, 350.00, 140.30, 130.80, 290.40 };
        private string[] stockSymbols = { "AAPL", "TSLA", "NVDA", "MSFT", "AMZN", "GOOGL", "META" };
        private string[] stockNames = { "Apple", "Tesla", "Nvidia", "Microsoft", "Amazon", "Google", "Meta" };

        private double[] graphPrices = { 100, 108, 105, 112, 118, 115, 125 };
        private string[] days = { "Mon", "Tue", "Wed", "Thu", "Fri", "Sat", "Sun" };
        private Random rand = new Random();

        public Dashboard()
        {
            InitializeComponent();
            UpdateDashboard();
            DrawGraph();
        }

        public void UpdateDashboard()
        {
            txtBalance.Text = $"${UserBalance:N2}";

            // Calculate Portfolio Current Value
            double portfolioValue = 0;
            double totalInvestment = 0;

            foreach (var stock in MyPortfolio)
            {
                // Find current market price
                int index = Array.IndexOf(stockSymbols, stock.Symbol);
                if (index >= 0)
                {
                    portfolioValue += marketPrices[index] * stock.Quantity;
                    totalInvestment += stock.TotalInvestment;
                }
            }

            TotalProfit = portfolioValue - totalInvestment;

            txtProfit.Text = $"${TotalProfit:N2}";
            txtOwned.Text = TotalStocksOwned.ToString();

            if (TotalProfit >= 0)
            {
                txtProfit.Foreground = new SolidColorBrush(Color.FromRgb(0, 255, 136));
                txtStatus.Text = "🟢 ACTIVE";
                txtStatus.Foreground = new SolidColorBrush(Color.FromRgb(0, 255, 136));
            }
            else
            {
                txtProfit.Foreground = new SolidColorBrush(Color.FromRgb(255, 68, 68));
                txtStatus.Text = "🔴 DOWN";
                txtStatus.Foreground = new SolidColorBrush(Color.FromRgb(255, 68, 68));
            }
        }

        private void DrawGraph()
        {
            graphCanvas.Children.Clear();

            double width = graphCanvas.ActualWidth;
            double height = graphCanvas.ActualHeight;

            if (width <= 10) width = 800;
            if (height <= 10) height = 200;

            double minPrice = graphPrices.Min();
            double maxPrice = graphPrices.Max();
            double range = maxPrice - minPrice;
            if (range == 0) range = 1;

            double barWidth = (width - 80) / graphPrices.Length - 8;
            double startX = 45;

            // Grid lines
            for (int i = 0; i <= 5; i++)
            {
                double y = (i * height / 5);
                Line gridLine = new Line();
                gridLine.Stroke = new SolidColorBrush(Color.FromRgb(68, 68, 68));
                gridLine.StrokeThickness = 0.5;
                gridLine.X1 = 0;
                gridLine.X2 = width;
                gridLine.Y1 = y;
                gridLine.Y2 = y;
                graphCanvas.Children.Add(gridLine);

                double price = maxPrice - (i * range / 5);
                TextBlock label = new TextBlock();
                label.Text = $"${price:F0}";
                label.Foreground = new SolidColorBrush(Color.FromRgb(136, 136, 136));
                label.FontSize = 9;
                Canvas.SetLeft(label, 5);
                Canvas.SetTop(label, y - 8);
                graphCanvas.Children.Add(label);
            }

            // Bars
            for (int i = 0; i < graphPrices.Length; i++)
            {
                double x = startX + i * (barWidth + 12);
                double barHeight = ((graphPrices[i] - minPrice) / range) * height;
                if (barHeight < 3) barHeight = 3;
                double y = height - barHeight;

                Brush barColor;
                if (i == 0)
                    barColor = new SolidColorBrush(Color.FromRgb(0, 212, 255));
                else if (graphPrices[i] >= graphPrices[i - 1])
                    barColor = new SolidColorBrush(Color.FromRgb(0, 255, 136));
                else
                    barColor = new SolidColorBrush(Color.FromRgb(255, 68, 68));

                Rectangle bar = new Rectangle();
                bar.Fill = barColor;
                bar.Width = barWidth;
                bar.Height = barHeight;
                Canvas.SetLeft(bar, x);
                Canvas.SetTop(bar, y);
                graphCanvas.Children.Add(bar);

                TextBlock dayLabel = new TextBlock();
                dayLabel.Text = days[i];
                dayLabel.Foreground = new SolidColorBrush(Color.FromRgb(136, 136, 136));
                dayLabel.FontSize = 10;
                Canvas.SetLeft(dayLabel, x + barWidth / 2 - 10);
                Canvas.SetTop(dayLabel, height + 5);
                graphCanvas.Children.Add(dayLabel);
            }

            // Trend line
            Polyline trendLine = new Polyline();
            trendLine.Stroke = new SolidColorBrush(Color.FromRgb(0, 212, 255));
            trendLine.StrokeThickness = 2;
            trendLine.StrokeDashArray = new DoubleCollection { 3, 3 };

            for (int i = 0; i < graphPrices.Length; i++)
            {
                double x = startX + i * (barWidth + 12) + barWidth / 2;
                double y = height - ((graphPrices[i] - minPrice) / range) * height;
                trendLine.Points.Add(new Point(x, y));
            }
            graphCanvas.Children.Add(trendLine);
        }

        private void btnRefresh_Click(object sender, RoutedEventArgs e)
        {
            // Update graph prices
            double lastPrice = graphPrices[graphPrices.Length - 1];
            double[] newPrices = new double[graphPrices.Length];
            newPrices[0] = lastPrice;

            for (int i = 1; i < graphPrices.Length; i++)
            {
                double change = (rand.NextDouble() - 0.5) * 15;
                newPrices[i] = newPrices[i - 1] + change;
                if (newPrices[i] < 50) newPrices[i] = 50;
                if (newPrices[i] > 200) newPrices[i] = 200;
            }

            graphPrices = newPrices;
            DrawGraph();

            // Update market prices randomly
            for (int i = 0; i < marketPrices.Length; i++)
            {
                double change = (rand.NextDouble() - 0.5) * 15;
                marketPrices[i] += change;
                if (marketPrices[i] < 50) marketPrices[i] = 50;
                if (marketPrices[i] > 500) marketPrices[i] = 500;
                marketPrices[i] = Math.Round(marketPrices[i], 2);
            }

            // Update Market page stocks list
            if (Market.stocksList != null && Market.stocksList.Count == marketPrices.Length)
            {
                for (int i = 0; i < marketPrices.Length; i++)
                {
                    Market.stocksList[i].Price = marketPrices[i];
                }
            }

            // Update Dashboard
            UpdateDashboard();

            txtFooter.Text = $"✅ Graph & Market updated! Prices changed.";
        }

        private void Window_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            DrawGraph();
        }

        private void btnMarket_Click(object sender, RoutedEventArgs e)
        {
            Market.UserBalance = UserBalance;
            Market.TotalProfit = TotalProfit;
            Market.MyPortfolio = MyPortfolio;

            Market market = new Market();
            market.Show();
            this.Close();
        }

        private void btnPortfolio_Click(object sender, RoutedEventArgs e)
        {
            Portfolio portfolio = new Portfolio();
            portfolio.Show();
            this.Close();
        }

        private void btnLogout_Click(object sender, RoutedEventArgs e)
        {
            Login login = new Login();
            login.Show();
            this.Close();
        }
    }
}