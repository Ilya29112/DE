#nullable disable
using System;
using System.Collections.Generic;

namespace WpfApp1.Models;

public partial class CategoryOrder
{
    public int Idcategory { get; set; }

    public string CategoryName { get; set; }

    public virtual ICollection<Tovar> Tovars { get; set; } = new List<Tovar>();
}