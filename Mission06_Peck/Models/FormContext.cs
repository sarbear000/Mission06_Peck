using Microsoft.EntityFrameworkCore;

namespace Mission06_Peck.Models;

public class FormContext : DbContext
{
    public FormContext(DbContextOptions<FormContext> options)
        : base(options)
    {
    }

    public DbSet<Movie> Movies { get; set; }
    public DbSet<Category> Categories { get; set; }
}