using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace TodoApp.Models
{
    public class ToDo
    {
        public int Id { get; set; }
        [Required(ErrorMessage ="please enter description")]
        public string Description { get; set; }=string.Empty;
        [Required(ErrorMessage = "please enter due date")]
        public DateTime? DueDate { get; set; }

        [Required(ErrorMessage = "please enter category")]
        public string CategoryId { get; set; }=string.Empty ;

        [ValidateNever]
        public Category Category { get; set; } = null!;
        [Required(ErrorMessage = "please select a status")]

        public string StatusId {  get; set; }= string.Empty ;
        [ValidateNever]
        public Status Status { get; set; } = null!;

        public bool Overdue => StatusId == "open" && DueDate < DateTime.Today;
    }
}
