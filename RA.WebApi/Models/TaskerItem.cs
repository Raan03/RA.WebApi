namespace RA.WebApi.Models
{
    using Microsoft.AspNetCore.Identity;
    using System.ComponentModel.DataAnnotations;

    public class TaskerItem
    {
        [Key]
        public int Id { get; set; }

        public bool IsCompleted { get; set; } = false;

        [Required(ErrorMessage = "Every task must be named.")]
        public string? Name { get; set; }

        public virtual IdentityUser? User { get; set; }
        public string? UserId { get; set; }
    }
}