using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace kante
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            btnaff.IsEnabled = false;
            btnajt.IsEnabled = false;
            btnre.IsEnabled = false;
        }

        private void tbxnom_TextChanged(object sender, TextChangedEventArgs e)
        {
            btnajt.IsEnabled=true;
            tbxnom.Focus();
        }

        private void btnajt_Click(object sender, RoutedEventArgs e)
        {
            int étu, liste ;
            
            lbns.Items.Add(tbxnom.Text);
            tbxnom.Clear();
            liste = Convert.ToInt16(lbns.Items.Count);
            for (int i = 0; liste != -1; i++)
                étu = liste + 1;
        }

        private void btnaff_Click(object sender, RoutedEventArgs e)
        {
            Selected
        }
    }
}