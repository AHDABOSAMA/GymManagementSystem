using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManegementBLL.ViewModels.PlanViewModels
{
    internal class UpdatePlanViewModel
    {
        [Required (ErrorMessage ="Plan Name Is Required")]
        [StringLength(50, ErrorMessage = "Plan Name Must Be Less Than 51 Char")]
        public string PlanName { get; set; } = null!;
        [Required(ErrorMessage = "Description Is Required")]
        [StringLength(200,MinimumLength =5, ErrorMessage = "Description Must Be Between 5 And 200 Char")]
        public string Description { get; set; } = null!;
        [Required(ErrorMessage = "Price Is Required")]
        [Range(0.1, 10000, ErrorMessage = "Price Must Be Between 0.1 And 10000")]
        public decimal Price { get; set; }
        [Required(ErrorMessage = "Duration Is Required")]
        [Range(1, 365, ErrorMessage = "Duration Must Be Between 1 And 365 Days")]
        public int DurationDays { get; set; }
      
    }
}
