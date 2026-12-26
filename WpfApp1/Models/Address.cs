#nullable disable
using System;
using System.Collections.Generic;

namespace WpfApp1.Models;

public partial class Address
{
    public int Idaddress { get; set; }

    public string Address1 { get; set; }

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}