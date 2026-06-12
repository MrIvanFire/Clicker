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
using System.Windows.Shapes;

namespace Clicker
{
    /// <summary>
    /// Логика взаимодействия для ShopWindow.xaml
    /// </summary>
    public partial class ShopWindow : Window
    {
        DataCoins newCoinsData;

        public ShopWindow(DataCoins coinsData)
        {
            InitializeComponent();
            newCoinsData = coinsData;
            DataContext = coinsData;
        }

        private void BackBtn_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void upgradeClickBtn_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (newCoinsData.Coins >= newCoinsData.ClickUpgradePrice)
                {
                    newCoinsData.Coins -= newCoinsData.ClickUpgradePrice;
                    newCoinsData.CoinsForClick++;
                    newCoinsData.CountUpgradesForClick++;
                }
                else
                {
                    throw new Exception($"у Вас недостаточно монет! \nНакопите еще {newCoinsData.ClickUpgradePrice - newCoinsData.Coins}, чтобы купить это улучшение");
                }
            }
            catch(Exception ex) 
            { 
                MessageBox.Show($"Ошибка операции: {ex.Message}", "Ошибка!",MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void autoClickUpgradeBtn_Click(object sender, RoutedEventArgs e)
        {

            try
            {
                if (newCoinsData.Coins >= newCoinsData.AutoClickUpgradePrice)
                {

                    newCoinsData.Coins -= newCoinsData.AutoClickUpgradePrice;
                    newCoinsData.CoinsInSecond++;
                    newCoinsData.CountUpgradesForAutoFarm++;
                }
                else
                {
                    throw new Exception($"у Вас недостаточно монет! \nНакопите еще {newCoinsData.AutoClickUpgradePrice - newCoinsData.Coins}, чтобы купить это улучшение");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка операции: {ex.Message}", "Ошибка!", MessageBoxButton.OK, MessageBoxImage.Warning);
            }

        }
    }
}
