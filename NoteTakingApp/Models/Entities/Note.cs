using System.ComponentModel.DataAnnotations;

namespace NoteTakingApp.Models.Entities
{
    public class Note
    {
        public int Id { get; set; }
        
        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;
        
        [Required]
        public string Content { get; set; } = string.Empty;
        
        [StringLength(50)]
        public string Category { get; set; } = "General";
        
        public DateTime DateCreated { get; set; } = DateTime.Now;
        
        public DateTime DateModified { get; set; } = DateTime.Now;
        
        public bool IsImportant { get; set; } = false;
    }
}