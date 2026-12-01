namespace OrderPortal.Api.Entities;

public class CustomerPrice
{
    public int CustomerId { get; set; }
    public int ProductId { get; set; }
    public decimal Price { get; set; }
}
