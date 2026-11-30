using Microsoft.EntityFrameworkCore;
using Constantinescu_Daniela_Lab2.models;

public class Constantinescu_Daniela_Lab2Context(DbContextOptions<Constantinescu_Daniela_Lab2Context> options) : DbContext(options)
{
    public DbSet<book> book { get; set; } = default!;
    public DbSet<Publisher> Publisher { get; set; } = default!;
    public DbSet<Authors> Authors { get; set; } = default!;
    public DbSet<Category> Category { get; set; } = default!;
    public DbSet<BookCategory> BookCategory { get; set; } = default!;
}