using Services.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Services.Interfaces;

public interface IEnergyService
{
    Task<EnergyStatusResponse> GetEnergyStatusAsync(CancellationToken cancellationToken = default);
}
