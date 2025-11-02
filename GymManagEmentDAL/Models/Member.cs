using System;
using System.Collections.Generic;

namespace GymManagementDAL.Models;

public partial class Member
{
    public int Id { get; set; }

    public string? Photo { get; set; }

    public decimal Height { get; set; }

    public decimal Weight { get; set; }

    public string BloodType { get; set; } = null!;

    public string? Note { get; set; }

    public DateTime UpdatedAt { get; set; }

    public DateTime JoinDate { get; set; }

    public string Name { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string Phone { get; set; } = null!;

    public DateOnly DateOfBirth { get; set; }

    public int Gender { get; set; }

    public int BuldingNumber { get; set; }

    public string Street { get; set; } = null!;

    public string City { get; set; } = null!;

    public virtual ICollection<MemberSession> MemberSessions { get; set; } = new List<MemberSession>();

    public virtual ICollection<MemberShip> MemberShips { get; set; } = new List<MemberShip>();
}
