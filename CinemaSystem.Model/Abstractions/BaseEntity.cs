using System;
using System.Collections.Generic;
using System.Text;

namespace CinemaSystem.Model.Abstractions
{
    public abstract class BaseEntity
    {
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
