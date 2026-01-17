using System;
using System.Collections.Generic;
using System.IO;

class Program
{
    // Шаг 2: Реализация хеш-функции
    public static byte Hash(string input)
    {
        if (string.IsNullOrEmpty(input))
            return 0;

        byte hash = 17; // Начальное простое число
        foreach (char c in input)
        {
            hash = (byte)((hash * 31) ^ c); // XOR + умножение на простое число
        }
        return hash;
    }

    // Шаг 3: Функция формирования хеш-таблицы
    public static List<string>[] BuildHashTable(string rootFolder)
    {
        // Инициализация хеш-таблицы (массив из 256 списков)
        List<string>[] hashTable = new List<string>[256];
        for (int i = 0; i < 256; i++)
        {
            hashTable[i] = new List<string>();
        }
        // Рекурсивный обход папок
        void ProcessDirectory(string directory)
        {
            try
            {
                // Обработка файлов в текущей папке
                foreach (string file in Directory.GetFiles(directory))
                {
                    string fileName = Path.GetFileName(file);
                    byte hash = Hash(fileName);
                    hashTable[hash].Add(file);
                }

                // Рекурсивная обработка подпапок
                foreach (string subDir in Directory.GetDirectories(directory))
                {
                    ProcessDirectory(subDir);
                }
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine($"Нет доступа к папке: {directory}");
            }
            catch (DirectoryNotFoundException)
            {
                Console.WriteLine($"Папка не найдена: {directory}");
            }
        }

        ProcessDirectory(rootFolder);
        return hashTable;
    }

    // Шаг 4: Основная программа
    static void Main(string[] args)
    {
        Console.WriteLine("Программа индексированного поиска файлов");
        Console.WriteLine("----------------------------------------");

        List<string>[] hashTable = null;
        string folderPath = "";

        while (true)
        {
            Console.WriteLine("\nМеню:");
            Console.WriteLine("1. Индексировать папку");
            Console.WriteLine("2. Найти файл");
            Console.WriteLine("3. Выход");
            Console.Write("Выберите действие: ");

            string choice = Console.ReadLine();

            try
            {
                switch (choice)
                {
                    case "1":
                        Console.Write("Введите путь к папке для индексации: ");
                        folderPath = Console.ReadLine();

                        if (!Directory.Exists(folderPath))
                        {
                            Console.WriteLine("Ошибка: указанная папка не существует.");
                            continue;
                        }

                        Console.WriteLine("Идет индексация файлов...");
                        hashTable = BuildHashTable(folderPath);
                        Console.WriteLine("Индексация завершена.");
                        break;

                    case "2":
                        if (hashTable == null)
                        {
                            Console.WriteLine("Ошибка: сначала выполните индексацию папки.");
                            continue;
                        }

                        Console.Write("Введите имя файла для поиска: ");
                        string fileName = Console.ReadLine();

                        if (string.IsNullOrEmpty(fileName))
                        {
                            Console.WriteLine("Ошибка: имя файла не может быть пустым.");
                            continue;
                        }

                        byte hash = Hash(fileName);
                        var files = hashTable[hash];

                        Console.WriteLine($"\nРезультаты поиска файла '{fileName}' (хеш: {hash}):");
                        if (files.Count == 0)
                        {
                            Console.WriteLine("Файлы не найдены.");
                        }
                        else
                        {
                            bool found = false;
                            foreach (string file in files)
                            {
                                if (Path.GetFileName(file).Equals(fileName, StringComparison.OrdinalIgnoreCase))
                                {
                                    Console.WriteLine(file);
                                    found = true;
                                }
                            }

                            if (!found)
                            {
                                Console.WriteLine("Файлы с точным совпадением имени не найдены (возможно, коллизия хеша).");
                            }
                        }
                        break;

                    case "3":
                        Console.WriteLine("Выход из программы.");
                        return;

                    default:
                        Console.WriteLine("Ошибка: неверный выбор. Попробуйте снова.");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Произошла ошибка: {ex.Message}");
            }
        }
    }
}