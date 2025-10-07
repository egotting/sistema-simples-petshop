using desafio_tecnico.domain.data.configuration;
using desafio_tecnico.domain.model.Entities;
using Microsoft.EntityFrameworkCore;

namespace desafio_tecnico.Models;

public class Context : DbContext
{
    public DbSet<Clientes> Clientes { get; set; }
    public DbSet<Pets> Pets { get; set; }
    public DbSet<Agendamentos> Agendamentos { get; set; }

    public Context(DbContextOptions<Context> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ConfigurePrimaryKey();
        modelBuilder.ConfigureRelationShip();
    }
}