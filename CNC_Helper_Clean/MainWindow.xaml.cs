using CNC_Helper_Clean.Models;
using CNC_Helper_Clean.Services;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Text.Json;
using System.IO;
////
namespace CNC_Helper_Clean
{
    public partial class MainWindow : Window
    {
        private readonly ApiService _apiService =
            new ApiService();

        private bool isAdmin = false;

        public MainWindow()
        {

            InitializeComponent();

            LoadDetails();
        }
        private string GetServerIp()
        {
            string json =
                File.ReadAllText("ClientSettings.json");

            using JsonDocument doc =
                JsonDocument.Parse(json);

            return doc.RootElement
                .GetProperty("ServerIp")
                .GetString();
        }

        // ЗАГРУЗКА

        private async void LoadDetails()
        {
            DetailsList.Items.Clear();

            List<Detail> details =
                await _apiService.GetDetailsAsync();

            foreach (var detail in details)
            {
                DetailsList.Items.Add(
                    CreateDetailCard(detail));
            }
        }

        // КАРТОЧКА

        private Border CreateDetailCard(Detail detail)
        {
            Border border = new Border
            {
                Background =
                    new SolidColorBrush(
                        Color.FromRgb(17, 24, 42)),

                CornerRadius =
                    new CornerRadius(20),

                Padding =
                    new Thickness(24),

                Margin =
                    new Thickness(0, 0, 0, 20)
            };

            StackPanel root =
                new StackPanel();

            // CODE

            TextBlock codeBlock =
                new TextBlock
                {
                    Text = detail.Code,

                    FontSize = 30,

                    FontWeight =
                        FontWeights.Bold,

                    Foreground =
                        Brushes.White,

                    Margin =
                        new Thickness(0, 0, 0, 20),

                    TextWrapping =
                        TextWrapping.Wrap
                };

            root.Children.Add(codeBlock);

            // DESCRIPTION

            root.Children.Add(
                CreateSection(
                    "Описание",
                    detail.Description));

            // ISSUES

            root.Children.Add(
                CreateSection(
                    "Проблемы",
                    detail.Issues));

            // SOLUTIONS

            root.Children.Add(
                CreateSection(
                    "Решение",
                    detail.Solutions));

            // MEDIA

            if (detail.MediaFiles != null
                &&
                detail.MediaFiles.Count > 0)
            {
                TextBlock mediaTitle =
                    new TextBlock
                    {
                        Text = "Медиа",

                        FontSize = 16,

                        FontWeight =
                            FontWeights.Bold,

                        Foreground =
                            new SolidColorBrush(
                                Color.FromRgb(79, 140, 255)),

                        Margin =
                            new Thickness(0, 10, 0, 12)
                    };

                root.Children.Add(mediaTitle);

                foreach (var media in detail.MediaFiles)
                {
                    string extension =
                        System.IO.Path
                        .GetExtension(media.FilePath)
                        .ToLower();
                    string serverIp = GetServerIp();

                    string mediaUrl =
                        $"http://{serverIp}:5197/media/{media.FilePath}";

                    bool isImage =
                        extension == ".jpg"
                        || extension == ".png"
                        || extension == ".jpeg";

                    bool isVideo =
                        extension == ".mp4"
                        || extension == ".avi"
                        || extension == ".mov";

                    string icon = "📄";

                    if (isImage)
                    {
                        icon = "🖼";
                    }
                    else if (isVideo)
                    {
                        icon = "🎬";
                    }

                    // IMAGE PREVIEW

                    if (isImage)
                    {
                        try
                        {
                            Image preview =
                                new Image
                                {
                                    Height = 220,

                                    Stretch =
                                        Stretch.UniformToFill,

                                    Margin =
                                        new Thickness(0, 0, 0, 12)
                                };

                            BitmapImage bitmap =
                                new BitmapImage();

                            bitmap.BeginInit();

                            bitmap.UriSource =
                                new Uri(mediaUrl);

                            bitmap.CacheOption =
                                BitmapCacheOption.OnLoad;

                            bitmap.EndInit();

                            preview.Source = bitmap;

                            Border imageBorder =
                                new Border
                                {
                                    CornerRadius =
                                        new CornerRadius(16),

                                    ClipToBounds = true,

                                    Child = preview,

                                    Margin =
                                        new Thickness(0, 0, 0, 10),

                                    Cursor =
                                        System.Windows.Input.Cursors.Hand
                                };

                            imageBorder.MouseLeftButtonUp +=
                                (s, e) =>
                                {
                                    ImageViewerWindow viewer =
                                        new ImageViewerWindow(
                                            mediaUrl);

                                    viewer.Owner = this;

                                    viewer.ShowDialog();
                                };

                            root.Children.Add(imageBorder);
                        }
                        catch
                        {
                        }
                    }

                    // FILE CARD

                    Border mediaBorder =
                        new Border
                        {
                            Background =
                                new SolidColorBrush(
                                    Color.FromRgb(26, 31, 43)),

                            CornerRadius =
                                new CornerRadius(14),

                            Padding =
                                new Thickness(14),

                            Margin =
                                new Thickness(0, 0, 0, 10),

                            Cursor =
                                System.Windows.Input.Cursors.Hand
                        };

                    StackPanel mediaPanel =
                        new StackPanel
                        {
                            Orientation =
                                Orientation.Horizontal
                        };

                    TextBlock iconBlock =
                        new TextBlock
                        {
                            Text = icon,

                            FontSize = 22,

                            Margin =
                                new Thickness(0, 0, 12, 0),

                            VerticalAlignment =
                                VerticalAlignment.Center
                        };

                    TextBlock mediaText =
                        new TextBlock
                        {
                            Text =
                                System.IO.Path.GetFileName(
                                    media.FilePath),

                            Foreground =
                                Brushes.White,

                            FontSize = 14,

                            VerticalAlignment =
                                VerticalAlignment.Center,

                            TextWrapping =
                                TextWrapping.Wrap,

                            Width = 420
                        };

                    mediaPanel.Children.Add(iconBlock);

                    mediaPanel.Children.Add(mediaText);

                    mediaBorder.Child = mediaPanel;

                    mediaBorder.MouseLeftButtonUp +=
                        (s, e) =>
                        {
                            try
                            {
                                if (isImage)
                                {
                                    ImageViewerWindow viewer =
                                        new ImageViewerWindow(
                                            mediaUrl);

                                    viewer.Owner = this;

                                    viewer.ShowDialog();
                                }
                                else
                                {
                                    Process.Start(
                                        new ProcessStartInfo
                                        {
                                            FileName = mediaUrl,
                                            UseShellExecute = true
                                        });
                                }
                            }
                            catch
                            {
                                MessageBox.Show(
                                    "Не удалось открыть файл");
                            }
                        };

                    root.Children.Add(mediaBorder);
                }
            }

            // ADMIN BUTTONS

            if (isAdmin)
            {
                StackPanel buttons =
                    new StackPanel
                    {
                        Orientation =
                            Orientation.Horizontal,

                        HorizontalAlignment =
                            HorizontalAlignment.Right,

                        Margin =
                            new Thickness(0, 24, 0, 0)
                    };

                // EDIT

                Button editButton =
                    new Button
                    {
                        Content = "Изменить",

                        Width = 130,

                        Height = 46,

                        Margin =
                            new Thickness(0, 0, 12, 0),

                        Background =
                            new SolidColorBrush(
                                Color.FromRgb(255, 186, 59)),

                        Tag = detail
                    };

                editButton.Click +=
                    EditDetail_Click;

                // DELETE

                Button deleteButton =
                    new Button
                    {
                        Content = "Удалить",

                        Width = 130,

                        Height = 46,

                        Background =
                            new SolidColorBrush(
                                Color.FromRgb(255, 90, 90)),

                        Tag = detail.Id
                    };

                deleteButton.Click +=
                    DeleteDetail_Click;

                buttons.Children.Add(editButton);

                buttons.Children.Add(deleteButton);

                root.Children.Add(buttons);
            }

            border.Child = root;

            return border;
        }
        // СЕКЦИЯ

        private StackPanel CreateSection(
            string title,
            string text)
        {
            StackPanel panel =
                new StackPanel
                {
                    Margin =
                        new Thickness(0, 0, 0, 18)
                };

            TextBlock titleBlock =
                new TextBlock
                {
                    Text = title,

                    FontSize = 16,

                    FontWeight =
                        FontWeights.Bold,

                    Foreground =
                        new SolidColorBrush(
                            Color.FromRgb(79, 140, 255)),

                    Margin =
                        new Thickness(0, 0, 0, 6)
                };
            TextBlock textBlock =
    new TextBlock
    {
        Text = text,

        FontSize = 15,

        Foreground =
            Brushes.White,

        TextWrapping =
            TextWrapping.Wrap,

        HorizontalAlignment =
            HorizontalAlignment.Stretch,

        MaxWidth = 440
    };

            panel.Children.Add(titleBlock);

            panel.Children.Add(textBlock);

            return panel;
        }

        // ПОИСК

        private async void SearchButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            DetailsList.Items.Clear();

            List<Detail> details =
                await _apiService.GetDetailsAsync();

            string search =
                SearchBox.Text.ToLower();

            var filtered =
                details.Where(x =>
                    x.Code.ToLower().Contains(search)
                    ||
                    x.Description.ToLower().Contains(search))
                .ToList();

            foreach (var detail in filtered)
            {
                DetailsList.Items.Add(
                    CreateDetailCard(detail));
            }

            // MEME

            if (filtered.Count == 0)
            {
                MemeWindow meme =
                    new MemeWindow();

                meme.Owner = this;

                meme.ShowDialog();
            }
        }

        // LOGIN

        private void LoginButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            if (isAdmin)
            {
                MessageBox.Show(
                    "Режим администратора уже активирован");

                return;
            }

            string password =
                PasswordBoxWindow
                .ShowDialogPassword();

            if (password == "admin123")
            {
                isAdmin = true;

                RoleText.Text =
                    "Администратор";

                AdminButton.Content =
                    "Активен";

                AdminButton.IsEnabled =
                    false;

                AddButton.Visibility =
                    Visibility.Visible;

                LoadDetails();

                MessageBox.Show(
                    "Режим администратора активирован");
            }
            else
            {
                MessageBox.Show(
                    "Неверный пароль");
            }
        }

        // ADD

        private async void AddDetail_Click(
            object sender,
            RoutedEventArgs e)
        {
            DetailEditorWindow editor =
                new DetailEditorWindow();

            editor.Owner = this;

            if (editor.ShowDialog() == true)
            {
                bool success =
                    await _apiService
                    .AddDetailAsync(editor.Detail);

                if (success)
                {
                    LoadDetails();
                }
            }
        }

        // EDIT

        private async void EditDetail_Click(
            object sender,
            RoutedEventArgs e)
        {
            if (sender is Button button
                &&
                button.Tag is Detail detail)
            {
                DetailEditorWindow editor =
                    new DetailEditorWindow(detail);

                editor.Owner = this;

                if (editor.ShowDialog() == true)
                {
                    bool success =
                        await _apiService
                        .UpdateDetailAsync(
                            detail.Id,
                            editor.Detail);

                    if (success)
                    {
                        LoadDetails();
                    }
                }
            }
        }

        // DELETE

        private async void DeleteDetail_Click(
            object sender,
            RoutedEventArgs e)
        {
            if (sender is Button button)
            {
                int id =
                    (int)button.Tag;

                if (MessageBox.Show(
                    "Удалить запись?",
                    "Подтверждение",
                    MessageBoxButton.YesNo)
                    ==
                    MessageBoxResult.Yes)
                {
                    await _apiService
                        .DeleteDetailAsync(id);

                    LoadDetails();
                }
            }
        }
    }
}