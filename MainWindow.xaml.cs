using Microsoft.Win32;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace WpfRGB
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
        private void sliChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            Szinez();
        }

        private void txt_LostFocus(object sender, RoutedEventArgs e)
        {
            if (sender is TextBox)
            {
                TextBox txt = sender as TextBox;
                try
                {
                   double ujErtek = Convert.ToDouble(txt.Text);
                    switch (txt.Name)
                    {
                        case "txtRed":
                            sliRed.Value = ujErtek;
                            break;
                        case "txtGreen":
                            sliGreen.Value = ujErtek;
                            break;
                        case "txtBlue":
                            sliBlue.Value = ujErtek;
                            break;
                    }
                }
                catch (FormatException)
                {
                    MessageBox.Show("Hibás számformátum!");
                    txt.Text = "0";
                    Szinez();
                }
            }
        }

        private void Szinez()
        {
            byte red = (byte)sliRed.Value;
            txtRed.Text = red.ToString();

            byte green = (byte)sliGreen.Value;
            txtGreen.Text = green.ToString();

            byte blue = (byte)sliBlue.Value;
            txtBlue.Text = blue.ToString();

            var ujSzin = new SolidColorBrush(Color.FromRgb(red, green, blue));

            ellipseSample.Fill = ujSzin;
        }

        private void ellipseSample_MouseRightButtonUp(object sender, MouseButtonEventArgs e)
        {
            byte red = (byte)sliRed.Value;
            txtRed.Text = red.ToString();

            byte green = (byte)sliGreen.Value;
            txtGreen.Text = green.ToString();

            byte blue = (byte)sliBlue.Value;
            txtBlue.Text = blue.ToString();

            string szinFuggveny = $"RGB({red},{green},{blue})";

            lbSzinek.Items.Add(szinFuggveny);
        }

        private void lbSzinek_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (lbSzinek.SelectedIndex == -1)
            {
                return;
            }

            string szinFuggveny = lbSzinek.Items[lbSzinek.SelectedIndex].ToString();
            szinFuggveny=szinFuggveny.Substring(4, szinFuggveny.Length - 5);

            var szinMezok = szinFuggveny.Split(",");
            sliRed.Value = Double.Parse(szinMezok[0]);
            sliGreen.Value = Double.Parse(szinMezok[1]);
            sliBlue.Value = Double.Parse(szinMezok[2]);


        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "CSv file (*.csv)| *.csv| All files (*.*)| *.*";

            sfd.OverwritePrompt = false;
            if (sfd.ShowDialog() == false) return;

            List<string> sorok = new List<string>();

            foreach (var elem in lbSzinek.Items)
            {
                sorok.Add(elem.ToString());
            }

            if (File.Exists(sfd.FileName))
            {
                MessageBoxResult valasz = MessageBox.Show(messageBoxText: "Ilyen állomány már létezik! Válasszon! \n Igen = Felülírás \n Nem = Hozzáfűzés \n Mégsem = Egyik sem",
                    caption:"Megerősítés kérése", button:MessageBoxButton.YesNoCancel, icon:MessageBoxImage.Warning, defaultResult:MessageBoxResult.Cancel);

                if (valasz == MessageBoxResult.Yes)
                {
                    File.WriteAllLines(sfd.FileName, sorok);
                }
                else if (valasz == MessageBoxResult.No)
                {
                    File.AppendAllLines(sfd.FileName, sorok);
                }
                else
                {
                    return;
                }
            }           
        }

        private void btnLoad_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            if (ofd.ShowDialog() == false) return;

            string[] sorok = File.ReadAllLines(ofd.FileName);

            if (lbSzinek.Items.Count != 0)
            {
                MessageBoxResult valasz = MessageBox.Show(messageBoxText: "Ilyen állomány már létezik! Válasszon! \n Igen = Felülírás \n Nem = Hozzáfűzés \n Mégsem = Egyik sem",
                    caption: "Megerősítés kérése", button: MessageBoxButton.YesNoCancel, icon: MessageBoxImage.Warning, defaultResult: MessageBoxResult.Cancel);

                if (valasz == MessageBoxResult.Yes)
                {
                    lbSzinek.Items.Clear();
                    foreach (var sor in sorok)
                    {
                        lbSzinek.Items.Add(sor);
                    }
                }
                else if (valasz == MessageBoxResult.No)
                {
                    foreach (var sor in sorok)
                    {
                        lbSzinek.Items.Add(sor);
                    }
                }
                else
                {
                    return;
                }
            }
        }

        private void btnRandom_Click(object sender, RoutedEventArgs e)
        {
            Random rnd = new Random();

            byte red = (byte)rnd.Next(0, 255);
            byte green = (byte)rnd.Next(0, 255);
            byte blue = (byte)rnd.Next(0, 255);

            sliRed.Value = red;
            sliGreen.Value = green;
            sliBlue.Value = blue;

            var ujSzin = new SolidColorBrush(Color.FromRgb(red, green, blue));

            ellipseSample.Fill = ujSzin;

        }

        private void hex_Lostfocus(object sender, RoutedEventArgs e)
        {
            string hex = hex_color.Text.Trim();
            Regex regex = new Regex(@"^#([A-Fa-f0-9]{6})$");

            if (regex.IsMatch(hex))
            {
                string red_hex = hex.Substring(1, 2);
                string green_hex = hex.Substring(3, 2);
                string blue_hex = hex.Substring(5, 2);

                byte red = (byte)Convert.ToInt32(red_hex,16);
                byte green = (byte)Convert.ToInt32(green_hex,16);
                byte blue = (byte)Convert.ToInt32(blue_hex,16);

                sliRed.Value = red;
                sliGreen.Value = green;
                sliBlue.Value = blue;

                var ujSzin = new SolidColorBrush(Color.FromRgb(red, green, blue));

                ellipseSample.Fill = ujSzin;
            }
            else
            {
                MessageBox.Show("Hibás számformátum!");
            }

        }
    }
}