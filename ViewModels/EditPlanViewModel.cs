using System.ComponentModel.DataAnnotations;

namespace MVC002.ViewModels
{
    public class EditPlanViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        [Required(ErrorMessage = "Description is requrired")]
        [StringLength(200,ErrorMessage ="Descriptin lengnth must be less than 200")]
        public string Description { get; set; }
        [Required(ErrorMessage = "Duration Days are requrired")]
        [Range(1,365,ErrorMessage ="Duration Must Be Between 1 and 365")]
        public int DurationDays { get; set; }
        [Required(ErrorMessage = "Price are requrired")]
        [Range(0.01,10000,ErrorMessage ="Price must be grater than 0")]
        public decimal Price {  get; set; }
    }
}
