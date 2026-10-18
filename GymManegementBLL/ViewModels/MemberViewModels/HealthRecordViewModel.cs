using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManegementBLL.ViewModels.MemberViewModels
{
    internal class HealthRecordViewModel
    {
        [Required(ErrorMessage = "Hight is Required")]
        [Range(0.1, 300, ErrorMessage = "Hight Must Be Greater Than 0.1 And Less Than 300")]
        public decimal Hight { get; set; }

        [Required(ErrorMessage = "Weight is Required")]
        [Range(0.1, 500, ErrorMessage = "Weight Must Be Greater Than 0.1 And Less Than 500")]
        public decimal Weight { get; set; }

        [Required(ErrorMessage = "BloodType is Required")]
        [StringLength(3, ErrorMessage = "BloodType Must Be 3 Char Or Less")]
        public string BloodType { get; set; } = null!;

        public string? Note { get; set; }
    }
}
