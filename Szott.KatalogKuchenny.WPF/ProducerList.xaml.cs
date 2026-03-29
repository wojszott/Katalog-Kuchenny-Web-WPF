using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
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
using Szott.KatalogKuchenny.Interfaces;
using Szott.KatalogKuchenny.WPF.ViewModels;

namespace Szott.KatalogKuchenny.WPF
{
    /// <summary>
    /// Logika interakcji dla klasy ProducerList.xaml
    /// </summary>
    public partial class ProducerList : Window
    {
        public ProducerList(BLC.BLC blc)
        {
            InitializeComponent();
            this.DataContext = new ProducerListViewModel(blc);
        }
    }
}
