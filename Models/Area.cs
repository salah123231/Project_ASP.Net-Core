using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;

namespace Soqia_Application.Models
{
    public class Area
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Name is required")]
        [Display(Name = "Area Name")]
        public string? Name { get; set; }

        public ICollection<Customer>? Customers { get; set; }
        public ICollection<Tank>? Tanks { get; set; }
    }
}
