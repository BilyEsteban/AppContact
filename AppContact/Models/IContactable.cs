namespace AppContact.Models
{
    public interface IContactable
    {
        string Adress { get; set; }

        string PhoneNumber { get; set; }

        string GetContactSummary();
    }
}
