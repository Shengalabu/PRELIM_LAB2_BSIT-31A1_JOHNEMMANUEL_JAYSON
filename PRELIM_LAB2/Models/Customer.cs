namespace PRELIM_LAB2.Models
{
    public class Customer
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string MiddleName { get; set; }
        public string Title { get; set; }  // "Mr", "Ms", etc.
        public string Email { get; set; }

        // Read-only FullName property
        public string FullName => $"{FirstName} {LastName}";
    }
}
