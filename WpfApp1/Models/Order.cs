#nullable disable
using System;
using System.Collections.Generic;

namespace WpfApp1.Models;

public partial class Order
{
    public int Idorder { get; set; }

    public string ArticleOrder { get; set; }

    public DateOnly? OrderDate { get; set; }

    public DateOnly? Date { get; set; }

    public int? AddressId { get; set; }

    public int? Fio { get; set; }

    public int? OrderPickupCode { get; set; }

    public int? OrderStatusId { get; set; }

    public virtual Address Address { get; set; }

    public virtual OrderStatus OrderStatus { get; set; }
}