using System.Windows;

namespace X8X3UV_feleves_GUI
{
    public partial class ToDoWindow : Window
    {
        private UserData currentUser;
        private string currentUserFilePath;

        public ToDoWindow(UserData user, string filePath)
        {
            InitializeComponent();

            currentUser = user;
            currentUserFilePath = filePath;

            Title = "Feladat szerkesztő - " + currentUser.UserName;
        }
    }
}