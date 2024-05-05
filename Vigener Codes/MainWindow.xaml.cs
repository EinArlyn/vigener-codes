using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;

namespace Vigener_Codes
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private ReadingFile readingFile = null; //Объект класса для открытия файла и чтения из него
        private Vigenener vigenener = null;

        /// <summary>
        /// Конструктор главного окна программы
        /// </summary>
        public MainWindow() => InitializeComponent();

        private void Grid_Loaded(object sender, RoutedEventArgs e) => readingFile = new ReadingFile(button: Open, textBox: EncryptedText);

        private void EncryptedText_TextChanged(object sender, TextChangedEventArgs e)
        {
            KeySearch.IsEnabled = EncryptedText.Text.Length == 0 ? false : true;
            Keys.Items.Clear();
            Keys.IsEnabled = false;
            checkSymbol.IsEnabled = true;
            checkLetter.IsEnabled = true;
        }

        private void KeySearch_Click(object sender, RoutedEventArgs e)
        {
            vigenener = new Vigenener(EncryptedText.Text, (bool)checkSymbol.IsChecked, (bool)checkLetter.IsChecked);
            int KeyLength = vigenener.KasiskiTest();
            vigenener.CiphertextTable(EncryptedText.Text, KeyLength, CipherTable);
            vigenener.FrequencyLetters(KeyLength, Frequency);
            vigenener.Sum();
            vigenener.MatchIndex();
            vigenener.MutualMatchIndex();
            vigenener.AddingKeys(KeyLength, Keys);
            Keys.IsEnabled = true;
            MessageBox.Show("Возможные ключи найдены", "Поиск ключей", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void Keys_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (Keys.SelectedItem != null)
                DecryptedText.Text = vigenener.Decrypt(Keys.SelectedItem.ToString(), EncryptedText.Text);
        }

        private void ReadMe_Click(object sender, RoutedEventArgs e) => Process.Start("ReadMe.txt");
    }
}