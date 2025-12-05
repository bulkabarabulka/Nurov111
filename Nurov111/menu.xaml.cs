using Nurov111.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Nurov111
{
    /// <summary>
    /// Логика взаимодействия для menu.xaml
    /// </summary>
    public partial class menu : Window
    {
        private List<User> users = App.context.User.ToList();
        public menu()
        {
            InitializeComponent();
            DataListView.ItemsSource = users;
        }

        private void ClearFilterButton_Click(object sender, RoutedEventArgs e)
        {

        }

        private void ApplyFilterButton_Click(object sender, RoutedEventArgs e)
        {
            DataListView.ItemsSource = users.Where(u => u.Name.ToLower().Contains(FilterNameTextBox.Text.ToLower()) && u.Email.ToLower().Contains(FilterIdTextBox.Text.ToLower()));

        }
    }
}

