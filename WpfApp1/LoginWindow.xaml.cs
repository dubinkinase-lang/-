using System;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace WpfApp1
{
    public partial class LoginWindow : Window
    {
        public User CurrentUser { get; private set; }
        private bool _isRegisterMode = false;

        public LoginWindow()
        {
            InitializeComponent();
            UpdateModeUI(); // Начальное состояние — вход
        }

        private void UpdateModeUI()
        {
            if (_isRegisterMode)
            {
                lblTitle.Text = "Регистрация";
                lblFio.Visibility = Visibility.Visible;
                txtFio.Visibility = Visibility.Visible;
                btnLogin.Visibility = Visibility.Collapsed;
                btnRegister.Content = "Создать аккаунт";
                linkText.Text = "Уже есть аккаунт? Войти";
            }
            else
            {
                lblTitle.Text = "Вход в систему";
                lblFio.Visibility = Visibility.Collapsed;
                txtFio.Visibility = Visibility.Collapsed;
                btnLogin.Visibility = Visibility.Visible;
                btnRegister.Content = "Зарегистрироваться";
                linkText.Text = "Нет аккаунта? Зарегистрироваться";
            }
        }

        private void LinkSwitch_Click(object sender, RoutedEventArgs e)
        {
            _isRegisterMode = !_isRegisterMode;
            UpdateModeUI();
            txtMessage.Text = "";
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Password;

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                txtMessage.Text = "Введите email и пароль";
                return;
            }

            try
            {
                using (var db = new RpmprojectContext())
                {
                    // ВРЕМЕННО: сравниваем пароль напрямую (без хэша)
                    var user = db.Users
                        .FirstOrDefault(u => u.Email == email && u.Passw == password);

                    if (user == null)
                    {
                        txtMessage.Text = "Неверный email или пароль";
                        return;
                    }

                    CurrentUser = user;
                    DialogResult = true;
                    var window = new MainWindow(CurrentUser);
                    window.Show();
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                txtMessage.Text = "Ошибка подключения к БД: " + ex.Message;
            }
        }

        private void BtnRegister_Click(object sender, RoutedEventArgs e)
        {
            if (!_isRegisterMode)
            {
                // Если нажали "Зарегистрироваться" в режиме входа — переключаем режим
                _isRegisterMode = true;
                UpdateModeUI();
                return;
            }

            // Режим регистрации — создаём пользователя
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Password;
            string fio = txtFio.Text.Trim();

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password) || string.IsNullOrEmpty(fio))
            {
                txtMessage.Text = "Заполните все поля: ФИО, email и пароль";
                return;
            }

            try
            {
                using (var db = new RpmprojectContext())
                {
                    if (db.Users.Any(u => u.Email == email))
                    {
                        txtMessage.Text = "Пользователь с таким email уже существует";
                        return;
                    }

                    var newUser = new User
                    {
                        Email = email,
                        Passw = password,  // ВРЕМЕННО: без хэша
                        Fio = fio,
                        Role = "user",
                        RegDate = DateTime.Now
                    };

                    db.Users.Add(newUser);
                    db.SaveChanges();

                    txtMessage.Text = "Регистрация успешна! Входим...";
                    CurrentUser = newUser;
                    DialogResult = true;
                    Close();
                }
            }
            catch (Exception ex)
            {
                txtMessage.Text = "Ошибка: " + ex.Message;
            }
        }
    }
}