namespace AppContact.Models
{
    public class Student : PersonBase, IContactable
    {
        public string Adress { get; set; } = string.Empty;

        public string PhoneNumber { get; set; } = string.Empty;

        public override string GetDisplayName()
        {
            return FullName;
        }

        public string GetContactSummary()
        {
            return $"{FullName} - {PhoneNumber}";
        }
    }
}
