using Entities.common;
using Services.DTOs;
using Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Services.Implementations;

public class EnergyService : IEnergyService
{
    private readonly IEnergyRepository _repository;

    public EnergyService(IEnergyRepository repository) {  _repository = repository; }

    public async Task<EnergyStatusResponse> GetEnergyStatusAsync(
        CancellationToken cancellationToken = default)
    {
        var equipment = await _repository.GetEnabledEquipmentWithLatestReadingAsync(cancellationToken);

        var equipmentDtos = equipment.Select(e =>
        {
            var latestReading = e.Readings.OrderByDescending(r => r.ObservedAtUtc).FirstOrDefault();

            return new EquipmentStatusDto
            {
                Name = e.Name,

                Status = latestReading?.Status ?? EquipmentStatusType.Unknown,

                PowerConsumption = latestReading is null ? "0" : latestReading.PowerValue.ToString(
                    CultureInfo.InvariantCulture)
                + latestReading.PowerUnit
            };
        }).ToList();

        return new EnergyStatusResponse
        {
            Timestamp = DateTime.UtcNow,
            Equipment = equipmentDtos
        };
    }
}
