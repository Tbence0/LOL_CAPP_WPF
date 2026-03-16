using LolCLI_V2;
using System.IO;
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

namespace LolWPF_V2
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        string keresettNev = "";
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            Program.Beolvas();
            dtgAdat.ItemsSource = Program.hosok;
        }

        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            keresettNev = tbxBevitel.Text;

            if (tbxBevitel.Text == "")
            {
                dtgAdat.ItemsSource = Program.hosok;
            }
            else
            {
                dtgAdat.ItemsSource = Program.hosok.Where(x => x.Name.Contains(tbxBevitel.Text));
            }

            tbxBevitel.Clear();
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string file = "teljes.txt";

                if (keresettNev != "")
                {
                    file = keresettNev + ".txt";
                }

                StreamWriter sw = new StreamWriter(file, false, Encoding.UTF8);

                foreach (var item in dtgAdat.Items)
                {
                    if (item is Hos)
                    {
                        sw.WriteLine($"Név: {(item as Hos).Name},\tHP={(item as Hos).HP}");
                    }
                }

                sw.Close();
                MessageBox.Show("Sikeres mentés");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}