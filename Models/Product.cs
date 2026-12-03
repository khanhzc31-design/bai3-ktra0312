using System.IO;

namespace Bai3_HeThongMDI.Models
{
    public class Product : Device
    {
        private string _imagePath = string.Empty;

        public string ImagePath
        {
            get => _imagePath;
            set
            {
                _imagePath = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(ImageFileName));
            }
        }

        public string ImageFileName => string.IsNullOrWhiteSpace(ImagePath)
            ? "(Chưa có ảnh)"
            : Path.GetFileName(ImagePath);
    }
}
