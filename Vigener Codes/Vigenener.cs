using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Controls;

namespace Vigener_Codes
{
    /// <summary>
    /// Класс для работы с функциями шифра виженера
    /// </summary>
    public class Vigenener : OtherFunctions
    {
        private string EncryptedText; //Зашифрованный текст
        private char[,] Table; //Двумерный массив с зашифрованным текстом
        private DataTable DataFrequency; //Данные таблицы частот
        private List<Dictionary<char, int>> ListFrequencies = new List<Dictionary<char, int>>(); //Список с частотами
        private int[] SumFrequencies; //Массив с суммами частот каждого стобца
        private double[] IndexMatch; //Массив для индекса совпадений
        private int[] shift; //Массив сдвигов

        /// <summary>
        /// Конструктор для класса Виженера
        /// </summary>
        /// <param name="EncryptedText">Зашифрованный текст</param>
        /// <param name="Symbol">Указывает, добавлять пробел в алфавит или нет</param>
        /// <param name="Letter">Указывает, добавлять букву "ё" в алфавит или нет</param>
        public Vigenener(string EncryptedText, bool Symbol, bool Letter)
        {
            CreatingAlphabet(Symbol, Letter); //Создаём алфавит
            this.EncryptedText = EncryptedText;
        }

        /// <summary>
        /// Поиск повторений и длины ключа при помощи теста Касиски
        /// </summary>
        public int KasiskiTest()
        {
            const int MinLength = 3; //Минимальная длина повторяющегося слова
            string searchWord = "";

            Dictionary<string, int> repeats = new Dictionary<string, int>(); //Повторения
            List<int> Distance = new List<int>(); //Список дистанций между повторениями

            SearchRepeat(EncryptedText, MinLength, repeats); //Ищем повторения в зашифрованом тексте
            var dir = repeats.OrderByDescending(x => x.Value);

            foreach (var s in dir)
            {
                searchWord = s.Key;
                break;
            }

            for (int i = 0; i < EncryptedText.Length - MinLength + 1; i++) //Определение дистанций
            {
                if (searchWord.Equals(EncryptedText.Substring(i, MinLength)))
                {
                    if (Distance.Count == 0)
                        Distance.Add(i);
                    else
                    {
                        int dis = i;
                        foreach(int j in Distance)
                            dis -= j;
                        Distance.Add(dis);
                    }
                }
            }

            int SD = 0; //Сумма дистанций
            foreach (var D in Distance)
                SD += D;
            Distance.RemoveAt(0);
            Distance.Add(EncryptedText.Length - SD);

            List<int> Keys = new List<int>();
            int BigCount = 0;
            for (int i = 2; i < 10; i++)
            {
                int Count = 0;
                foreach (var D in Distance)
                {
                    if (D % i == 0)
                        Count++;
                }

                if (Count > BigCount)
                {
                    Keys.Clear();
                    Keys.Add(i);
                    BigCount = Count;
                }
                else
                {
                    if (Count == BigCount)
                        Keys.Add(i);
                }
            }

            return Keys[Keys.Count - 1];
        }

        /// <summary>
        /// Функция разбития шифротекста в таблицу
        /// </summary>
        /// <param name="EncryptedText">Зашифрованный текст</param>
        /// <param name="KeyLength">Длина ключа</param>
        /// <param name="CipherTable">Таблица</param>
        public void CiphertextTable(string EncryptedText, int KeyLength, DataGrid CipherTable)
        {
            Table = new char[EncryptedText.Length / KeyLength + 1, KeyLength];

            for (int index = 0; index < EncryptedText.Length; index++)
            {
                int i = index / KeyLength;
                int j = index - (i * KeyLength);

                Table[i, j] = EncryptedText[index];
            }

            CipherTable.ItemsSource = FillingCipherTable(Table, KeyLength, EncryptedText.Length / KeyLength + 1);
        }

        /// <summary>
        /// Функция для определения частоты букв для столбцов
        /// </summary>
        /// <param name="KeyLength">Длина ключа (для определения количество столбцов)</param>
        /// <param name="Frequency">Таблица с частотой</param>
        public void FrequencyLetters(int KeyLength, DataGrid Frequency)
        {
            //Создаём список с алфавитом для каждого столбца
            for (int i = 0; i < KeyLength; i++) 
                ListFrequencies.Add(FillingListFrequencies());

            //Ищем частоты в каждом столбце
            for (int i = 0; i < KeyLength; i++)
            {
                Dictionary<char, int> dictionary = ListFrequencies[i];
                for (int j = 0; j < EncryptedText.Length / KeyLength + 1; j++)
                    if (dictionary.ContainsKey(Table[j, i]))
                        dictionary[Table[j, i]]++;

                ListFrequencies[i] = dictionary;
            }

            DataFrequency = FillingFrequencyTable(KeyLength, ListFrequencies);

            //Заполним таблицу частот
            Frequency.ItemsSource = DataFrequency.DefaultView;
        }

        /// <summary>
        /// Функция для подсчёта сумм частот в каждом столбце
        /// </summary>
        public void Sum()
        {
            SumFrequencies = new int[ListFrequencies.Count];
            for (int i = 0; i < ListFrequencies.Count; i++)
            {
                int S = 0;
                Dictionary<char, int> dictionary = ListFrequencies[i];
                foreach (var Frequencie in dictionary)
                    S += Frequencie.Value;
                SumFrequencies[i] = S;
            }

            DataRow dataRow = DataFrequency.NewRow();
            dataRow[0] = "Сумма";
            for (int i = 0; i < SumFrequencies.Length; i++)
                dataRow[i + 1] = SumFrequencies[i];
            DataFrequency.Rows.Add(dataRow);
        }

        /// <summary>
        /// Функция для подсчёта индекса совпадений для каждого столбца
        /// </summary>
        public void MatchIndex()
        {
            IndexMatch = new double[ListFrequencies.Count];

            for (int i = 0; i < ListFrequencies.Count; i++)
            {
                double S = 0;
                Dictionary<char, int> dictionary = ListFrequencies[i];
                foreach (var Frequencie in dictionary)
                    S += Frequencie.Value * (Frequencie.Value - 1);
                IndexMatch[i] = S / (SumFrequencies[i] * (SumFrequencies[i] - 1));
            }

            DataRow dataRow = DataFrequency.NewRow();
            dataRow[0] = "Инд. совпадений";
            for (int i = 0; i < IndexMatch.Length; i++)
                dataRow[i + 1] = IndexMatch[i];
            DataFrequency.Rows.Add(dataRow);
        }

        /// <summary>
        /// Функция для нахождения Взаимного индекса совпадений в каждом стоблце кроме первого
        /// </summary>
        public void MutualMatchIndex()
        {
            shift = new int[ListFrequencies.Count - 1]; //Массив сдвигов

            Dictionary<char, int> collumn = ListFrequencies[0]; //Берём первый столбец

            //Список значений частот из первого столбца
            List<int> listFirstCollumn = new List<int>();
            listFirstCollumn = SampleValues(collumn); //Выбираем только значения и добавляем их в список

            for (int index = 1; index < ListFrequencies.Count; index++) //Пройдёмся по всем стобцам
            {
                collumn = ListFrequencies[index];
                List<int> listValue = SampleValues(collumn);
                int indexShift= 0; //Найденый сдвиг
                double indexValue = 0; //Значение самого большого взаимного индекса совпадений

                for (int shiftIndex = 0; shiftIndex < listValue.Count; shiftIndex++) //Сдвиги
                {
                    double MMI = 0;

                    for (int valueIndex = 0; valueIndex < listValue.Count; valueIndex++) //Алфавит
                        MMI += listFirstCollumn[valueIndex] * listValue[valueIndex];

                    MMI /= (SumFrequencies[0] * SumFrequencies[index]);
                    if (indexValue < MMI)
                    {
                        indexShift = shiftIndex;
                        indexValue = MMI;
                    }

                    listValue.Insert(0, listValue[listValue.Count - 1]);
                    listValue.RemoveAt(listValue.Count - 1);
                }
                shift[index - 1] = indexShift; //Сохраняем наш сдвиг
            }
        }

        /// <summary>
        /// Функция для определения возможных ключевых слов
        /// </summary>
        /// <param name="KeyLength">Длина ключа</param>
        /// <param name="listKeys">Список возможных ключей</param>
        public void AddingKeys(int KeyLength, ComboBox listKeys)
        {
            char[,] Keys = new char[Alphabet.Count, KeyLength];

            for (int index = 0; index < KeyLength; index++)
            {
                List<char> collumn = new List<char>(Alphabet);

                if (index != 0) //Если не первый столбец
                {
                    for (int shiftIndex = 0; shiftIndex < shift[index - 1]; shiftIndex++)//Сдвигаем наш алфавит
                    {
                        collumn.Insert(0, collumn[collumn.Count - 1]);
                        collumn.RemoveAt(collumn.Count - 1);
                    }
                }

                for (int i = 0; i < Alphabet.Count; i++)
                    Keys[i, index] = collumn[i];
            }

            listKeys.Items.Clear();

            for (int i = 0; i < Alphabet.Count; i++)
            {
                string key = "";

                for (int j = 0; j < KeyLength; j++)
                    key += Keys[i, j];

                listKeys.Items.Add(key);
            }

            listKeys.SelectedIndex = 0;
        }

        /// <summary>
        /// Функция для расшифровки зашифрованного текста
        /// </summary>
        /// <param name="Key">Ключ</param>
        /// <param name="EncryptedText">Зашифрованный текст</param>
        /// <returns>Расшифрованный текст</returns>
        public string Decrypt(string Key, string EncryptedText)
        {
            string DencryptedText = "";

            int j = 0;
            for (int i = 0; i < EncryptedText.Length; i++)
            {
                int res = (Alphabet.IndexOf(EncryptedText[i]) - Alphabet.IndexOf(Key[j]));
                if (res < 0)
                    res += Alphabet.Count;

                DencryptedText += Alphabet[res];

                if (j + 1 == Key.Length)
                    j = 0;
                else
                    j++;
            }

            return DencryptedText;
        }
    }
}