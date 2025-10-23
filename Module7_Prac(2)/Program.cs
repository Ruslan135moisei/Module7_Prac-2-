using System;
using System.Collections.Generic;
namespace ReportGeneratorTemplate
{
    abstract class ReportGenerator
    {
        public void GenerateReport()
        {
            Log("Начало генерации отчёта");
            CollectData();
            ProcessData();
            FormatReport();
            if (CustomerWantsSave()) SaveReport();
            if (CustomerWantsSend()) SendReport();
            Log("Генерация отчёта завершена");
        }
        protected virtual void Log(string message) => ReportLogger.Log(message);
        protected abstract void CollectData();
        protected abstract void ProcessData();
        protected abstract void FormatReport();
        protected virtual bool CustomerWantsSave()
        {
            Console.Write("Сохранить отчёт в файл? (да/нет): ");
            var input = Console.ReadLine()?.Trim().ToLower();
            return input == "да" || input == "д";
        }
        protected virtual bool CustomerWantsSend()
        {
            Console.Write("Отправить отчёт по e-mail? (да/нет): ");
            var input = Console.ReadLine()?.Trim().ToLower();
            return input == "да" || input == "д";
        }
        protected virtual void SaveReport() => Log("Сохранение отчёта (стандартный режим) — фиктивно");
        protected virtual void SendReport() => Log("Отправка отчёта по e-mail — фиктивно");
    }
    class PdfReport : ReportGenerator
    {
        protected override void CollectData() { Log("PDF: Сбор данных"); Console.WriteLine("PDF: данные собраны"); }
        protected override void ProcessData() { Log("PDF: Обработка данных"); Console.WriteLine("PDF: данные обработаны"); }
        protected override void FormatReport() { Log("PDF: Форматирование в PDF"); Console.WriteLine("PDF: отчёт отформатирован"); }
        protected override void SaveReport() { Log("PDF: Сохраняем в .pdf"); Console.WriteLine("PDF: отчёт сохранён как report.pdf"); }
    }
    class ExcelReport : ReportGenerator
    {
        protected override void CollectData() { Log("Excel: Сбор данных"); Console.WriteLine("Excel: данные собраны"); }
        protected override void ProcessData() { Log("Excel: Обработка и сводные таблицы"); Console.WriteLine("Excel: данные обработаны, создана сводная таблица"); }
        protected override void FormatReport() { Log("Excel: Форматирование ячеек"); Console.WriteLine("Excel: таблица отформатирована"); }
        protected override void SaveReport() { Log("Excel: Сохраняем в .xlsx"); Console.WriteLine("Excel: отчёт сохранён как report.xlsx"); }
    }
    class HtmlReport : ReportGenerator
    {
        protected override void CollectData() { Log("HTML: Сбор данных"); Console.WriteLine("HTML: данные собраны"); }
        protected override void ProcessData() { Log("HTML: Преобразование в HTML структуру"); Console.WriteLine("HTML: данные преобразованы"); }
        protected override void FormatReport() { Log("HTML: Форматирование HTML"); Console.WriteLine("HTML: страница с отчётом готова"); }
        protected override void SaveReport() { Log("HTML: Сохраняем .html"); Console.WriteLine("HTML: отчёт сохранён как report.html"); }
    }
    static class ReportLogger
    {
        private static readonly List<string> log = new();
        public static void Log(string msg) => log.Add($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {msg}");
        public static void Show() { Console.WriteLine("=== Журнал генерации отчётов ==="); if (log.Count == 0) Console.WriteLine("(пусто)"); else foreach (var l in log) Console.WriteLine(l); }
    }
    class Program
    {
        static void Main()
        {
            Console.WriteLine("=== Демонстрация шаблонного метода: отчёты ===");
            Console.WriteLine("\nPDF-отчёт:");
            var pdf = new PdfReport();
            pdf.GenerateReport();
            Console.WriteLine("\nExcel-отчёт:");
            var excel = new ExcelReport();
            excel.GenerateReport();
            Console.WriteLine("\nHTML-отчёт:");
            var html = new HtmlReport();
            html.GenerateReport();
            Console.WriteLine("\nПоказать журнал:");
            ReportLogger.Show();
        }
    }
}