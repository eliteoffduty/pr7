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

namespace pr7
{
    /// <summary>
    /// Логика взаимодействия для Window1.xaml
    /// </summary>
    public partial class Window1 : Window
    {
        public Window1()
        {
            InitializeComponent();
        }

        private void Check_Click(object sender, RoutedEventArgs e)
        {
            tbResult.Text = "";

            if (!int.TryParse(tbNumber.Text, out int number))
            {
                tbResult.Text = "Ошибка: введите целое число";
                return;
            }

            if (number < 100 || number > 999)
            {
                tbResult.Text = "Ошибка: нужно трёхзначное число";
                return;
            }

            int first = number / 100;   // первая цифра
            int last = number % 10;     // последняя цифра

            if (first == last)
                tbResult.Text = $"Число {number} является палиндромом";
            else
                tbResult.Text = $"Число {number} НЕ является палиндромом";
        }
    }
}
