using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;


namespace WpfApp1.viewmodels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private ObservableCollection<Trenirovki> _trenirovki;
        private User _currentUser;

        public ObservableCollection<Trenirovki> Trenirovki
        {
            get => _trenirovki;
            set { _trenirovki = value; OnPropertyChanged(); }
        }

        public User CurrentUser
        {
            get => _currentUser;
            set { _currentUser = value; OnPropertyChanged(); }
        }

        // Простая команда для обновления
        public RelayCommand RefreshCommand { get; }



        private void LoadTrenirovki()
        {
            try
            {
                using (var db = new RpmprojectContext())
                {
                    Trenirovki = new ObservableCollection<Trenirovki>(db.Trenirovkis.ToList());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки: {ex.Message}");
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }

        // В классе MainViewModel добавь:

        private ObservableCollection<Progress> _userProgress;
        public ObservableCollection<Progress> UserProgress
        {
            get => _userProgress;
            set { _userProgress = value; OnPropertyChanged(); }
        }

        // Метод для загрузки прогресса пользователя
        private void LoadUserProgress()
        {
            if (CurrentUser == null || CurrentUser.Role != "user") return;

            try
            {
                using (var db = new RpmprojectContext())
                {
                    var progress = db.Progresses
                    .Where(p => p.UserId == CurrentUser.Id)
                    .ToList();

                    UserProgress = new ObservableCollection<Progress>(progress);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки прогресса: {ex.Message}");
            }
        }

        // Метод для отметки тренировки
        public void MarkTrenirovkaAsDone(int trenirovkaId, string status)
        {

            if (CurrentUser == null) return;

            try
            {
                using (var db = new RpmprojectContext())
                {
                    var existingProgress = db.Progresses
                        .FirstOrDefault(p => p.UserId == CurrentUser.Id && p.TrenirovkiId == trenirovkaId);

                    if (existingProgress == null)
                    {
                        // Создаем новую запись
                        var progress = new Progress
                        {
                            UserId = CurrentUser.Id,
                            TrenirovkiId = trenirovkaId,
                            Status = status,
                            MarkDate = DateTime.Now
                        };
                        db.Progresses.Add(progress);
                    }
                    else
                    {
                        // Обновляем существующую
                        existingProgress.Status = status;
                        existingProgress.MarkDate = DateTime.Now;
                    }

                    db.SaveChanges();

                    // Обновляем прогресс в UI
                    LoadUserProgress();
                    MessageBox.Show("Статус тренировки обновлен!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }

        
        }
        public RelayCommand ShowProgressCommand { get; }
        //public RelayCommand<Trenirovki> MarkAsDoneCommand { get; }
        //public RelayCommand<Trenirovki> MarkAsNotDoneCommand { get; }
        public MainViewModel()
        {

            RefreshCommand = new RelayCommand(_ => LoadTrenirovki());
            ShowProgressCommand = new RelayCommand(_ => ShowProgressWindow());
            //MarkAsDoneCommand = new RelayCommand<Trenirovki>(t => MarkTrenirovkaAsDone(t.Id, "выполнено"));
            //MarkAsNotDoneCommand = new RelayCommand<Trenirovki>(t => MarkTrenirovkaAsDone(t.Id, "не_выполнено"));
            //AddCommand = new RelayCommand(_ => AddTrenirovka());
            //EditCommand = new RelayCommand(_ => EditTrenirovka());
            //DeleteCommand = new RelayCommand(_ => DeleteTrenirovka());
            //SaveCommand = new RelayCommand(_ => SaveTrenirovka());
            LoadTrenirovki();
            LoadUserProgress();
        }// ← ДОБАВЬ ЭТУ СТРОКУ
            
        // Свойства для статистики
        public int CompletedCount => UserProgress?.Count(p => p.Status == "выполнено") ?? 0;
        public int NotCompletedCount => UserProgress?.Count(p => p.Status == "не_выполнено") ?? 0;
        public int TotalCount => UserProgress?.Count ?? 0;

        
        

        // Метод для показа окна прогресса
        private void ShowProgressWindow()
        {
            var progressWindow = new ProgressWindow(this);
            progressWindow.ShowDialog();
        }
    }
    
}