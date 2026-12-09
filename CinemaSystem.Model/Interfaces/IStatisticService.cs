using System;
using System.Collections.Generic;
using System.Text;
using CinemaSystem.Model.Entities;
using CinemaSystem.Model.Enums;

namespace CinemaSystem.Model.Interfaces
{
    public interface IStatisticsService
    {
        Task<object> GetSimpleStatsAsync(); // Nadpisane w konkretnych klasach lub DTO
    }
}
