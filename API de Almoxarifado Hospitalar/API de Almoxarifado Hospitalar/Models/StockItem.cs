namespace HospitalWarehouse.Api.Models;

public class StockItem
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Description { get; set; } = string.Empty;
    public int Quantity { get; set; }
}