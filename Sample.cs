using Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Data.Configurations;

public class EnergyReadingConfiguration : IEntityTypeConfiguration<EquipmentReading>
{
    public void Configure(
       EntityTypeBuilder<EquipmentReading> builder)
    {
        builder.ToTable("EquipmentReading");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.PowerValue)
            .HasPrecision(18, 4);

        builder.HasOne(e => e.Equipment)
            .WithMany(et => et.Readings)
            .HasForeignKey(e => e.EquipmentId);
    }
}




namespace Data.Configurations;

public class EquipmentConfiguration : IEntityTypeConfiguration<Equipment>
{
    public void Configure(
    EntityTypeBuilder<Equipment> builder)
    {
        builder.ToTable("Equipment");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.Name)
            .IsRequired();

        builder.HasOne(e => e.EquipmentType)
            .WithMany(et => et.Equipments)
            .HasForeignKey(e => e.EquipmentTypeId);
            
    }

}




public class EquipmentTypeConfiguration : IEntityTypeConfiguration<EquipmentType>
{
    public void Configure(
   EntityTypeBuilder<EquipmentType> builder)
    {
        builder.ToTable("EquipmentType");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.Name)
            .IsRequired();

    }
}


namespace Data.Context;
public sealed class EnergyDbContext : DbContext
{
    public EnergyDbContext(DbContextOptions<EnergyDbContext> options)
    : base(options)
    {

    }

    public DbSet<Equipment> Equipments => Set<Equipment>();
    public DbSet<EquipmentType> EquipmentTypes => Set<EquipmentType>();
    public DbSet<EquipmentReading> EquipmentReadings => Set<EquipmentReading>();

    protected override void OnModelCreating(
        ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(EnergyDbContext).Assembly);
    }

}

namespace Data.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddDataServices(
    this IServiceCollection services,
    IConfiguration configuration)
    {
        services.AddDbContext<EnergyDbContext>(options =>
            options.UseSqlServer(
                configuration.GetConnectionString("DefaultConnection")));

        return services;
    }
}

namespace Services.DTOs;

public sealed class EnergyStatusResponse
{
    public DateTime Timestamp { get; init; }

    public IReadOnlyList<EquipmentStatusDto> Equipment { get; init; } = Array.Empty<EquipmentStatusDto>();
}



public sealed class EquipmentStatusDto
{
    public string Name { get; init; } = string.Empty;

    public EquipmentStatusType Status { get; init; } = EquipmentStatusType.Unknown;

    public decimal PowerConsumption { get; init; } = default(decimal);
}

namespace Services.Interfaces;

public interface IEnergyRepository
{
    Task<IReadOnlyCollection<Equipment>>
        GetEnabledEquipmentWithLatestReadingAsync(CancellationToken cancellationToken = default);

}


public interface IEnergyService
{
    Task<EnergyStatusResponse> GetEnergyStatusAsync(CancellationToken cancellationToken = default);
}


namespace Entities.common;


public abstract class BaseEntity<TId>
{
    public TId Id { get; set; } = default!;
}

public enum EquipmentStatusType
{
    Active,
    Inactive,
    Maintenance,
    Fault,
    Unknown
}


public enum PowerUnitType
{
    W,
    kW,
    BTU,
    HP,
    Unknown
}

namespace Entities;

public class Equipment : BaseEntity<Guid>
{
    public string Name { get; private set; }

    public Guid EquipmentTypeId { get; private set; }

    public EquipmentType EquipmentType { get; private set; }

    public ICollection<EquipmentReading> Readings { get; private set; } = new List<EquipmentReading>();

    public bool IsEnabled { get; private set; }

    private Equipment()
    {

    }
    public Equipment(
        string name,
        EquipmentType equipmentType)
    {
        ArgumentNullException.ThrowIfNullOrWhiteSpace(name, nameof(Name));
        ArgumentNullException.ThrowIfNull(equipmentType);

        Id = Guid.NewGuid();
        Name = name.Trim();
        EquipmentTypeId = equipmentType.Id;
        EquipmentType = equipmentType;
        IsEnabled = true;
    }

        

    public void Enable()
    {
        IsEnabled = true;
    }

    public void Disable()
    {
        IsEnabled = false;
    }
}

public class EquipmentReading : BaseEntity<Guid>
{
    public Guid EquipmentId { get; private set; }

    public EquipmentStatusType Status { get; private set; }

    public decimal PowerValue { get; private set; }

    public PowerUnitType PowerUnit { get; private set; }

    public DateTime ObservedAtUtc { get; private set; }
    public Equipment? Equipment { get; private set; }

    public EquipmentReading(
        Guid equipmentId,
        EquipmentStatusType status,
        decimal powerValue,
        PowerUnitType powerUnit)
    {

        if (equipmentId == Guid.Empty)
            throw new ArgumentException("Equipment ID cannot be empty.", nameof(equipmentId));

        if (!Enum.IsDefined(status))
            throw new ArgumentException(
                $"Invalid equipment status: {status}",
                nameof(status));

        ArgumentOutOfRangeException.ThrowIfNegative(powerValue);

        if (!Enum.IsDefined(powerUnit))
            throw new ArgumentException(
                $"Invalid power unit: {powerUnit}",
                nameof(powerUnit));


        Id = Guid.NewGuid();
        EquipmentId = equipmentId;
        Status = status;
        PowerValue = powerValue;
        PowerUnit = powerUnit;
        ObservedAtUtc = DateTime.UtcNow;
    }
}
public class EquipmentType : BaseEntity<Guid>
{
    public string Name { get; private set; }

    public string? Description { get; private set; }

    public ICollection<Equipment> Equipments { get; private set; } = new List<Equipment>();

    public EquipmentType(string name, string? description = null)
    {
        ArgumentNullException.ThrowIfNullOrWhiteSpace(name, nameof(Name));

        Id = Guid.NewGuid();
        Name = name.Trim();
        Description = description;
    }
}
