using System;
using System.Windows;
using System.Windows.Media.Imaging;

namespace CNC_Helper_Clean
{
    public partial class ImageViewerWindow : Window
    {
        public ImageViewerWindow(string imagePath)
        {
            InitializeComponent();

            try
            {
                BitmapImage bitmap =
                    new BitmapImage();

                bitmap.BeginInit();

                bitmap.UriSource =
                    new Uri(imagePath);

                bitmap.CacheOption =
                    BitmapCacheOption.OnLoad;

                bitmap.EndInit();

                ViewerImage.Source = bitmap;
            }
            catch
            {
                MessageBox.Show(
                    "Не удалось загрузить изображение");

                Close();
            }
        }

        private void Close_Click(
            object sender,
            RoutedEventArgs e)
        {
            Close();
        }
    }
}