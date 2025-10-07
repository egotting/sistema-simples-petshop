using desafio_tecnico.domain.model.Entities;
using Microsoft.EntityFrameworkCore;

namespace desafio_tecnico.domain.data.configuration;

public static class EntityRelationShipMappingExtension
{
    public static ModelBuilder ConfigureRelationShip(this ModelBuilder builder)
    {
        builder.Entity<Clientes>()
            .HasMany(c => c.pets)
            .WithOne(p => p.dono)
            .HasForeignKey(p => p.donoId);
        builder.Entity<Pets>()
            .HasMany(p => p.agendamentos)
            .WithOne(a => a.pet)
            .HasForeignKey(a => a.petId);
        return builder;
    }
}