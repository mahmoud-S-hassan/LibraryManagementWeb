using System.ComponentModel.DataAnnotations;

namespace LibraryManagementWeb.Models
{
    public class Member
    {
        [Key]
        public int MemberId { get; set; }

        [Required(ErrorMessage = "Name is required")]
        [StringLength(100, ErrorMessage = "Name cannot exceed 100 characters")]
        public string Name { get; set; }

        [EmailAddress(ErrorMessage = "Invalid email address")]
        [StringLength(100, ErrorMessage = "Email cannot exceed 100 characters")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Membership expiry date is required")]
        [DataType(DataType.Date)]
        public DateTime MembershipExpiry { get; set; }

        // Navigation properties
        public ICollection<LoanRecord> LoanRecords { get; set; } = new List<LoanRecord>();

        public bool IsMembershipValid() => DateTime.Now <= MembershipExpiry;

        public int DaysUntilExpiry => Math.Max(0, (int)(MembershipExpiry - DateTime.Now).TotalDays);

        public void UpdateContactInfo(string name, string email)
        {
            if (!string.IsNullOrWhiteSpace(name)) Name = name;
            if (!string.IsNullOrWhiteSpace(email)) Email = email;
        }
    }
}

