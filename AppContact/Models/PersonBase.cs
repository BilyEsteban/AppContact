namespace AppContact.Models
{
    public abstract class PersonBase
    {
        public int Id { get; set; }

        public string Names { get; set; } = string.Empty;

        public string Lastnames { get; set; } = string.Empty;

        public DateTime BirthDate { get; set; }

        public string FullName => $"{Names} {Lastnames}".Trim();

        public virtual int Age => CalculateAge(BirthDate);

        protected int CalculateAge(DateTime birthDate)
        {
            var today = DateTime.Today;
            var age = today.Year - birthDate.Year;

            if (birthDate.Date > today.AddYears(-age))
            {
                age--;
            }

            return age;
        }

        public abstract string GetDisplayName();
    }
}
