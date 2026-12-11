namespace RA.WebApi.Models
{
    using System.ComponentModel.DataAnnotations;

    public class TaskerItemDto
    {
        public int Id { get; set; }
        public bool IsCompleted { get; set; } = false;

        [Required(ErrorMessage = "Every task must be named.")]
        public string? Name { get; set; }
    }
}