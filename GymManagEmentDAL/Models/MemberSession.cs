using System;
using System.Collections.Generic;

namespace GymManagementDAL.Models;

public partial class MemberSession
{
    public int MemberId { get; set; }

    public int SessionId { get; set; }

    public bool IsAttended { get; set; }

    public DateTime BookingDate { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual Member Member { get; set; } = null!;

    public virtual Session Session { get; set; } = null!;
}
