namespace HospitalWarehouse.Api.Models;

public class AddItemRequest
{
    public string Description { get; set; } = string.Empty;
    public int Quantity { get; set; }
}