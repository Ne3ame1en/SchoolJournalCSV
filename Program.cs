using System;
using System.Collections.Generic;
using System.Linq;
using Services;

class Program
{
    static Dictionary<string, List<int>> journal = new();
    static AuthService authService = new(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "users.csv"));
    static string currentUser = "";

    static void Main()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== ШКОЛЬНЫЙ ЖУРНАЛ ===");
            Console.WriteLine("1. Регистрация");
            Console.WriteLine("2. Вход");
            Console.WriteLine("0. Выход");
            Console.Write("Выбор: ");

            string choice = Console.ReadLine() ?? "";

            switch (choice)
            {
                case "1": Register(); break;
                case "2": Login(); break;
                case "0": return;
                default:
                    Console.WriteLine("Неверный выбор");
                    Console.ReadKey();
                    break;
            }
        }
    }

    static void Register()
    {
        Console.Clear();
        Console.WriteLine("=== РЕГИСТРАЦИЯ ===");
        Console.Write("Email: ");
        string email = Console.ReadLine() ?? "";
        Console.Write("Пароль: ");
        string password = Console.ReadLine() ?? "";

        if (authService.Register(email, password))
        {
            Console.WriteLine("Регистрация успешна!");
            currentUser = email;
            MainMenu();
        }
        else
        {
            Console.WriteLine("Email уже используется");
        }
        Console.ReadKey();
    }

    static void Login()
    {
        Console.Clear();
        Console.WriteLine("=== ВХОД ===");
        Console.Write("Email: ");
        string email = Console.ReadLine() ?? "";
        Console.Write("Пароль: ");
        string password = Console.ReadLine() ?? "";

        if (authService.Login(email, password))
        {
            currentUser = email;
            MainMenu();
        }
        else
        {
            Console.WriteLine("Неверный email или пароль");
            Console.ReadKey();
        }
    }

    static void MainMenu()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine($"=== ШКОЛЬНЫЙ ЖУРНАЛ (пользователь: {currentUser}) ===");
            Console.WriteLine("1. Добавить ученика");
            Console.WriteLine("2. Добавить оценку");
            Console.WriteLine("3. Показать журнал");
            Console.WriteLine("4. Показать статистику");
            Console.WriteLine("0. Выход");
            Console.Write("Выбор: ");

            string choice = Console.ReadLine() ?? "";

            switch (choice)
            {
                case "1": AddStudent(); break;
                case "2": AddGrade(); break;
                case "3": ShowJournal(); break;
                case "4": ShowStatistics(); break;
                case "0": return;
                default:
                    Console.WriteLine("Неверный выбор");
                    Console.ReadKey();
                    break;
            }
        }
    }

    static void AddStudent()
    {
        Console.Write("Имя ученика: ");
        string name = Console.ReadLine() ?? "";

        if (!journal.ContainsKey(name))
        {
            journal[name] = new List<int>();
            Console.WriteLine("Ученик добавлен");
        }
        else
        {
            Console.WriteLine("Ученик уже существует");
        }

        Console.ReadKey();
    }

    static void AddGrade()
    {
        Console.Write("Имя ученика: ");
        string name = Console.ReadLine() ?? "";

        if (!journal.ContainsKey(name))
        {
            Console.WriteLine("Ученик не найден");
            Console.ReadKey();
            return;
        }

        Console.Write("Оценка (1–12): ");
        if (int.TryParse(Console.ReadLine(), out int grade))
        {
            journal[name].Add(grade);
            Console.WriteLine("Оценка добавлена");
        }
        else
        {
            Console.WriteLine("Неверная оценка");
        }
        Console.ReadKey();
    }

    static void ShowJournal()
    {
        Console.Clear();
        if (journal.Count == 0)
        {
            Console.WriteLine("Журнал пуст");
        }
        else
        {
            foreach (var student in journal)
            {
                Console.Write(student.Key + ": ");
                foreach (var grade in student.Value)
                    Console.Write(grade + " ");
                Console.WriteLine();
            }
        }
        Console.ReadKey();
    }

    static void ShowStatistics()
    {
        Console.Clear();
        Console.WriteLine("=== СТАТИСТИКА ОЦЕНОК ===\n");

        if (journal.Count == 0)
        {
            Console.WriteLine("Журнал пуст. Нет данных для статистики.");
            Console.ReadKey();
            return;
        }

        var allGrades = new List<int>();
        foreach (var student in journal)
        {
            allGrades.AddRange(student.Value);
        }

        if (allGrades.Count == 0)
        {
            Console.WriteLine("Нет оценок. Добавьте оценки ученикам.");
            Console.ReadKey();
            return;
        }

        // Общая статистика
        int totalCount = allGrades.Count;
        int minGrade = allGrades.Min();
        int maxGrade = allGrades.Max();
        double sumGrades = allGrades.Sum();
        double averageGrade = allGrades.Average();

        Console.WriteLine($"Общее количество оценок: {totalCount}");
        Console.WriteLine($"Минимальная оценка: {minGrade}");
        Console.WriteLine($"Максимальная оценка: {maxGrade}");
        Console.WriteLine($"Сумма всех оценок: {sumGrades}");
        Console.WriteLine($"Средняя арифметическая: {averageGrade:F2}");

        // Статистика по ученикам
        Console.WriteLine("\n=== СТАТИСТИКА ПО УЧЕНИКАМ ===");
        foreach (var student in journal)
        {
            if (student.Value.Count == 0) continue;

            int count = student.Value.Count;
            int min = student.Value.Min();
            int max = student.Value.Max();
            double sum = student.Value.Sum();
            double avg = student.Value.Average();

            Console.WriteLine($"\n{student.Key}:");
            Console.WriteLine($"  Количество оценок: {count}");
            Console.WriteLine($"  Минимум: {min}, Максимум: {max}");
            Console.WriteLine($"  Сумма: {sum}, Среднее: {avg:F2}");
        }

        Console.ReadKey();
    }
}
