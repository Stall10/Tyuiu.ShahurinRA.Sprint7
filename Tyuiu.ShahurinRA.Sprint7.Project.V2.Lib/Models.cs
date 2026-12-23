namespace Tyuiu.ShahurinRA.Sprint7.Project.V2.Lib;

public sealed class Owner { public int Id { get; set; } public string FullName { get; set; } = ""; public string Address { get; set; } = ""; public string Phone { get; set; } = ""; public decimal Capital { get; set; } }
public sealed class Store { public int Id { get; set; } public string Name { get; set; } = ""; public string Address { get; set; } = ""; public string Phone { get; set; } = ""; public int OwnerId { get; set; } }
public sealed class Supplier { public int Id { get; set; } public string Name { get; set; } = ""; public string Address { get; set; } = ""; public string Phone { get; set; } = ""; }
public sealed class Delivery { public int Id { get; set; } public int SupplierId { get; set; } public int StoreId { get; set; } public decimal Cost { get; set; } public DateTime Date { get; set; } = DateTime.Today; public string Description { get; set; } = ""; }
public sealed class RetailDataSet { public List<Owner> Owners { get; set; } = []; public List<Store> Stores { get; set; } = []; public List<Supplier> Suppliers { get; set; } = []; public List<Delivery> Deliveries { get; set; } = []; }
public sealed record NumericStatistics(int Count, decimal Sum, decimal Average, decimal Min, decimal Max);

public static class RetailStatistics
{
    public static NumericStatistics Calculate(IEnumerable<decimal> values)
    {
        var data = values.ToArray();
        return data.Length == 0 ? new(0, 0, 0, 0, 0) : new(data.Length, data.Sum(), data.Average(), data.Min(), data.Max());
    }
}
