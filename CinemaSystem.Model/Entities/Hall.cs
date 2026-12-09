using System;
using System.Collections.Generic;
using System.Text;
using CinemaSystem.Model.Abstractions;
using CinemaSystem.Model.Enums;

namespace CinemaSystem.Model.Entities
{
    public sealed class Hall : BaseEntity
    {
        public int HallId { get; set; }
        public int CinemaId { get; set; }
        public string Name { get; set; } = string.Empty;

        public Cinema Cinema { get; set; } = null!;

        // Kompozycja: miejsca należą do sali
        public ICollection<Seat> Seats { get; set; } = new List<Seat>();

        // Asocjacja: seanse w sali
        public ICollection<Screening> Screenings { get; set; } = new List<Screening>();
    }
}
