using System.ComponentModel.DataAnnotations;

namespace MovieApplication.Models
{
    public class MembershipType
    {

        public MembershipType() {
            Customers = new HashSet<Customer>();
        }

        public int Id { get; set; }
        [Display(Name = "Membership Name")]
        public string Name{ get; set; }
        public float SignUpFee { get; set; }
        public int DurationInMonth { get; set; }

        [Range(0, 100, ErrorMessage = "DiscountRate must be between 0 and 100")]
        public float DiscountRate  { get; set; }

        public ICollection<Customer> Customers { get; set; }

        
    }
}
