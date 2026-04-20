public class Customer
{
    public int Id {get ; set;}
    public required string CustomerName {get ; set;}
    public required string Email {get ; set;}
    public required string PhoneNumber {get ; set;}
    public DateTime CreatedAt {get ; init;}= DateTime.UtcNow;
    public DateTime? MembershipSince {get ; private set;}
    public required string Address {get ; set;}

}