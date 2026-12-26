#nullable disable
using System;
using System.Collections.Generic;

namespace WpfApp1.Models;

public partial class Tovar
{
    public int Idtovar { get; set; }

    public string ArticleNumber { get; set; }

    public string ProductName { get; set; }

    public string Unit { get; set; }

    public int? Price { get; set; }

    public int? ProviderId { get; set; }

    public int? ManufacturerId { get; set; }

    public int? CategoryId { get; set; }

    public int? CurrentDiscount { get; set; }

    public int? QuantityInStock { get; set; }

    public string ProductDescription { get; set; }

    public byte[] Photo { get; set; }

    public virtual CategoryOrder Category { get; set; }

    public virtual ManufactrerOrder Manufacturer { get; set; }

    public virtual ProviderOrder Provider { get; set; }
}