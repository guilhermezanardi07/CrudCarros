namespace CrudCarros.Data;
using CrudCarros.Models;
using Microsoft.EntityFrameworkCore;


public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Fabricante> Fabricantes { get; set; }
    public DbSet<Carro> Carros { get; set; }
}
