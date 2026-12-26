#nullable disable
using System;
using System.Collections.Generic;

namespace WpfApp1.Models;

public partial class User
{
    public int Iduser { get; set; }

    public int? RoleEmployeeId { get; set; }

    public string Fio { get; set; }

    public string Login { get; set; }

    public string Password { get; set; }

    public virtual RoleEmployee RoleEmployee { get; set; }
}