using System.IO;
using System.Windows.Media.Imaging;

namespace WpfApp1
{
    public static class ImageHelper
    {
        public static BitmapImage? FromBytes(byte[]? data)
        {
            if (data == null || data.Length == 0)
                return null;

            try
            {
                using var stream = new MemoryStream(data);
                var bitmap = new BitmapImage();
                bitmap.BeginInit();
                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                bitmap.StreamSource = stream;
                bitmap.EndInit();
                bitmap.Freeze();
                return bitmap;
            }
            catch
            {
                return null;
            }
        }

        public static BitmapImage Placeholder()
        {
            var bitmap = new BitmapImage(new Uri("pack://application:,,,/Images/Empty.png"));
            bitmap.Freeze();
            return bitmap;
        }
    }
}
