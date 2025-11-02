using System;
using System.Collections.Generic;

namespace GymManagementDAL.Models;

public partial class Session
{
    public int Id { get; set; }

    public string Description { get; set; } = null!;

    public int Capacity { get; set; }

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    public int CategoryId { get; set; }

    public int TrainerId { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual Category Category { get; set; } = null!;

    public virtual ICollection<MemberSession> MemberSessions { get; set; } = new List<MemberSession>();

    public virtual Trainer Trainer { get; set; } = null!;
}
