using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace RevisionFinDeSession.Models
{
    public class MyTask
    {
        public int Id { get; set; }

        [Display(Name = "Name")]
        [Required(ErrorMessage = "RequiredValidation")]
        [StringLength(64, MinimumLength = 4, ErrorMessage = "LenghtValidation")]
        public string Name { get; set; }

        [Display(Name = "Comments")]
        [Required(ErrorMessage = "RequiredValidation")]
        [StringLength(1024, MinimumLength = 10, ErrorMessage = "LenghtValidation")]
        public string Comments { get; set; }

        [Display(Name = "CompletionDate")]
        public DateTime? CompletionDate { get; set; }

        [Display(Name = "Project")]
        public int ProjectId { get; set; }

        [Display(Name = "Project")]
        [ValidateNever]
        public Project Project { get; set; }

    }
}
