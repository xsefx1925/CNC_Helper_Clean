using CNC_Helper_Clean.Models;
using Microsoft.Win32;
using System;
using System.Diagnostics;
using System.Windows;
using System.IO;

namespace CNC_Helper_Clean
{
    public partial class DetailEditorWindow : Window
    {
        public Detail Detail { get; private set; }

        public DetailEditorWindow(Detail detail = null)
        {
            InitializeComponent();

            if (detail != null)
            {
                Detail = detail;

                CodeBox.Text = detail.Code;
                DescriptionBox.Text = detail.Description;
                IssuesBox.Text = detail.Issues;
                SolutionsBox.Text = detail.Solutions;

                foreach (var media in detail.MediaFiles)
                {
                    MediaList.Items.Add(media.FilePath);
                }
            }
            else
            {
                Detail = new Detail();
            }
        }

        private void AddMedia_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();

            dialog.Multiselect = true;

            dialog.Filter =
                "Media|*.png;*.jpg;*.jpeg;*.mp4;*.avi;*.mp3;*.wav";

            if (dialog.ShowDialog() == true)
            {
                foreach (var file in dialog.FileNames)
                {
                    Detail.MediaFiles.Add(new MediaFile
                    {
                        FilePath = file
                    });

                    MediaList.Items.Add(file);
                }
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            Detail.Code = CodeBox.Text;
            Detail.Description = DescriptionBox.Text;
            Detail.Issues = IssuesBox.Text;
            Detail.Solutions = SolutionsBox.Text;

            DialogResult = true;

            Close();
        }
        private void MediaList_MouseDoubleClick(
    object sender,
    System.Windows.Input.MouseButtonEventArgs e)
        {
            if (MediaList.SelectedItem == null)
                return;

            try
            {
                if (MediaList.SelectedItem is string path)
                {
                    if (System.IO.File.Exists(path))
                    {
                        Process.Start(new ProcessStartInfo
                        {
                            FileName = path,
                            UseShellExecute = true
                        });
                    }
                    else
                    {
                        MessageBox.Show(
                            "Файл не найден:\n" + path);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка открытия файла:\n" + ex.Message);
            }
        }

    }
}