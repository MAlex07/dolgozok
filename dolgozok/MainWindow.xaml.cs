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

namespace dolgozok
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
			var loader = new Beolvasas();
			var dolgozok = loader.Betolt("dolgozok.txt");

			lb_nevek.ItemsSource = dolgozok;

			//A listázáshoz használtam chatGPT-t

		}

		private void lb_nevek_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			var dolgozoAdatok = lb_nevek.SelectedItem as Dolgozo;

			if(dolgozoAdatok != null)
			{
				lbl_adatok.Content = $"{dolgozoAdatok.Nev}, {dolgozoAdatok.Beosztas}, {dolgozoAdatok.Email}, {dolgozoAdatok.Telefonszam}, {dolgozoAdatok.Fizetes}, {dolgozoAdatok.Nem}";
			}
		}
	}
	}

