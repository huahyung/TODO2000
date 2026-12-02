using MySql.Data.MySqlClient;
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

namespace to_do_wpf
{
    /// <summary>
    /// Логика взаимодействия для Window2.xaml
    /// </summary>
    public partial class Window2 : Window
    {
        public Window2()
        {
            InitializeComponent();
        }
        static string servername = "localhost";
        static string password = "vika_17092007";
        static string port = "3306";
        static string dbname = "todo";
        static string username = "root";
        static string ConnectionString = $"Server={servername};Port={port};Database={dbname};User ID={username};Password={password};AllowPublicKeyRetrieval=True;";
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            string a = deal.Text;
            bool b = checlk.IsChecked.Value;
            DateTime dt = date.SelectedDate.Value ;
            string mysqlDate = dt.ToString("yyyy-MM-dd");
            using (MySqlConnection con = new MySqlConnection(ConnectionString)) { 
                con.Open();
                string command = $"Insert into todoitems(title,iscompleted,timecreated) values('{a}',{b},'{mysqlDate}') "; 
                MySqlCommand mySqlCommand = new MySqlCommand(command,con);
                int num = mySqlCommand.ExecuteNonQuery();
                MessageBox.Show("Запись добавлена");
                Window1 window = new Window1();
                window.UpdateGrid();
                con.Close();   
                this.Close();
            }
        }
    }
}
