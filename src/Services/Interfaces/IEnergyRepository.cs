using Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Services.Interfaces;

public interface IEnergyRepository
{
    Task<IReadOnlyCollection<Equipment>>
        GetEnabledEquipmentWithLatestReadingAsync(CancellationToken cancellationToken = default);

}
