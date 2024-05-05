using System.Collections.Generic;
using System.Data;

namespace Vigener_Codes
{
    /// <summary>
    /// Класс для функций общего характера
    /// </summary>
    public class OtherFunctions
    {
        List<char> alphabet = new List<char>();

        /// <summary>
        /// Метод для возврата списка алфавита
        /// </summary>
        public List<char> Alphabet => alphabet;

        /// <summary>
        /// Функция для создания алфавита
        /// </summary>
        /// <param name="Symbol">Указывает, добавлять пробел в алфавит или нет</param>
        /// <param name="Letter">Указывает, добавлять букву "ё" в алфавит или нет</param>
        public void CreatingAlphabet(bool Symbol, bool Letter)
        {
            for (int i = 1072; i < 1104; i++)
                alphabet.Add((char)i);

            if (Symbol)
                alphabet.Add('_'); //Обозначение пробела

            if (Letter)
                alphabet.Insert(7, 'ё');
        }

        /// <summary>
        /// Поиск различных повторений в зашифрованом тексте
        /// </summary>
        /// <param name="EncryptedText">Зашифрованный текст</param>
        /// <param name="MinLength">Минимальная длина повторяющегося слова</param>
        /// <param name="repeats">Повторения</param>
        public void SearchRepeat(string EncryptedText, int MinLength, Dictionary<string, int> repeats)
        {
            for (int i = 0; i < EncryptedText.Length - MinLength; i++)
            {
                string searchWord = EncryptedText.Substring(i, MinLength);
                if (repeats.ContainsKey(searchWord))
                    continue;
                else
                    repeats.Add(searchWord, 1);

                for (int j = i + 1; j < EncryptedText.Length - MinLength; j++)
                {
                    if (searchWord.Equals(EncryptedText.Substring(j, MinLength)))
                        repeats[searchWord]++;
                }
            }
        }

        /// <summary>
        /// Функция для заполнения таблицы из двумерной матрицы
        /// </summary>
        /// <param name="Table">Двумерная матрица</param>
        /// <param name="KeyLength">Длина ключа</param>
        /// <param name="NumberLines">Количество строк</param>
        /// <returns>Возвращает данные для таблицы</returns>
        public DataView FillingCipherTable(char[,] Table, int KeyLength, int NumberLines)
        {
            DataTable dataTable = new DataTable();
            for (int i = 0; i < KeyLength; i++) //Создаём столбцы
                dataTable.Columns.Add($"{i + 1} Стобец");

            DataRow dataRow;
            for (int i = 0; i < NumberLines; i++)
            {
                dataRow = dataTable.NewRow();
                for (int j = 0; j < KeyLength; j++)
                    dataRow[j] = Table[i, j];
                dataTable.Rows.Add(dataRow);
            }
            return dataTable.DefaultView;
        }

        /// <summary>
        /// Инициализация таблицы с частотой
        /// </summary>
        /// <param name="NumberColumns">Количество столбцов в таблице</param>
        /// <returns>Возвращает данные таблицы</returns>
        public DataTable InitializingTableFrequency(int NumberColumns)
        {
            DataTable dataTable = new DataTable();

            for (int i = 0; i < NumberColumns + 1; i++)
            {
                if (i == 0)
                {
                    dataTable.Columns.Add("Алфавит");
                    DataRow dataRow;
                    foreach(char letter in alphabet)
                    {
                        dataRow = dataTable.NewRow();
                        dataRow[0] = letter;
                        dataTable.Rows.Add(dataRow);
                    }
                }
                else
                { dataTable.Columns.Add($"{i} Стобец"); }
            }
            return dataTable;
        }

        /// <summary>
        /// Заполняет список частот алфавитом
        /// </summary>
        /// <returns>Возвращает заполненый список</returns>
        public Dictionary<char, int> FillingListFrequencies()
        {
            Dictionary<char, int> dictionary = new Dictionary<char, int>();

            foreach (char letter in alphabet)
                dictionary.Add(letter, 0);

            return dictionary;
        }

        /// <summary>
        /// Заполнение таблицы частот
        /// </summary>
        /// <param name="KeyLength">Длина ключа</param>
        /// <param name="ListFrequencies">Список частот</param>
        /// <returns>Возвращает данные таблицы</returns>
        public DataTable FillingFrequencyTable(int KeyLength, List<Dictionary<char, int>> ListFrequencies)
        {
            //Инициализируем таблицу частот алфавитом и столбцами
            DataTable dataTable = InitializingTableFrequency(KeyLength);
            for (int i = 0; i < alphabet.Count; i++)
            {
                DataRow dataRow = dataTable.Rows[i];
                for (int j=0; j<KeyLength; j++)
                {
                    Dictionary<char, int> dictionary = ListFrequencies[j];
                    dataRow.BeginEdit();
                    dataRow[j + 1] = dictionary[alphabet[i]];
                    dataRow.EndEdit();
                }
            }

            return dataTable;
        }

        /// <summary>
        /// Функция для выборки значений из столбцов
        /// </summary>
        /// <param name="collumn">Частоты столбца</param>
        /// <returns>Список значений</returns>
        public List<int> SampleValues(Dictionary<char, int> collumn)
        {
            List<int> list = new List<int>();
            foreach (var value in collumn)
                list.Add(value.Value);

            return list;
        }
    }
}