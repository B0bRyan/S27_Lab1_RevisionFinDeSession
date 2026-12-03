using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace RevisionFinDeSession.Models
{
    public class MyTask
    {
        public int Id { get; set; }

        [StringLength(64, MinimumLength = 4)]
        public string Name { get; set; }

        [StringLength(1024, MinimumLength = 10)]
        public string Comments { get; set; }
        public DateTime? CompletionDate { get; set; }

        [ForeignKey("Project")]
        public int ProjectId { get; set; }

        [ValidateNever]
        virtual public Project Project { get; set; }
    }
}
