using System.Windows;

namespace Calculator
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        static double cash;
        static double num;
        static string sign;
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            Tb.Text += "7";
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            Tb.Text += "8";
        }

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            num = double.Parse(Tb.Text);
            Tb.Text += "=";
            switch (sign)
            {
                case ("+"):
                    Tb.Text = $"{cash+num}";
                    break;
            }
        }

        private void Button_Click_3(object sender, RoutedEventArgs e)
        {
            cash = double.Parse( Tb.Text );
            Tb.Text = "";
            sign = "+";
        }

        private void Button_Click_4(object sender, RoutedEventArgs e)
        {
            Tb.Text += "9";
        }

        private void Button_Click_5(object sender, RoutedEventArgs e)
        {
            Tb.Text += "6";
        }
    }
}
