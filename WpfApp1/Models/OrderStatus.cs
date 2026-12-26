#nullable disable
using System;
using System.Collections.Generic;

namespace WpfApp1.Models;

public partial class OrderStatus
{
    public int IdorderStatus { get; set; }

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}