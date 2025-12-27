using System.Windows;
using System.Windows.Controls;

namespace WpfApp1
{
    public partial class EditTrenirovkaWindow : Window
    {
        public Trenirovki Trenirovka { get; set; }

        public EditTrenirovkaWindow(Trenirovki trenirovka = null)
        {
            InitializeComponent();

            if (trenirovka == null)
            {
                Trenirovka = new Trenirovki();
                Title = "Добавление новой тренировки";
            }
            else
            {
                Trenirovka = trenirovka;
                Title = $"Редактирование: {trenirovka.Name}";
            }

            // Заполняем поля
            txtName.Text = Trenirovka.Name;
            txtOpis.Text = Trenirovka.Opis;
            txtExercises.Text = Trenirovka.Exercises;
            txtDuration.Text = Trenirovka.Duration.ToString();

            // Устанавливаем сложность
            foreach (ComboBoxItem item in cmbDifficulty.Items)
            {
                if (item.Content.ToString() == Trenirovka.Diff)
                {
                    cmbDifficulty.SelectedItem = item;
                    break;
                }
            }

            // Обработчики кнопок
            btnSave.Click += (s, e) => SaveTrenirovka();
            btnCancel.Click += (s, e) => DialogResult = false;
        }

        private void SaveTrenirovka()
        {
            // Проверка данных
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Введите название тренировки");
                return;
            }

            if (!int.TryParse(txtDuration.Text, out int duration) || duration <= 0)
            {
                MessageBox.Show("Введите корректную длительность (положительное число)");
                return;
            }

            // Сохраняем данные
            Trenirovka.Name = txtName.Text;
            Trenirovka.Opis = txtOpis.Text;
            Trenirovka.Exercises = txtExercises.Text;
            Trenirovka.Duration = duration;
            Trenirovka.Diff= (cmbDifficulty.SelectedItem as ComboBoxItem)?.Content.ToString();

            DialogResult = true;
            Close();
        }
    }
}