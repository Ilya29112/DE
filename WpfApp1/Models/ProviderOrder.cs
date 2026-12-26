#nullable disable
using System;
using System.Collections.Generic;

namespace WpfApp1.Models;

public partial class ProviderOrder
{
    public int Idprovider { get; set; }

    public string ProviderName { get; set; }

    public virtual ICollection<Tovar> Tovars { get; set; } = new List<Tovar>();
}