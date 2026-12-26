namespace CourierManagement.Models
{
    public record Customer(
        string CustomerId,
        string CustomerName,
        string Email,
        string PhoneNumber,
        string Address
    );
}
