using System;
using System.IO;
using System.Text.Json;
using System.Windows;

namespace X8X3UV_feleves_GUI
{
    public partial class MainWindow : Window
    {
        private string usersFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Users");

        public MainWindow()
        {
            InitializeComponent();

            if (!Directory.Exists(usersFolder))
            {
                Directory.CreateDirectory(usersFolder);
            }

            LoadUsers();
        }

        private void LoadUsers()
        {
            cb_users.Items.Clear();

            string[] files = Directory.GetFiles(usersFolder, "*.json");

            foreach (string file in files)
            {
                string userName = Path.GetFileNameWithoutExtension(file);
                cb_users.Items.Add(userName);
            }

            if (cb_users.Items.Count > 0)
            {
                cb_users.SelectedIndex = 0;
            }
        }

        private void AddUser_Click(object sender, RoutedEventArgs e)
        {
            string newUserName = tb_newUser.Text.Trim();

            if (newUserName == "")
            {
                MessageBox.Show("Adj meg egy felhasználónevet!");
                return;
            }

            string filePath = Path.Combine(usersFolder, newUserName + ".json");

            if (File.Exists(filePath))
            {
                MessageBox.Show("Ez a felhasználó már létezik!");
                return;
            }

            UserData newUser = new UserData();
            newUser.UserName = newUserName;

            string json = JsonSerializer.Serialize(newUser, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(filePath, json);

            cb_users.Items.Add(newUserName);
            cb_users.SelectedItem = newUserName;

            tb_newUser.Clear();

            MessageBox.Show("Felhasználó létrehozva.");
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (cb_users.SelectedItem == null)
            {
                MessageBox.Show("Válassz ki egy felhasználót!");
                return;
            }

            string selectedUser = cb_users.SelectedItem.ToString();
            string filePath = Path.Combine(usersFolder, selectedUser + ".json");

            if (!File.Exists(filePath))
            {
                MessageBox.Show("A felhasználó fájlja nem található!");
                return;
            }

            string json = File.ReadAllText(filePath);
            UserData user = JsonSerializer.Deserialize<UserData>(json);

            ToDoWindow todoWindow = new ToDoWindow(user, filePath);
            todoWindow.Show();

            this.Close();
        }
    }
}