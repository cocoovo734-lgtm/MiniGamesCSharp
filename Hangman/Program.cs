using System;
using System.Collections.Generic;
using System.Linq;

namespace Hangman;

internal class Program
{
    private static readonly string[] Words =
    {
        "КОМПЬЮТЕР",
        "ПРОГРАММА",
        "АЛГОРИТМ",
        "МОНИТОР",
        "КЛАВИАТУРА",
        "ИНТЕРНЕТ",
        "ПЕРЕМЕННАЯ",
        "МАССИВ"
    };

    private static readonly string[] HangmanStages =
    {
        @"
          +---+
          |   |
              |
              |
              |
        =========",
        @"
          +---+
          |   |
          O   |
              |
              |
        =========",
        @"
          +---+
          |   |
          O   |
          |   |
              |
        =========",
        @"
          +---+
          |   |
          O   |
         /|   |
              |
        =========",
        @"
          +---+
          |   |
          O   |
         /|\  |
              |
        =========",
        @"
          +---+
          |   |
          O   |
         /|\  |
         /    |
        =========",
        @"
          +---+
          |   |
          O   |
         /|\  |
         / \  |
        ========="
    };

    private static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Random random = new();
        bool playAgain;

        do
        {
            PlayRound(random);
            playAgain = AskToPlayAgain();
        }
        while (playAgain);

        Console.WriteLine("Спасибо за игру!");
    }

    private static void PlayRound(Random random)
    {
        string secretWord = Words[random.Next(Words.Length)];
        HashSet<char> guessedLetters = new();
        int mistakes = 0;
        const int maxMistakes = 6;

        Console.Clear();
        Console.WriteLine("================================");
        Console.WriteLine("           ВИСЕЛИЦА");
        Console.WriteLine("================================");
        Console.WriteLine("Угадайте загаданное слово по буквам.");
        Console.WriteLine($"Количество допустимых ошибок: {maxMistakes}.");
        Console.WriteLine("Вводите по одной русской букве за ход.");
        Console.WriteLine("Нажмите Enter, чтобы начать.");
        Console.ReadLine();

        while (mistakes < maxMistakes && !IsWordGuessed(secretWord, guessedLetters))
        {
            Console.Clear();
            Console.WriteLine(HangmanStages[mistakes]);
            Console.WriteLine("Слово: " + GetMaskedWord(secretWord, guessedLetters));
            Console.WriteLine($"Ошибки: {mistakes} из {maxMistakes}");
            Console.WriteLine("Использованные буквы: " + GetUsedLetters(guessedLetters));
            Console.WriteLine();

            char letter = ReadLetter(guessedLetters);
            guessedLetters.Add(letter);

            if (secretWord.Contains(letter))
            {
                Console.WriteLine("Есть такая буква!");
            }
            else
            {
                mistakes++;
                Console.WriteLine("Такой буквы нет.");
            }

            Console.WriteLine("Нажмите Enter, чтобы продолжить...");
            Console.ReadLine();
        }

        Console.Clear();
        Console.WriteLine(HangmanStages[mistakes]);
        Console.WriteLine("Слово: " + GetMaskedWord(secretWord, guessedLetters));
        Console.WriteLine();

        if (IsWordGuessed(secretWord, guessedLetters))
        {
            Console.WriteLine("Поздравляем! Вы угадали слово!");
        }
        else
        {
            Console.WriteLine("Попытки закончились. Вы проиграли.");
            Console.WriteLine($"Загаданное слово: {secretWord}");
        }
    }

    private static char ReadLetter(HashSet<char> guessedLetters)
    {
        while (true)
        {
            Console.Write("Введите букву: ");
            string? input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input))
            {
                Console.WriteLine("Вы ничего не ввели. Попробуйте ещё раз.");
                continue;
            }

            string normalized = input.Trim().ToUpperInvariant();
            if (normalized.Length != 1 || !char.IsLetter(normalized[0]))
            {
                Console.WriteLine("Нужно ввести одну букву. Попробуйте ещё раз.");
                continue;
            }

            char letter = normalized[0];
            if (guessedLetters.Contains(letter))
            {
                Console.WriteLine("Вы уже называли эту букву. Выберите другую.");
                continue;
            }

            return letter;
        }
    }

    private static bool IsWordGuessed(string word, HashSet<char> guessedLetters)
    {
        foreach (char letter in word)
        {
            if (!guessedLetters.Contains(letter))
            {
                return false;
            }
        }

        return true;
    }

    private static string GetMaskedWord(string word, HashSet<char> guessedLetters)
    {
        char[] result = new char[word.Length];

        for (int i = 0; i < word.Length; i++)
        {
            result[i] = guessedLetters.Contains(word[i]) ? word[i] : '_';
        }

        return string.Join(" ", result);
    }

    private static string GetUsedLetters(HashSet<char> guessedLetters)
    {
        if (guessedLetters.Count == 0)
        {
            return "пока нет";
        }

        return string.Join(", ", guessedLetters.OrderBy(letter => letter));
    }

    private static bool AskToPlayAgain()
    {
        while (true)
        {
            Console.Write("\nСыграть ещё раз? (д/н): ");
            string? answer = Console.ReadLine()?.Trim().ToLowerInvariant();

            if (answer == "д" || answer == "да")
            {
                return true;
            }

            if (answer == "н" || answer == "нет")
            {
                return false;
            }

            Console.WriteLine("Введите «д» для продолжения или «н» для выхода.");
        }
    }
}
