#nullable disable
using System;
using System.Collections.Generic;

namespace WpfApp1.Models;

public partial class ManufactrerOrder
{
    public int Idmanufactrer { get; set; }

    public string ManufactrerName { get; set; }

    public virtual ICollection<Tovar> Tovars { get; set; } = new List<Tovar>();
}