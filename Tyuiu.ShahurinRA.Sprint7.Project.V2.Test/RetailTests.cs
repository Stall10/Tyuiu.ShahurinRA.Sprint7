using Tyuiu.ShahurinRA.Sprint7.Project.V2.Lib;

namespace Tyuiu.ShahurinRA.Sprint7.Project.V2.Test;

internal static class RetailTests
{
    private static int passed;
    private static void Check(bool success, string name)
    {
        if (!success) throw new InvalidOperationException("Проверка не пройдена: " + name);
        passed++; Console.WriteLine("ПРОЙДЕНО: " + name);
    }
    public static void Main()
    {
        var stats = RetailStatistics.Calculate([10m, 20m, 30m]);
        Check(stats.Count == 3 && stats.Sum == 60m && stats.Average == 20m && stats.Min == 10m && stats.Max == 30m, "Статистика: count/sum/avg/min/max");
        var folder = Path.Combine(Path.GetTempPath(), "Sprint7Test_" + Guid.NewGuid().ToString("N"));
        try
        {
            var repo = new RetailCsvRepository(folder);
            var data = new RetailDataSet { Owners = [new Owner { Id = 1, FullName = "Иванов; Пётр", Address = "ул. \"Мира\"", Phone = "+7", Capital = 100m }] };
            repo.SaveAll(data);
            var loaded = repo.LoadAll();
            Check(data.Owners[0].FullName == loaded.Owners[0].FullName && data.Owners[0].Address == loaded.Owners[0].Address, "CSV: кавычки и разделитель внутри поля");
        }
        finally { if (Directory.Exists(folder)) Directory.Delete(folder, true); }
        var errors = RetailValidation.Validate(new RetailDataSet { Deliveries = [new Delivery { Id = 1, StoreId = 8, SupplierId = 9, Cost = 1 }] });
        Check(errors.Count > 0, "Проверка ссылок поставки на магазин и поставщика");
        Console.WriteLine($"Все проверки завершились успешно: {passed}.");
    }
}
