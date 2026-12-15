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

namespace pr7
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        class Смартфон
        {
            string Марка;
            string Модель;
            int ЗарядБатареи;
            double ОбъемПамяти;
            double СвободнаяПамять;
            bool НаличиеСимКарты;

            public Смартфон(string марка, string модель, int заряд, double объем, bool сим)
            {
                Марка = марка;
                Модель = модель;
                ЗарядБатареи = заряд;
                ОбъемПамяти = объем;
                СвободнаяПамять = объем;
                НаличиеСимКарты = сим;
            }

            public string ТекущееСостояние()
            {
                string nalSimKart = " ";
                if (НаличиеСимКарты == true)
                {
                    nalSimKart = "Есть";
                }
                else
                {
                    nalSimKart = "No";
                }
                return "Информация о телефоне: \nМарка: " + Марка + "\nМодель: " + Модель + "\nЗаряд батареи: " + ЗарядБатареи + "%\nОбъем памяти: "
                    + ОбъемПамяти + " гб\nСвободная память: " + СвободнаяПамять + " гб\nНаличие сим-карты: " + nalSimKart;
            }

            public void Подзаряд(int procent)
            {
                ЗарядБатареи += procent;
            }

            public void УстановкаПриложения(double prilozhenie)
            {
                if (СвободнаяПамять >= prilozhenie)
                {
                    СвободнаяПамять -= prilozhenie;
                }
                else
                {
                    MessageBox.Show("Недостаточно свободной памяти. Приложение не будет установлено.");
                }
            }

            public void ПерезагрузкаУстроства()
            {
                MessageBox.Show("Телефон перезагружен.");
                ЗарядБатареи = 50;
                СвободнаяПамять = ОбъемПамяти / 3;
                НаличиеСимКарты = true;
            }

            public void ПроверкаСвязи()
            {
                if (НаличиеСимКарты == true && ЗарядБатареи >= 5)
                {
                    MessageBox.Show("Связь доступна.");
                }
            }

            public void Фотографирование()
            {
                СвободнаяПамять -= 0.5;
                MessageBox.Show("Пользователь доволен.");
            }
        }

        Смартфон s;

        private void b0_Click(object sender, RoutedEventArgs e)
        {
            bool sim = l1.SelectedIndex == 0;
            s = new Смартфон(t1.Text, t2.Text, int.Parse(t3.Text), double.Parse(t4.Text), sim);
            tb1.Text = s.ТекущееСостояние();
        }

        private void b2_Click(object sender, RoutedEventArgs e)
        {
            if (s == null) return;
            s.Подзаряд(int.Parse(t5.Text));
            tb1.Text = s.ТекущееСостояние();
        }

        private void b3_Click(object sender, RoutedEventArgs e)
        {
            if (s == null) return;
            s.УстановкаПриложения(double.Parse(t6.Text));
            tb1.Text = s.ТекущееСостояние();
        }

        private void b4_Click(object sender, RoutedEventArgs e)
        {
            if (s == null) return;
            s.ПерезагрузкаУстроства();
            tb1.Text = s.ТекущееСостояние();
        }

        private void b5_Click(object sender, RoutedEventArgs e)
        {
            if (s == null) return;
            s.ПроверкаСвязи();
        }

        private void b6_Click(object sender, RoutedEventArgs e)
        {
            if (s == null) return;
            s.Фотографирование();
            tb1.Text = s.ТекущееСостояние();
        }

        private void b7_Click(object sender, RoutedEventArgs e)
        {
            Window1 window1 = new Window1();
            window1.Show();
        }
    }
}