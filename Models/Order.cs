using System;
using System.Collections.Generic;

namespace task2.Models;

public partial class Order
{
    public int IdOrder { get; set; }

    public DateTime? CreatedAt { get; set; }

    public string? ClientEmail { get; set; }

    public virtual ICollection<OrderProduct> OrderProducts { get; set; } = new List<OrderProduct>();
}
