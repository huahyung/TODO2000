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

namespace TODO2000
{
    /// <summary>
    /// Логика взаимодействия для Window6.xaml
    /// </summary>
    public partial class Window6 : Window
    {
        public Window6()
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
            string a = name.Text;
            string c = pasww.Text;
            bool b = checlk.IsChecked.Value;
            bool d = checlk2.IsChecked.Value;

            using (MySqlConnection con = new MySqlConnection(ConnectionString))
            {
                con.Open();
                string command = $"Insert into users(nickname,password,isadmin,isblocked) values('{a}','{c}',{b},{d}) ";
                MySqlCommand mySqlCommand = new MySqlCommand(command, con);
                int num = mySqlCommand.ExecuteNonQuery();
                MessageBox.Show("Запись добавлена");
                Window5 window = new Window5();
                window.UpdateGrid();
                con.Close();
                this.Close();
            }
        }
    }
}
