using Microsoft.EntityFrameworkCore;

namespace Mission06_Peck.Models;

public class FormContext : DbContext 
{
    public FormContext(DbContextOptions<FormContext> options) : base(options) // constructor
    {
        
    }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Form>().HasData(
            new Form
            {
                FormId = 1, Category = "Adventure", Title = "The Secret Life of Walter Mitty", Year = 2013,
                Director = "Ben Stiller", Rating = "PG", Edited = false, LentTo = "Sarah", Notes = "Amazing movie!"
            }, 
            new Form
            {
                FormId = 2, Category = "Romance", Title = "Tangled", Year = 2010,
                Director = "Nathan Greno", Rating = "PG", Edited = false, LentTo = "Sarah", Notes = "Best music ever"
            },
            new Form
            {
                FormId = 3, Category = "Rom Com", Title = "Notting Hill", Year = 1999,
                Director = "Roger Michell", Rating = "PG-13", Edited = true, LentTo = "Sarah", Notes = "So romantic"
            }
        );
    }

    
    public DbSet<Form> Forms { get; set; }
}