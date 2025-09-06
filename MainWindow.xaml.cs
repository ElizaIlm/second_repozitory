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

namespace first_pr
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void bb_click(object sender, RoutedEventArgs e)
        {
          
            double x = double.Parse(textbox1.Text);
            double y = double.Parse(textbpx2.Text);
            double resul = Calculate(x, y);
            label.Content = resul;
        }
        private double Calculate(double x, double y) 
        {

            double resuid = 1 + 1 / Math.Pow(x, 2);
            double rex = Math.Pow(resuid, x);
            double secont = 12 * Math.Pow(x, 2) * y;
            return rex - secont;
        
        }
    }
}
