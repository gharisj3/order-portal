namespace OrderPortal.Api.Entities;

public class Customer
{
    public int Id { get; set; }
    public required string CompanyName { get; set; }
    public required string BuyerName { get; set; }
}
