using System;
using System.Collections.Generic;

namespace FinalLabTask.EF.Tables;

public partial class CheckIn
{
    public int CheckInId { get; set; }

    public string MemberName { get; set; } = null!;

    public string MembershipType { get; set; } = null!;

    public int DurationMinutes { get; set; }

    public int CaloriesBurned { get; set; }

    public string CheckInAt { get; set; } = null!;
}
