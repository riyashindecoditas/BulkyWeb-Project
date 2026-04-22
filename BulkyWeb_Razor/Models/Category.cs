using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace BulkyWeb_Razor.Models
{
    public class Category
    {

        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(30)]  //Vallidations
        [DisplayName("Category Name")]
        public string Name { get; set; }
        [DisplayName("Display Order")]
        [Range(1, 100, ErrorMessage = "Display order between 1-100")]  //Validations

        public int DisplayOrder { get; set; }
    }
}
