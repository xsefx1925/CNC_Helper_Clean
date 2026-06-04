using System.Windows;

namespace CNC_Helper_Clean
{
    public partial class PasswordBoxWindow : Window
    {
        public static string PasswordResult = "";

        public PasswordBoxWindow()
        {
            InitializeComponent();
        }

        public static string ShowDialogPassword()
        {
            PasswordBoxWindow window = new PasswordBoxWindow();

            window.ShowDialog();

            return PasswordResult;
        }

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            PasswordResult = PasswordInput.Password;

            DialogResult = true;

            Close();
        }
    }
}
