public class Customer
{
    public int Id {get ; set;}
    public required string CustomerName {get ; set;}
    public required string Email {get ; set;}
    public required string PhoneNumber {get ; set;}
    public DateTime CreatedAt {get ;}= DateTime.UtcNow;
    public DateTime? MembershipSince {get ;}
    public required string Address {get ; set;}

}