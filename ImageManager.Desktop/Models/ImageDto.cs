
using System;
using System.ComponentModel;
using System.IO;
using System.Windows.Media.Imaging;

namespace ImageManager.Desktop.Models
{
    public class ImageDto : INotifyPropertyChanged
    {
        public Guid Id { get; set; }

        private string _fileName = string.Empty;
        public string FileName
        {
            get => _fileName;
            set
            {
                _fileName = value;
                OnPropertyChanged(nameof(FileName));
            }
        }

        public byte[] Data { get; set; } = Array.Empty<byte>();
        public string ContentType { get; set; } = string.Empty;
        public long FileSize { get; set; }
        public DateTime CreatedDate { get; set; }

        private BitmapImage? _imagePreview;
        public BitmapImage? ImagePreview
        {
            get
            {
                if (_imagePreview == null && Data != null && Data.Length > 0)
                {
                    _imagePreview = CreateBitmapFromBytes(Data);
                }
                return _imagePreview;
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        public virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private BitmapImage CreateBitmapFromBytes(byte[] imageData)
        {
            try
            {
                var bitmap = new BitmapImage();
                using (var stream = new MemoryStream(imageData))
                {
                    bitmap.BeginInit();
                    bitmap.CacheOption = BitmapCacheOption.OnLoad;
                    bitmap.StreamSource = stream;
                    bitmap.EndInit();
                }
                bitmap.Freeze();
                return bitmap;
            }
            catch
            {
                return null;
            }
        }
    }
}