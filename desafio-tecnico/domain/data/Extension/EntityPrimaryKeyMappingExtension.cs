using desafio_tecnico.domain.model.Entities;
using Microsoft.EntityFrameworkCore;

namespace desafio_tecnico.domain.data.configuration;

public static class EntityPrimaryKeyMappingExtension
{
    public static ModelBuilder ConfigurePrimaryKey(this ModelBuilder builder)
    {
        builder.Entity<Clientes>()
            .HasKey(c => c.id);
        builder.Entity<Pets>()
            .HasKey(p => p.id);
        builder.Entity<Agendamentos>()
            .HasKey(a => a.id);
        return builder;
    }
}