using System.ComponentModel.DataAnnotations;

namespace Mission06_Peck.Models;

public class Movie
{
    [Key]
    public int? MovieId { get; set; }
    
    [Required(ErrorMessage = "Category is required.")]
    public int CategoryId { get; set; } 
    
    [Required(ErrorMessage="Sorry, you need to enter a title")]
    public string Title { get; set; }
    
    [Required]
    [Range(1888, 2026, ErrorMessage = "Year must be 1888 or later.")]
    public int Year { get; set; }
    
    public string? Director { get; set; }
    
    public string? Rating { get; set; }
    
    [Required(ErrorMessage = "Edited must be selected.")]
    public int Edited { get; set; }
    
    public string? LentTo { get; set; }
    
    [Required(ErrorMessage = "CopiedToPlex must be selected.")]
    public int CopiedToPlex { get; set; }
    
    public string? Notes { get; set; }
   
}