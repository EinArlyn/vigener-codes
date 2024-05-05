using Microsoft.Win32;
using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;

namespace Vigener_Codes
{
    /// <summary>
    /// Класс для открытия текстового файла и чтения из него
    /// </summary>
    public class ReadingFile
    {
        string Text;
        TextBox textBox;

        /// <summary>
        /// Конструктор класса
        /// </summary>
        /// <param name="button">Кнопка которой будет присвоено событие открытия файла</param>
        /// <param name="textBox">Поле в котором будет отображаться текст считаный из файла</param>
        public ReadingFile(Button button, TextBox textBox)
        {
            button.Click += Open;
            this.textBox = textBox;
        }

        /// <summary>
        /// Событие при нажатии кнопки для открытия окна в котором выбираеться тектовый файл
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Open(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            if (openFileDialog.ShowDialog() == true)
            {
                try
                {
                    Text = File.ReadAllText(openFileDialog.FileName);
                    MessageBox.Show("Файл успешно считан", "Чтение файла", MessageBoxButton.OK, icon: MessageBoxImage.Information);
                }
                catch (Exception ex)
                { MessageBox.Show($"При считывании файла произошла ошибка ({ex.Message})", "Открытие и чтение файла", MessageBoxButton.OK, icon: MessageBoxImage.Error); }
                finally
                { textBox.Text = Text.Replace(" ", "").ToLower(); }
            }
        }
    }
}