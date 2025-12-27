using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace WpfApp1
{
    public partial class MainWindow : Window
    {
        private RpmprojectContext _db;
        private User _currentUser;
        private Trenirovki _selectedTrenirovka;

        public MainWindow(User currentUser)
        {
            InitializeComponent();
            _currentUser = currentUser;

            _db = new RpmprojectContext();

            if (_currentUser != null)
            {
                txtUserName.Text = _currentUser.Fio;
                txtUserRole.Text = _currentUser.Role == "trener" ? "Тренер" : "Пользователь";
            }

            LoadData();
            SetupEventHandlers();
            UpdateUIForUserRole();
        }

        private void LoadData()
        {
            // Просто берем первого пользователя для примера
            _currentUser = _db.Users.FirstOrDefault();
            
            if (_currentUser != null)
            {
                txtUserName.Text = _currentUser.Fio;
                txtUserRole.Text = _currentUser.Role;
            }
            
            // Загружаем тренировки
            listTrenirovki.ItemsSource = _db.Trenirovkis.ToList();
        }
        
        private void SetupEventHandlers()
        {
            btnRefresh.Click += (s, e) => LoadData();
            btnAdd.Click += (s, e) => AddTrenirovka();
            btnEdit.Click += (s, e) => EditTrenirovka();
            btnDelete.Click += (s, e) => DeleteTrenirovka();
            btnSave.Click += (s, e) => SaveTrenirovka();
            btnMarkDone.Click += (s, e) => MarkAsDone(true);
            btnMarkNotDone.Click += (s, e) => MarkAsDone(false);
        }
        
        private void ListTrenirovki_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            _selectedTrenirovka = listTrenirovki.SelectedItem as Trenirovki;
            
            if (_selectedTrenirovka != null)
            {
                // Заполняем форму данными выбранной тренировки
                txtName.Text = _selectedTrenirovka.Name;
                txtOpis.Text = _selectedTrenirovka.Opis;
                txtExercises.Text = _selectedTrenirovka.Exercises;
                txtDuration.Text = _selectedTrenirovka.Duration?.ToString();
                
                // Устанавливаем сложность
                foreach (ComboBoxItem item in cmbDifficulty.Items)
                {
                    if (item.Content.ToString() == _selectedTrenirovka.Diff)
                    {
                        cmbDifficulty.SelectedItem = item;
                        break;
                    }
                }
                
                txtTrenerId.Text = _selectedTrenirovka.TrenerId.ToString();
            }
        }
        
        private void AddTrenirovka()
        {
            // Проверяем, что пользователь - тренер
            if (_currentUser?.Role != "trener")
            {
                MessageBox.Show("Только тренер может добавлять тренировки");
                return;
            }
            
            // Создаем новую тренировку
            var newTrenirovka = new Trenirovki
            {
                Name = "Новая тренировка",
                Opis = "Описание",
                Exercises = "Упражнения",
                Duration = 30,
                Diff = "beginner",
                TrenerId = _currentUser.Id,
                CrDate = DateTime.Now
            };
            
            _db.Trenirovkis.Add(newTrenirovka);
            _db.SaveChanges();
            
            // Обновляем список
            LoadData();
            
            // Выделяем новую тренировку
            listTrenirovki.SelectedItem = newTrenirovka;
            
            MessageBox.Show("Тренировка добавлена!");
        }
        
        private void EditTrenirovka()
        {
            if (_selectedTrenirovka == null)
            {
                MessageBox.Show("Выберите тренировку для редактирования");
                return;
            }
            
            if (_currentUser?.Role != "trener")
            {
                MessageBox.Show("Только тренер может редактировать тренировки");
                return;
            }
            
            // Обновляем данные тренировки
            _selectedTrenirovka.Name = txtName.Text;
            _selectedTrenirovka.Opis = txtOpis.Text;
            _selectedTrenirovka.Exercises = txtExercises.Text;
            
            if (int.TryParse(txtDuration.Text, out int duration))
            {
                _selectedTrenirovka.Duration = duration;
            }
            
            _selectedTrenirovka.Diff = (cmbDifficulty.SelectedItem as ComboBoxItem)?.Content.ToString();
            
            _db.SaveChanges();
            
            // Обновляем список
            listTrenirovki.Items.Refresh();
            
            MessageBox.Show("Изменения сохранены!");
        }
        
        private void DeleteTrenirovka()
        {
            if (_selectedTrenirovka == null)
            {
                MessageBox.Show("Выберите тренировку для удаления");
                return;
            }
            
            if (_currentUser?.Role != "trener")
            {
                MessageBox.Show("Только тренер может удалять тренировки");
                return;
            }
            
            var result = MessageBox.Show($"Удалить тренировку '{_selectedTrenirovka.Name}'?", 
                "Подтверждение", MessageBoxButton.YesNo);
            
            if (result == MessageBoxResult.Yes)
            {
                _db.Trenirovkis.Remove(_selectedTrenirovka);
                _db.SaveChanges();
                
                // Обновляем список
                LoadData();
                
                // Очищаем форму
                ClearForm();
                
                MessageBox.Show("Тренировка удалена!");
            }
        }
        
        private void SaveTrenirovka()
        {
            // Если есть выбранная тренировка - сохраняем изменения
            if (_selectedTrenirovka != null)
            {
                EditTrenirovka();
            }
            else
            {
                AddTrenirovka();
            }
        }
        
        private void MarkAsDone(bool isDone)
        {
            if (_selectedTrenirovka == null || _currentUser == null)
            {
                MessageBox.Show("Выберите тренировку");
                return;
            }
            
            if (_currentUser.Role != "user")
            {
                MessageBox.Show("Только пользователь может отмечать выполнение");
                return;
            }
            
            // Проверяем, есть ли уже запись о прогрессе
            var progress = _db.Progresses
                .FirstOrDefault(p => p.UserId == _currentUser.Id && 
                                    p.TrenirovkiId == _selectedTrenirovka.Id);
            
            string status = isDone ? "выполнено" : "не_выполнено";
            
            if (progress == null)
            {
                // Создаем новую запись
                progress = new Progress
                {
                    UserId = _currentUser.Id,
                    TrenirovkiId = _selectedTrenirovka.Id,
                    Status = status,
                    MarkDate = DateTime.Now
                };
                _db.Progresses.Add(progress);
            }
            else
            {
                // Обновляем существующую
                progress.Status = status;
                progress.MarkDate = DateTime.Now;
            }
            
            _db.SaveChanges();
            
            MessageBox.Show($"Тренировка отмечена как {status}!");
        }
        
        private void UpdateUIForUserRole()
        {
            if (_currentUser == null) return;
            
            // Показываем/скрываем кнопки в зависимости от роли
            if (_currentUser.Role == "trener")
            {
                // Тренеру показываем кнопки редактирования
                btnAdd.Visibility = Visibility.Visible;
                btnEdit.Visibility = Visibility.Visible;
                btnDelete.Visibility = Visibility.Visible;
                userButtonsPanel.Visibility = Visibility.Collapsed;
            }
            else if (_currentUser.Role == "user")
            {
                // Пользователю показываем кнопки отметки
                btnAdd.Visibility = Visibility.Collapsed;
                btnEdit.Visibility = Visibility.Collapsed;
                btnDelete.Visibility = Visibility.Collapsed;
                userButtonsPanel.Visibility = Visibility.Visible;
            }
        }
        
        private void ClearForm()
        {
            txtName.Text = "";
            txtOpis.Text = "";
            txtExercises.Text = "";
            txtDuration.Text = "";
            txtTrenerId.Text = "";
            cmbDifficulty.SelectedIndex = -1;
            _selectedTrenirovka = null;
        }

        private void grou(object sender, RoutedEventArgs e)
        {
            GroupsWindow groupsWindow = new GroupsWindow(_currentUser);
            groupsWindow.ShowDialog();
        }

    }
}