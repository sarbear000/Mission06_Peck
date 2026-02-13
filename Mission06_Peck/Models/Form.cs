using System.ComponentModel.DataAnnotations;

namespace Mission06_Peck.Models;

public class Form
{
    [Key]
    [Required]
    public int FormId { get; set; }
    
    [Required]
    public string Category { get; set; }
    
    [Required]
    public string Title { get; set; }
    
    [Required]
    [Range(1888, 2026)]
    public int Year { get; set; }
    
    [Required]
    public string Director { get; set; }
    
    [Required]
    public string Rating { get; set; }
    
    public bool? Edited { get; set; }
    
    public string? LentTo { get; set; }
    
    public string? Notes { get; set; }
   
}