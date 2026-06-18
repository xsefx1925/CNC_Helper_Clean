using System;
using System.Linq;
using System.Windows;

namespace CNC_Helper_Clean
{
    public partial class MemeWindow : Window
    {
        public MemeWindow()
        {
            InitializeComponent();

            Loaded += MemeWindow_Loaded;
            MemePlayer.MediaEnded += MemePlayer_MediaEnded;
        }
        private void MemePlayer_MediaEnded(
    object sender,
    RoutedEventArgs e)
        {
            Close();
        }

        private void MemeWindow_Loaded(
            object sender,
            RoutedEventArgs e)
        {
            MessageBox.Show(
    AppDomain.CurrentDomain.BaseDirectory);

            try
            {
                string folder =
                  AppDomain.CurrentDomain.BaseDirectory;

                // Ищем все meme*.mp4

                var files = System.IO.Directory.GetFiles(
                    folder,
                    "meme*.mp4");

                if (files.Length == 0)
                {
                    MessageBox.Show(
                        "Файлы meme*.mp4 не найдены");

                    Close();

                    return;
                }

                // Случайный мем

                Random random = new Random();

                string randomVideo =
                    files[random.Next(files.Length)];

                // Запускаем

                MemePlayer.Source =
                    new Uri(randomVideo);

                MemePlayer.Volume = 1.0;

                MemePlayer.Play();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка загрузки видео:\n" +
                    ex.Message);

                Close();
            }
        }

        private void Close_Click(
            object sender,
            RoutedEventArgs e)
        {
            try
            {
                MemePlayer.Stop();
            }
            catch
            {
            }

            Close();
        }

        protected override void OnClosed(EventArgs e)
        {
            try
            {
                MemePlayer.Stop();

                MemePlayer.Close();
            }
            catch
            {
            }

            base.OnClosed(e);
        }
    }
}