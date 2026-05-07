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

namespace WpfApp22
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

        private void btndoe_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                int getal1 = Convert.ToInt32(txtGetal3.Text);
                int getal2 = Convert.ToInt32(txtGetal2.Text);

                int resultaat = getal1 / getal2;
                lblResultaat.Content = "Resultaat: " + resultaat;
            }
            catch (DivideByZeroException)
            {
                MessageBox.Show("Delen door 0 kan niet.");
            }
            catch (FormatException)
            {
                MessageBox.Show("Geef geldige gehele getallen in.");
            }
            catch (OverflowException)
            {
                MessageBox.Show("Het ingegeven getal is te groot of te klein.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Algemene fout: " + ex.Message);
            }
            finally
            {
         
                txtGetal3.Clear();
                txtGetal2.Clear();
            }
        }
    }
}