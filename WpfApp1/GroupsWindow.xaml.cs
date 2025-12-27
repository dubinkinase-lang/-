using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Microsoft.EntityFrameworkCore;

namespace WpfApp1
{
    public partial class GroupsWindow : Window
    {
        private RpmprojectContext _db;
        private User _currentUser;
        private Group _selectedGroup;

        public GroupsWindow(User currentUser)
        {
            InitializeComponent();
            _db = new RpmprojectContext();
            _currentUser = currentUser;

            LoadGroups();
            UpdateUIForRole();
        }

        private void LoadGroups()
        {
            List<Group> groups;

            if (_currentUser.Role == "trener")
            {
                // Тренер видит свои группы
                groups = _db.Groups
                    .Include(g => g.UserGroups)
                    .ThenInclude(ug => ug.User)
                    .Where(g => g.TrenerId == _currentUser.Id)
                    .ToList();
            }
            else
            {
                // Пользователь видит свои группы
                groups = _db.UserGroups
                    .Include(ug => ug.Group)
                    .Where(ug => ug.UserId == _currentUser.Id)
                    .Select(ug => ug.Group)
                    .ToList();
            }

            listGroups.ItemsSource = groups;
        }

        private void UpdateUIForRole()
        {
            if (_currentUser.Role == "trener")
            {
                btnAddGroup.Visibility = Visibility.Visible;
                btnAddUserToGroup.Visibility = Visibility.Visible;
                btnDeleteGroup.Visibility = Visibility.Visible;
            }
            else
            {
                btnAddGroup.Visibility = Visibility.Collapsed;
                btnAddUserToGroup.Visibility = Visibility.Collapsed;
                btnDeleteGroup.Visibility = Visibility.Collapsed;
            }
        }

        private void ListGroups_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            _selectedGroup = listGroups.SelectedItem as Group;
            if (_selectedGroup != null)
            {
                txtGroupName.Text = _selectedGroup.Name;
                // Показываем пользователей в группе
                var usersInGroup = _db.UserGroups
                    .Include(ug => ug.User)
                    .Where(ug => ug.GroupId == _selectedGroup.Id)
                    .Select(ug => ug.User.Fio)
                    .ToList();
                listUsersInGroup.ItemsSource = usersInGroup;
            }
        }

        private void BtnAddGroup_Click(object sender, RoutedEventArgs e)
        {
            if (_currentUser.Role != "trener") return;

            var newGroup = new Group
            {
                Name = "Новая группа",
                TrenerId = _currentUser.Id,
                //CreatedDate = DateTime.Now
            };

            _db.Groups.Add(newGroup);
            _db.SaveChanges();
            LoadGroups();
            MessageBox.Show("Группа добавлена!");
        }

        private void BtnDeleteGroup_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedGroup == null || _currentUser.Role != "trener") return;

            _db.Groups.Remove(_selectedGroup);
            _db.SaveChanges();
            LoadGroups();
            MessageBox.Show("Группа удалена!");
        }

        private void BtnAddUserToGroup_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedGroup == null || _currentUser.Role != "trener") return;

            // Для простоты: вводим ID пользователя
            string userIdStr = Microsoft.VisualBasic.Interaction.InputBox("Введите ID пользователя для добавления:");
            if (int.TryParse(userIdStr, out int userId))
            {
                if (!_db.Users.Any(u => u.Id == userId))
                {
                    MessageBox.Show("Пользователь не найден!");
                    return;
                }

                var userGroup = new UserGroup { UserId = userId, GroupId = _selectedGroup.Id };
                _db.UserGroups.Add(userGroup);
                _db.SaveChanges();
                LoadGroups();
                MessageBox.Show("Пользователь добавлен в группу!");
            }
        }
    }
}