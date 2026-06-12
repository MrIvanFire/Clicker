using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace Clicker
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        DataCoins coinsData;
        public MainWindow()
        {
            InitializeComponent();
            DispatcherTimer timer;

            coinsData = new DataCoins();
            DataContext = coinsData;

            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += Timer_Tick;
            timer.Start();
        }

        private void ClickBtn_Click(object sender, RoutedEventArgs e)
        {
            coinsData.Coins += coinsData.CoinsForClick;
        }

        private void ShopBtn_Click(object sender, RoutedEventArgs e)
        {
            ShopWindow shopWindow = new ShopWindow(coinsData);
            shopWindow.ShowDialog();
        }

        private void Timer_Tick(object sender, EventArgs e)
        { 
            coinsData.Coins += coinsData.CoinsInSecond;
        }
    }
}
