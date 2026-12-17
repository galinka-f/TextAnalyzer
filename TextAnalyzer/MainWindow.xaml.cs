using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows;
using Microsoft.Win32;

namespace TextAnalyzer
{
    public partial class MainWindow : Window
    {
        private string lastReport = string.Empty;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void BtnOpenFile_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog
            {
                Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*",
                Title = "Выберите текстовый документ"
            };

            if (dialog.ShowDialog() == true)
            {
                try
                {
                    InputTextBox.Text = File.ReadAllText(dialog.FileName, Encoding.UTF8);
                    StatusText.Text = $"Загружен файл: {Path.GetFileName(dialog.FileName)}";
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка чтения файла: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void BtnAnalyze_Click(object sender, RoutedEventArgs e)
        {
            string text = InputTextBox.Text;
            if (string.IsNullOrWhiteSpace(text))
            {
                MessageBox.Show("Введите текст или откройте файл для анализа.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var wordMatches = Regex.Matches(text, @"[a-zA-Zа-яА-ЯёЁ]+");
            var words = wordMatches.Cast<Match>().Select(m => m.Value.ToLowerInvariant()).ToList();

            int totalWords = words.Count;
            var uniqueWords = words.Distinct().ToList();
            int uniqueCount = uniqueWords.Count;

            var topLongest = uniqueWords
                .OrderByDescending(w => w.Length)
                .ThenBy(w => w)
                .Take(10)
                .ToList();

            var topFrequent = words
                .GroupBy(w => w)
                .Select(g => new { Word = g.Key, Count = g.Count() })
                .OrderByDescending(x => x.Count)
                .ThenBy(x => x.Word)
                .Take(10)
                .ToList();

            var letterMatches = Regex.Matches(text.ToLowerInvariant(), @"[a-zа-яё]");
            int totalLetters = letterMatches.Count;
            var letterCounts = letterMatches
                .Cast<Match>()
                .GroupBy(m => m.Value[0])
                .ToDictionary(g => g.Key, g => g.Count());

            var sb = new StringBuilder();
            sb.AppendLine("===== СТАТИСТИКА ТЕКСТА =====");
            sb.AppendLine($"Всего слов: {totalWords}");
            sb.AppendLine($"Уникальных слов: {uniqueCount}");
            sb.AppendLine($"Всего букв (RU/EN): {totalLetters}");
            sb.AppendLine();

            sb.AppendLine("10 самых длинных слов:");
            for (int i = 0; i < topLongest.Count; i++)
            {
                sb.AppendLine($"{i + 1}. {topLongest[i]} ({topLongest[i].Length} букв)");
            }
            sb.AppendLine();

            sb.AppendLine("10 самых часто встречающихся слов:");
            for (int i = 0; i < topFrequent.Count; i++)
            {
                sb.AppendLine($"{i + 1}. {topFrequent[i].Word} — {topFrequent[i].Count} раз(а)");
            }
            sb.AppendLine();

            sb.AppendLine("Процентное соотношение букв:");
            if (totalLetters > 0)
            {
                var russianLetters = letterCounts
                    .Where(kv => (kv.Key >= 'а' && kv.Key <= 'я') || kv.Key == 'ё')
                    .OrderBy(kv => kv.Key)
                    .ToList();

                if (russianLetters.Count > 0)
                {
                    sb.AppendLine("— Русский алфавит:");
                    foreach (var kv in russianLetters)
                    {
                        double percent = kv.Value * 100.0 / totalLetters;
                        sb.AppendLine($"  {kv.Key} – {percent:0.##}% ({kv.Value})");
                    }
                }

                var englishLetters = letterCounts
                    .Where(kv => kv.Key >= 'a' && kv.Key <= 'z')
                    .OrderBy(kv => kv.Key)
                    .ToList();

                if (englishLetters.Count > 0)
                {
                    sb.AppendLine("— Английский алфавит:");
                    foreach (var kv in englishLetters)
                    {
                        double percent = kv.Value * 100.0 / totalLetters;
                        sb.AppendLine($"  {kv.Key} – {percent:0.##}% ({kv.Value})");
                    }
                }
            }
            else
            {
                sb.AppendLine("Буквы русского или английского алфавитов не найдены.");
            }

            lastReport = sb.ToString();
            ResultTextBox.Text = lastReport;
            StatusText.Text = $"Анализ завершён: найдено {totalWords} слов, {uniqueCount} уникальных";
        }

        private void BtnSaveStats_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(lastReport))
            {
                MessageBox.Show("Сначала выполните анализ текста.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var dialog = new SaveFileDialog
            {
                Filter = "Текстовый файл (*.txt)|*.txt",
                FileName = "statistics.txt",
                Title = "Сохранить статистику"
            };

            if (dialog.ShowDialog() == true)
            {
                try
                {
                    File.WriteAllText(dialog.FileName, lastReport, Encoding.UTF8);
                    StatusText.Text = $"Статистика сохранена: {Path.GetFileName(dialog.FileName)}";
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка сохранения файла: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void BtnClear_Click(object sender, RoutedEventArgs e)
        {
            InputTextBox.Clear();
            ResultTextBox.Clear();
            lastReport = string.Empty;
            StatusText.Text = "Очищено";
        }
    }
}