using Nurov111.Model;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;

namespace Nurov111
{
    /// <summary>
    /// Логика взаимодействия для App.xaml
    /// </summary>
    public partial class App : Application
    {
        public static NurovGreenPlaceEntities1 context = new NurovGreenPlaceEntities1();
        public static User CurrentUser { get;  set; }
    }
}
