using System.Globalization;
using System.Text;

namespace Tyuiu.ShahurinRA.Sprint7.Project.V2.Lib;

public sealed class RetailCsvRepository(string directory)
{
    public string DirectoryPath { get; } = directory;
    private static readonly CultureInfo Culture = CultureInfo.InvariantCulture;
    public RetailDataSet LoadAll() => new()
    {
        Owners = Read("Owners.csv", r => new Owner { Id = I(r,0), FullName = r[1], Address = r[2], Phone = r[3], Capital = D(r,4) }),
        Stores = Read("Stores.csv", r => new Store { Id = I(r,0), Name = r[1], Address = r[2], Phone = r[3], OwnerId = I(r,4) }),
        Suppliers = Read("Suppliers.csv", r => new Supplier { Id = I(r,0), Name = r[1], Address = r[2], Phone = r[3] }),
        Deliveries = Read("Deliveries.csv", r => new Delivery { Id = I(r,0), SupplierId = I(r,1), StoreId = I(r,2), Cost = D(r,3), Date = DateTime.ParseExact(r[4], "yyyy-MM-dd", Culture), Description = r[5] })
    };
    public void SaveAll(RetailDataSet data)
    {
        System.IO.Directory.CreateDirectory(DirectoryPath);
        Write("Owners.csv", ["Id;FullName;Address;Phone;Capital"], data.Owners.Select(x => new[] { x.Id.ToString(Culture), x.FullName, x.Address, x.Phone, x.Capital.ToString(Culture) }));
        Write("Stores.csv", ["Id;Name;Address;Phone;OwnerId"], data.Stores.Select(x => new[] { x.Id.ToString(Culture), x.Name, x.Address, x.Phone, x.OwnerId.ToString(Culture) }));
        Write("Suppliers.csv", ["Id;Name;Address;Phone"], data.Suppliers.Select(x => new[] { x.Id.ToString(Culture), x.Name, x.Address, x.Phone }));
        Write("Deliveries.csv", ["Id;SupplierId;StoreId;Cost;Date;Description"], data.Deliveries.Select(x => new[] { x.Id.ToString(Culture), x.SupplierId.ToString(Culture), x.StoreId.ToString(Culture), x.Cost.ToString(Culture), x.Date.ToString("yyyy-MM-dd", Culture), x.Description }));
    }
    private List<T> Read<T>(string file, Func<string[],T> make)
    {
        var path = Path.Combine(DirectoryPath, file);
        if (!File.Exists(path)) return [];
        return File.ReadLines(path, Encoding.UTF8).Skip(1).Where(x => x.Length > 0).Select(Parse).Select(make).ToList();
    }
    private void Write(string file, string[] header, IEnumerable<string[]> rows)
    {
        var lines = new List<string> { string.Join(';', header) };
        lines.AddRange(rows.Select(row => string.Join(';', row.Select(Escape))));
        File.WriteAllLines(Path.Combine(DirectoryPath, file), lines, new UTF8Encoding(true));
    }
    private static string Escape(string value) => value.Contains(';') || value.Contains('"') || value.Contains('\n') || value.Contains('\r') ? "\"" + value.Replace("\"", "\"\"") + "\"" : value;
    private static string[] Parse(string line)
    {
        var fields = new List<string>(); var current = new StringBuilder(); var quoted = false;
        for (var i = 0; i < line.Length; i++)
        {
            var c = line[i];
            if (quoted && c == '"' && i + 1 < line.Length && line[i + 1] == '"') { current.Append('"'); i++; }
            else if (c == '"') quoted = !quoted;
            else if (c == ';' && !quoted) { fields.Add(current.ToString()); current.Clear(); }
            else current.Append(c);
        }
        fields.Add(current.ToString()); return fields.ToArray();
    }
    private static int I(string[] row, int i) => int.Parse(row[i], Culture);
    private static decimal D(string[] row, int i) => decimal.Parse(row[i], Culture);
}

public static class RetailValidation
{
    public static IReadOnlyList<string> Validate(RetailDataSet d)
    {
        var errors = new List<string>();
        Unique(d.Owners.Select(x => x.Id), "владельцев", errors); Unique(d.Stores.Select(x => x.Id), "магазинов", errors); Unique(d.Suppliers.Select(x => x.Id), "поставщиков", errors); Unique(d.Deliveries.Select(x => x.Id), "поставок", errors);
        if (d.Owners.Any(x => x.Id <= 0 || x.Capital < 0 || string.IsNullOrWhiteSpace(x.FullName))) errors.Add("Проверьте ID, ФИО и капитал владельцев.");
        if (d.Stores.Any(x => x.Id <= 0 || string.IsNullOrWhiteSpace(x.Name) || !d.Owners.Any(o => o.Id == x.OwnerId))) errors.Add("У магазинов должны быть уникальные положительные ID, название и существующий владелец.");
        if (d.Suppliers.Any(x => x.Id <= 0 || string.IsNullOrWhiteSpace(x.Name))) errors.Add("Проверьте ID и название поставщиков.");
        if (d.Deliveries.Any(x => x.Id <= 0 || x.Cost < 0 || !d.Stores.Any(s => s.Id == x.StoreId) || !d.Suppliers.Any(s => s.Id == x.SupplierId))) errors.Add("У поставок должны быть корректные ID, сумма и ссылки на магазин/поставщика.");
        return errors;
    }
    private static void Unique(IEnumerable<int> ids, string entity, List<string> errors) { if (ids.Distinct().Count() != ids.Count()) errors.Add($"ID {entity} должны быть уникальны."); }
}
