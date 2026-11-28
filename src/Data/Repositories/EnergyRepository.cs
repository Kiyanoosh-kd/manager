using Data.Context;
using Entities;
using Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace Data.Repositories;

public sealed class EnergyRepository : IEnergyRepository
{
    private readonly EnergyDbContext _context;

    public EnergyRepository(EnergyDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyCollection<Equipment>>
        GetEnabledEquipmentWithLatestReadingAsync(
            CancellationToken cancellationToken = default)
    {
        return await _context.Equipments
            .Where(e => e.IsEnabled)
            .Include(e => e.Readings
                .OrderByDescending(r => r.ObservedAtUtc)
                .Take(1))
            .ToListAsync(cancellationToken);
    }
}
