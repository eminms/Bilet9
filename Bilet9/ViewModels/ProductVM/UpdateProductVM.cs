using System.ComponentModel.DataAnnotations;

namespace Bilet9.ViewModels.ProductVM
{
    public class UpdateProductVM
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Name is required")]
        [MinLength(4, ErrorMessage = "Min length must be 4 characters"),
        MaxLength(15, ErrorMessage = "Max length must be 50 characters")]
        public string Name { get; set; }



        [Required(ErrorMessage = "Image is required")]
        public IFormFile File { get; set; }


        [Required(ErrorMessage = "Category is required")]
        public int CategoryId { get; set; }
    }
}
