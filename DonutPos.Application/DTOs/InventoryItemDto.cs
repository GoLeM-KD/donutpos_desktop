namespace DonutPos.Application.DTOs;

public class InventoryItemDto
{
    public string ItemID { get; set; } = "";
    public string FakeItemID { get; set; } = "";

    public string ItemName { get; set; } = "";
    public string? SinName { get; set; }

    public decimal BuyPrice { get; set; }
    public decimal SellPrice { get; set; }
    public decimal Qty { get; set; }

    public string Barcode { get; set; } = "";
    public bool ActiveStatus { get; set; }

    public string Category { get; set; } = "";
}