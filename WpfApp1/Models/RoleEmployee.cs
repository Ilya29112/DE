#nullable disable
using System;
using System.Collections.Generic;

namespace WpfApp1.Models;

public partial class RoleEmployee
{
    public int IdroleEmployee { get; set; }

    public string RoleEmployeeName { get; set; }

    public virtual ICollection<User> Users { get; set; } = new List<User>();
}