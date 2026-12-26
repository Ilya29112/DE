#nullable disable
using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Windows.Media.Imaging;

namespace WpfApp1.Models;

public partial class Tovar
{
    private BitmapImage _imageData;
    private bool _imageLoaded;

    [NotMapped]
    public BitmapImage ImageData
    {
        get
        {
            if (!_imageLoaded)
            {
                _imageData = ImageHelper.FromBytes(Photo);
                _imageLoaded = true;
            }
            return _imageData;
        }
    }

    [NotMapped]
    public bool HasDiscount => (CurrentDiscount ?? 0) > 0;

    [NotMapped]
    public decimal FinalPrice => (Price ?? 0) * (100 - (CurrentDiscount ?? 0)) / 100m;

    [NotMapped]
    public string DiscountText => $"{CurrentDiscount ?? 0}%";
}
