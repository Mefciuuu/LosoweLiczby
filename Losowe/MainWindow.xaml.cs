using System;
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

namespace Losowe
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

        private void RollButton_Click(object sender, RoutedEventArgs e)
        {
            int value = Random.Shared.Next(1, 7); // 1..6
            string fileName = $"{value}.png";

            try
            {
                // Zakładamy, że obrazy są dołączone jako Content i kopiowane do katalogu wyjściowego.
                var uri = new Uri($"pack://siteoforigin:,,,/{fileName}", UriKind.Absolute);
                DiceImage.Source = new BitmapImage(uri);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Nie można wczytać pliku {fileName}.\nSzczegóły: {ex.Message}", "Błąd", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}