using System;
using System.Collections.Generic;
using System.Text;
using CinemaSystem.Model.Abstractions;
using CinemaSystem.Model.Enums;

namespace CinemaSystem.Model.Entities
{
    public sealed class Cinema : BaseEntity
    {
        public int CinemaId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;

        // Kompozycja: sale należą do kina
        public ICollection<Hall> Halls { get; set; } = new List<Hall>();
    }
}
