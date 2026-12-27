namespace DonutPos.Application.DTOs;

public class CreateProductDto
{
    public string ItemName { get; set; } = "";

    public string? SinName { get; set; }

    public decimal BuyPrice { get; set; }

    public decimal SellPrice { get; set; }

    public decimal Qty { get; set; }

    public string CreatedBy { get; set; } = "";

    public string CategoryId { get; set; } = "";

    public string? Barcode { get; set; }

    public bool IsWeighted { get; set; }
}