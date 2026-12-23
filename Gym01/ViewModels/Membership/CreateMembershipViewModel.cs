using System.ComponentModel.DataAnnotations;

namespace Gym01.ViewModels.Membership
{
    public class CreateMembershipViewModel
    {
        [Display(Name = "Member")]
        [Range(1, int.MaxValue, ErrorMessage = "Please Choose a Member")]
        public int MemberId { get; set; }
        [Display(Name = "Plan")]
        [Range(1, int.MaxValue, ErrorMessage = "Please Choose a Plan")]
        public int PlanId { get; set; }
        [Display(Name = "Start Date")]
        [DataType(DataType.Date)]
        public DateTime? StartDate { get; set; } 
    }
}
