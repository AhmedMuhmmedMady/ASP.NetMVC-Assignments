using System;
using System.Collections.Generic;

namespace GymManagementDAL.Models;

public partial class Trainer
{
    public int Id { get; set; }

    public int Specialties { get; set; }

    public DateTime HireData { get; set; }

    public DateTime UpdatedAt { get; set; }

    public string Name { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string Phone { get; set; } = null!;

    public DateOnly DateOfBirth { get; set; }

    public int Gender { get; set; }

    public int BuldingNumber { get; set; }

    public string Street { get; set; } = null!;

    public string City { get; set; } = null!;

    public virtual ICollection<Session> Sessions { get; set; } = new List<Session>();
}
