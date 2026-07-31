using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace BugLogAnalyzer
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("=== АНАЛИЗАТОР ЛОГОВ ДЛЯ QA ===\n");

            string logPath = "logs.txt";
            if (!File.Exists(logPath))
            {
                Console.WriteLine(" Файл logs.txt не найден. Создаю пример логов...");
                CreateExampleLog(logPath);
            }

            var analyzer = new LogAnalyzer();
            analyzer.LoadLogs(logPath);

            analyzer.PrintStats();

            Console.WriteLine("\nНажми любую клавишу для выхода...");
            Console.ReadKey();
        }

        static void CreateExampleLog(string path)
        {
            var lines = new List<string>
            {
                "2025-07-30 10:12:34 INFO  Пользователь авторизовался",
                "2025-07-30 10:13:22 ERROR Не удалось подключиться к БД (таймаут)",
                "2025-07-30 10:14:10 WARN  Запрос к API вернул 404",
                "2025-07-30 10:15:01 ERROR Исключение NullReferenceException в модуле оплаты",
                "2025-07-30 10:16:45 INFO  Пользователь вышел",
                "2025-07-30 10:17:30 ERROR Ошибка валидации: поле Email не заполнено",
                "2025-07-30 10:18:12 WARN  Медленный ответ от сервера (1500ms)",
                "2025-07-30 10:19:55 ERROR Критическая ошибка: нехватка памяти",
                "2025-07-30 10:20:33 INFO  Пользователь зарегистрировался",
                "2025-07-30 10:21:00 WARN  Подозрительный запрос с IP 192.168.1.100"
            };
            File.WriteAllLines(path, lines);
            Console.WriteLine("✅ Пример логов создан в файле logs.txt\n");
        }
    }

    public class LogAnalyzer
    {
        private List<string> errorLogs = new List<string>();
        private List<string> warnLogs = new List<string>();
        private List<string> infoLogs = new List<string>();
        private int totalLines = 0;

        public void LoadLogs(string path)
        {
            var lines = File.ReadAllLines(path);
            totalLines = lines.Length;

            foreach (var line in lines)
            {
                if (line.Contains("ERROR")) errorLogs.Add(line);
                else if (line.Contains("WARN")) warnLogs.Add(line);
                else if (line.Contains("INFO")) infoLogs.Add(line);
            }
        }

        public void PrintStats()
        {
            Console.WriteLine(" СТАТИСТИКА ПО ЛОГАМ:");
            Console.WriteLine($" Всего записей: {totalLines}");
            Console.WriteLine($" Ошибок (ERROR): {errorLogs.Count}");
            Console.WriteLine($" Предупреждений (WARN): {warnLogs.Count}");
            Console.WriteLine($" Информационных (INFO): {infoLogs.Count}");

            Console.WriteLine("\n ПОСЛЕДНИЕ 3 ОШИБКИ:");
            foreach (var err in errorLogs.TakeLast(3))
            {
                Console.WriteLine($"  - {err}");
            }

            if (errorLogs.Count == 0)
            {
                Console.WriteLine("   Ошибок нет! Отлично!");
            }
        }
    }
}