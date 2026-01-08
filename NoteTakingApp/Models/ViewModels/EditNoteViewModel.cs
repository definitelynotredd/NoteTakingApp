using System.ComponentModel.DataAnnotations;

namespace NoteTakingApp.Models.ViewModels
{
    public class EditNoteViewModel
    {
        public int Id { get; set; }
        
        [Required(ErrorMessage = "Title is required")]
        [StringLength(200, ErrorMessage = "Title cannot exceed 200 characters")]
        public string Title { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "Content is required")]
        public string Content { get; set; } = string.Empty;
        
        [StringLength(50, ErrorMessage = "Category cannot exceed 50 characters")]
        public string Category { get; set; } = "General";
        
        public bool IsImportant { get; set; } = false;
        
        public DateTime DateCreated { get; set; }
    }
}