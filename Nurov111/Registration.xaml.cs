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
    /// Логика взаимодействия для Registration.xaml
    /// </summary>
    public partial class Registration : Window
    {
        public Registration()
        {
            InitializeComponent();
        }
        private void Reg_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(usernameTb.Text) ||
                string.IsNullOrEmpty(passwordPb.Password))
            {
                MessageBox.Show("Заполните все данные!","Информация", MessageBoxButton.OK,MessageBoxImage.Information);
            }
            else
            {
                User user = new User()
                {
                    Name = usernameTb.Text,
                    RoleID = Convert.ToInt32(roltb.Text),
                    Email = emailtb.Text,
                    Phone = phonetb.Text,
                    Passwardy = passwordPb.Password,
                };
                App.context.User.Add(user);
                App.context.SaveChanges();
                menu main = new menu();
                main.Show();
                this.Close();
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            MainWindow mainWindow = new MainWindow();
            mainWindow.Show();
            this.Close();
        }
    }
}