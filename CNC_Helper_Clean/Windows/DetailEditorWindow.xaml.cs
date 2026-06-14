using CNC_Helper_Clean.Models;
using Microsoft.Win32;
using System;
using System.Diagnostics;
using System.Windows;
using System.IO;
using CNC_Helper_Clean.Services;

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

        private async void AddMedia_Click(
         object sender,
         RoutedEventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();

            dialog.Multiselect = true;

            dialog.Filter =
                "Media|*.png;*.jpg;*.jpeg;*.mp4;*.avi;*.mp3;*.wav";

            if (dialog.ShowDialog() == true)
            {
                var apiService =
     new ApiService();

                foreach (var file in dialog.FileNames)
                {
                    try
                    {
                        string uploadedName =
                            await apiService
                                .UploadFileAsync(file);

                        Detail.MediaFiles.Add(
                            new MediaFile
                            {
                                FilePath =
                                    uploadedName
                                        .Replace("\"", "")
                            });

                        MediaList.Items.Add(
                            uploadedName
                                .Replace("\"", ""));
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(
                            "Ошибка загрузки файла:\n"
                            + ex.Message);
                    }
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
                string fileName =
                    MediaList.SelectedItem.ToString();

                string settingsJson =
                    File.ReadAllText("ClientSettings.json");

                string serverIp =
                    System.Text.Json.JsonDocument
                    .Parse(settingsJson)
                    .RootElement
                    .GetProperty("ServerIp")
                    .GetString();

                string url =
                    $"http://{serverIp}:5197/media/{fileName}";

                Process.Start(new ProcessStartInfo
                {
                    FileName = url,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

    }
}