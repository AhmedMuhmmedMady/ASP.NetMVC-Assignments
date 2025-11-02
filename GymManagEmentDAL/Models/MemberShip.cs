using System;
using System.Collections.Generic;

namespace GymManagementDAL.Models;

public partial class MemberShip
{
    public int MemberId { get; set; }

    public int PlanId { get; set; }

    public DateTime EndDate { get; set; }

    public DateTime StartDate { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual Member Member { get; set; } = null!;

    public virtual Plan Plan { get; set; } = null!;
}
