using System;
using System.Collections.Generic;

namespace WpfApp1
{
    public class Group
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int TrenerId { get; set; }

        // Навигация
        public User Trener { get; set; }
        public ICollection<UserGroup> UserGroups { get; set; } // Many-to-many
    }
}