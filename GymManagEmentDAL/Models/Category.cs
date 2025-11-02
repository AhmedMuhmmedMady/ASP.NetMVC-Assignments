using System;
using System.Collections.Generic;

namespace GymManagementDAL.Models;

public partial class Category
{
    public int Id { get; set; }

    public string CategoryName { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual ICollection<Session> Sessions { get; set; } = new List<Session>();
}
