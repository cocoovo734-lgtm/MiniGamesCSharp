using System;

namespace Quiz;

internal class Program
{
    private static void Main()
    {
        // Параллельные массивы: элементы с одинаковым индексом относятся к одному вопросу.
        string[] questions =
        {
            "Какой язык программирования мы изучаем?",
            "Сколько бит в одном байте?",
            "Столица Франции?",
            "Как называется главный метод в C#-программе?",
            "Что выведет Console.WriteLine(2 + 2)?"
        };

        string[,] options =
        {
            { "1) Python", "2) C#", "3) Java", "4) C++" },
            { "1) 4", "2) 8", "3) 16", "4) 32" },
            { "1) Берлин", "2) Рим", "3) Париж", "4) Мадрид" },
            { "1) Start", "2) Begin", "3) Main", "4) Run" },
            { "1) 4", "2) 22", "3) Ошибку", "4) 44" }
        };

        // Номера правильных вариантов (от 1 до 4).
        int[] correct = { 2, 2, 3, 3, 1 };

        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("================================");
        Console.WriteLine("        ВИКТОРИНА C#");
        Console.WriteLine("================================");
        Console.WriteLine("Добро пожаловать!");
        Console.WriteLine("Правила: прочитайте вопрос и введите номер ответа от 1 до 4.");
        Console.WriteLine("За каждый правильный ответ начисляется 1 балл.");
        Console.WriteLine();
        Console.Write("Нажмите Enter, чтобы начать...");
        Console.ReadLine();

        int score = 0;
        int questionCount = questions.Length;

        for (int i = 0; i < questionCount; i++)
        {
            ClearScreenSafely();
            Console.WriteLine("================================");
            Console.WriteLine($"             ВИКТОРИНА");
            Console.WriteLine($"          Вопрос {i + 1} из {questionCount}");
            Console.WriteLine("================================");
            Console.WriteLine();
            Console.WriteLine(questions[i]);

            for (int j = 0; j < 4; j++)
            {
                Console.WriteLine(options[i, j]);
            }

            int answer;
            string? input;

            // Повторяем ввод, пока пользователь не введёт число от 1 до 4.
            do
            {
                Console.Write("Ваш ответ (1-4): ");
                input = Console.ReadLine();

                if (int.TryParse(input, out answer) && answer >= 1 && answer <= 4)
                {
                    break;
                }

                Console.WriteLine("Ошибка: введите только цифру от 1 до 4.");
            }
            while (true);

            if (answer == correct[i])
            {
                score++;
                Console.WriteLine("\nВерно!");
            }
            else
            {
                Console.WriteLine($"\nНеверно. Правильный ответ: {options[i, correct[i] - 1]}");
            }

            Console.WriteLine("\nНажмите Enter, чтобы перейти дальше...");
            Console.ReadLine();
        }

        ClearScreenSafely();

        double percentage = (double)score / questionCount * 100;
        string title = GetTitle(percentage);

        Console.WriteLine("================================");
        Console.WriteLine("          ИТОГ ВИКТОРИНЫ");
        Console.WriteLine("================================");
        Console.WriteLine($"Правильных ответов: {score} из {questionCount}");
        Console.WriteLine($"Результат: {percentage:F0}%");
        Console.WriteLine($"Ваш титул: {title}");
        Console.WriteLine("================================");
        Console.WriteLine("Спасибо за игру!");
    }

    private static string GetTitle(double percentage)
    {
        if (percentage < 40)
        {
            return "Новичок";
        }

        if (percentage < 70)
        {
            return "Знаток";
        }

        if (percentage < 90)
        {
            return "Мастер";
        }

        return "Гений";
    }

    private static void ClearScreenSafely()
    {
        // Console.Clear может быть недоступен в некоторых терминалах и при перенаправленном вводе.
        try
        {
            Console.Clear();
        }
        catch (IOException)
        {
            Console.WriteLine();
            Console.WriteLine("--------------------------------");
        }
        catch (InvalidOperationException)
        {
            Console.WriteLine();
            Console.WriteLine("--------------------------------");
        }
    }
}
