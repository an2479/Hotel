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

namespace Hotel
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Calc(object sender, MouseButtonEventArgs e)
        {
            DateTime date1 = cArrive.SelectedDate.Value;
            DateTime date2 = cLeave.SelectedDate.Value;
            //DayOfWeek day = date1.DayOfWeek;
            TimeSpan diff = date2 - date1;
            Nights.Text=(diff.Days).ToString();
            int payment=0;
            for (DateTime d = date1; d < date2; d = d.AddDays(1))
            {
                if (d.DayOfWeek == DayOfWeek.Friday || d.DayOfWeek == DayOfWeek.Saturday)
                    payment += 900;
                else
                    payment += 500;
            }
            total.Text=payment.ToString();
        }
    }
}
