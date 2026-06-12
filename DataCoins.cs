using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Clicker
{
    public class DataCoins : INotifyPropertyChanged
    {
        private int coins;
        private int coinsForClick = 1;
        private int coinsInSecond = 0;
        private int countUpgradesForClick = 0;
        private int countUpgradesForAutoFarm = 0;

        private int сlickUpgradePrice = 5;
        private int autoClickUpgradePrice = 25; 
        public event PropertyChangedEventHandler PropertyChanged;
        public void OnPropertyChanged([CallerMemberName] string prop = "")
        {
            if (PropertyChanged != null)
                PropertyChanged(this, new PropertyChangedEventArgs(prop));
        }

        public int Coins
        {
            get { return coins; }
            set
            {
                coins = value;
                OnPropertyChanged();
            }
        }

        public int CoinsForClick
        {
            get { return coinsForClick; }
            set
            {
                coinsForClick = value;
                OnPropertyChanged();
            }
        }

        public int CoinsInSecond
        {
            get { return coinsInSecond; }
            set
            {
                coinsInSecond = value;
                OnPropertyChanged();
            }
        }
        public int CountUpgradesForClick
        {
            get { return countUpgradesForClick; }
            set
            {
                countUpgradesForClick = value;
                OnPropertyChanged();
            }
        }

        public int CountUpgradesForAutoFarm
        {
            get { return countUpgradesForAutoFarm; }
            set
            {
                countUpgradesForAutoFarm = value;
                OnPropertyChanged();
            }
        }
        public int ClickUpgradePrice
        {
            get { return сlickUpgradePrice; }
            set
            {
                сlickUpgradePrice = value;
                OnPropertyChanged();
            }
        }

        public int AutoClickUpgradePrice
        {
            get { return autoClickUpgradePrice; }
            set
            {
                autoClickUpgradePrice = value;
                OnPropertyChanged();
            }
        }
    }
}
