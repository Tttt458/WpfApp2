using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace WpfApp2
{
    public partial class MainWindow : Window
    {
        private Dictionary<string, User> users = new Dictionary<string, User>
        {
            { "admin", new User("Администратор", "admin", "admin123", UserRole.Admin) },
            { "manager", new User("Менеджер Иванов", "manager", "manager123", UserRole.Manager) },
            { "user", new User("Пользователь Петров", "user", "user123", UserRole.User) }
        };

        public MainWindow()
        {
            InitializeComponent();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Password;

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                ShowError("Введите логин и пароль");
                return;
            }

            if (users.ContainsKey(login) && users[login].Password == password)
            {
                User currentUser = users[login];
                OpenUserWindow(currentUser);
            }
            else
            {
                ShowError("Неверный логин или пароль");
            }
        }

        private void ShowError(string message)
        {
            txtError.Text = message;
            txtError.Visibility = Visibility.Visible;
        }

        private void OpenUserWindow(User user)
        {
            Window userWindow;

            switch (user.Role)
            {
                case UserRole.Admin:
                    userWindow = new AdminWindow(user);
                    break;
                case UserRole.Manager:
                    userWindow = new ManagerWindow(user);
                    break;
                case UserRole.User:
                    userWindow = new UserWindow(user);
                    break;
                default:
                    userWindow = new UserWindow(user);
                    break;
            }

            userWindow.Show();
            this.Hide();
        }
    }

    public class User
    {
        public string FullName { get; set; }
        public string Login { get; set; }
        public string Password { get; set; }
        public UserRole Role { get; set; }

        public User(string fullName, string login, string password, UserRole role)
        {
            FullName = fullName;
            Login = login;
            Password = password;
            Role = role;
        }
    }

    public enum UserRole
    {
        Admin,
        Manager,
        User
    }


    public class BaseWindow : Window
    {
        protected User currentUser;

        public BaseWindow(User user, string title)
        {
            currentUser = user;
            Width = 600;
            Height = 400;
            WindowStartupLocation = WindowStartupLocation.CenterScreen;
            Title = title;

            // Создаем основной контейнер
            DockPanel mainPanel = new DockPanel();

            // Создаем верхнюю панель с кнопками
            StackPanel topPanel = new StackPanel();
            topPanel.Orientation = Orientation.Horizontal;
            topPanel.HorizontalAlignment = HorizontalAlignment.Right;
            topPanel.Margin = new Thickness(10);

            Button personalBtn = new Button();
            personalBtn.Content = "Личный кабинет";
            personalBtn.Margin = new Thickness(0, 0, 10, 0);
            personalBtn.Click += PersonalCabinetBtn_Click;

            Button logoutBtn = new Button();
            logoutBtn.Content = "Выйти";
            logoutBtn.Click += LogoutBtn_Click;

            topPanel.Children.Add(personalBtn);
            topPanel.Children.Add(logoutBtn);

            DockPanel.SetDock(topPanel, Dock.Top);
            mainPanel.Children.Add(topPanel);

            // Создаем контент
            StackPanel contentPanel = new StackPanel();
            contentPanel.Margin = new Thickness(20);

            TextBlock welcomeText = new TextBlock();
            welcomeText.Text = $"Добро пожаловать, {user.FullName}!";
            welcomeText.FontSize = 18;
            welcomeText.FontWeight = FontWeights.Bold;
            welcomeText.Margin = new Thickness(0, 0, 0, 20);

            contentPanel.Children.Add(welcomeText);

            mainPanel.Children.Add(contentPanel);
            Content = mainPanel;
        }

        protected virtual void PersonalCabinetBtn_Click(object sender, RoutedEventArgs e)
        {
            PersonalCabinetWindow personalCabinet = new PersonalCabinetWindow(currentUser);
            personalCabinet.Owner = this;
            personalCabinet.ShowDialog();
        }

        protected virtual void LogoutBtn_Click(object sender, RoutedEventArgs e)
        {
            MainWindow mainWindow = new MainWindow();
            mainWindow.Show();
            this.Close();
        }
    }

    // Окно администратора
    public class AdminWindow : BaseWindow
    {
        public AdminWindow(User user) : base(user, "Панель администратора")
        {
            AddAdminContent();
        }

        private void AddAdminContent()
        {
            var mainPanel = (DockPanel)Content;
            var contentPanel = (StackPanel)mainPanel.Children[1];

            TextBlock featuresText = new TextBlock();
            featuresText.Text = "Доступные функции:\n• Настройка системы\n• Просмотр логов\n• Администрирование БД\n• Управление пользователями";
            featuresText.FontSize = 14;
            featuresText.TextWrapping = TextWrapping.Wrap;

            contentPanel.Children.Add(featuresText);
        }
    }

    // Окно менеджера
    public class ManagerWindow : BaseWindow
    {
        public ManagerWindow(User user) : base(user, "Панель менеджера")
        {
            AddManagerContent();
        }

        private void AddManagerContent()
        {
            var mainPanel = (DockPanel)Content;
            var contentPanel = (StackPanel)mainPanel.Children[1];

            TextBlock featuresText = new TextBlock();
            featuresText.Text = "Доступные функции:\n• Управление заказами\n• Работа с клиентами\n• Формирование отчетов\n• Аналитика продаж";
            featuresText.FontSize = 14;
            featuresText.TextWrapping = TextWrapping.Wrap;

            contentPanel.Children.Add(featuresText);
        }
    }

    // Окно обычного пользователя
    public class UserWindow : BaseWindow
    {
        public UserWindow(User user) : base(user, "Личный кабинет")
        {
            AddUserContent();
        }

        private void AddUserContent()
        {
            var mainPanel = (DockPanel)Content;
            var contentPanel = (StackPanel)mainPanel.Children[1];

            TextBlock featuresText = new TextBlock();
            featuresText.Text = "Доступные функции:\n• Просмотр личных данных\n• История заказов\n• Настройки профиля\n• Обратная связь";
            featuresText.FontSize = 14;
            featuresText.TextWrapping = TextWrapping.Wrap;

            contentPanel.Children.Add(featuresText);
        }
    }

    // Окно личного кабинета
    public class PersonalCabinetWindow : Window
    {
        public PersonalCabinetWindow(User user)
        {
            Width = 400;
            Height = 300;
            WindowStartupLocation = WindowStartupLocation.CenterOwner;
            Title = "Личный кабинет";
            ResizeMode = ResizeMode.NoResize;

            StackPanel mainPanel = new StackPanel();
            mainPanel.Margin = new Thickness(20);

            TextBlock title = new TextBlock();
            title.Text = "Личный кабинет";
            title.FontSize = 18;
            title.FontWeight = FontWeights.Bold;
            title.Margin = new Thickness(0, 0, 0, 20);
            title.HorizontalAlignment = HorizontalAlignment.Center;

            StackPanel infoPanel = new StackPanel();
            infoPanel.Margin = new Thickness(0, 0, 0, 20);

            AddInfoLine(infoPanel, "Полное имя:", user.FullName);
            AddInfoLine(infoPanel, "Логин:", user.Login);
            AddInfoLine(infoPanel, "Пароль:", user.Password);
            AddInfoLine(infoPanel, "Роль:", user.Role.ToString());

            Button closeButton = new Button();
            closeButton.Content = "Закрыть";
            closeButton.Width = 100;
            closeButton.HorizontalAlignment = HorizontalAlignment.Center;
            closeButton.Click += (s, e) => this.Close();

            mainPanel.Children.Add(title);
            mainPanel.Children.Add(infoPanel);
            mainPanel.Children.Add(closeButton);

            Content = mainPanel;
        }

        private void AddInfoLine(StackPanel panel, string label, string value)
        {
            StackPanel linePanel = new StackPanel();
            linePanel.Orientation = Orientation.Horizontal;
            linePanel.Margin = new Thickness(0, 0, 0, 5);

            TextBlock labelText = new TextBlock();
            labelText.Text = label;
            labelText.FontWeight = FontWeights.Bold;
            labelText.Width = 100;

            TextBlock valueText = new TextBlock();
            valueText.Text = value;

            linePanel.Children.Add(labelText);
            linePanel.Children.Add(valueText);
            panel.Children.Add(linePanel);
        }
    }
}