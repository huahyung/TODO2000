using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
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
    /// Логика взаимодействия для Window3.xaml
    /// </summary>
    public partial class Window3 : Window
    {
        public Window3()
        {
            InitializeComponent();
        }
        static string userNmae = "root";
        static string sever = "localhost";
        static string dbname = "todo";
        static string password = "vika_17092007";
        static string port = "3306";
        static string ConnectionString = $"Server={sever};Port={port};Database={dbname};User ID={userNmae};Password={password};AllowPublicKeyRetrieval=True;";


        private void DataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {


        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            UpdateGrid();
        }
        public void UpdateGrid()
        {
            using (MySqlConnection connection = new MySqlConnection(ConnectionString))
            {

                string command = $"Select * from users where isadmin = 0 or isadmin is null";


                connection.Open();
                using (MySqlCommand cmd = new MySqlCommand(command, connection))
                {
                    DataSet data = new DataSet();
                    MySqlDataAdapter dataAdapter = new MySqlDataAdapter(cmd);
                    dataAdapter.Fill(data, "users");
                    dt.ItemsSource = data.Tables["users"].DefaultView;

                }
                connection.Close();
            }
        }
        public class Users
        {
            public int  idUsers{ get; set; }
            public string Nickname { get; set; }
            public string Password { get; set; }
            public string TokenVers { get; set; }
            public bool isadmin { get; set; }
            public bool isblocked { get; set; }
        }

        private void CheckBox(object sender, RoutedEventArgs e)
        {

            CheckBox cb = (CheckBox)sender;
            int id = Convert.ToInt32(cb.Tag);
            using (MySqlConnection connection = new MySqlConnection(ConnectionString))
            {


                string command = $"Update todoitems set isadmin = 1 where  idUsers = {id}";


                connection.Open();
                MySqlCommand cmd = new MySqlCommand(command, connection);
                int num = cmd.ExecuteNonQuery();
                MessageBox.Show($"{num}");
                connection.Close();
            }

        }

        private void CheckBoxChanged1(object sender, RoutedEventArgs e)
        {

            CheckBox cb = (CheckBox)sender;
            int id = Convert.ToInt32(cb.Tag);
            using (MySqlConnection connection = new MySqlConnection(ConnectionString))
            {


                string command = $"Update todoitems set isadmin = 0 where  idUsers = {id}";


                connection.Open();
                MySqlCommand cmd = new MySqlCommand(command, connection);
                int num = cmd.ExecuteNonQuery();
                MessageBox.Show($"{num}");
                connection.Close();
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            DataRowView row = (DataRowView)dt.SelectedItem;
            int id = Convert.ToInt32(row[0]);

            using (MySqlConnection connection = new MySqlConnection(ConnectionString))
            {


                string command = $"DELETE FROM users WHERE idusers = {id};";


                connection.Open();
                MySqlCommand cmd = new MySqlCommand(command, connection);
                int num = cmd.ExecuteNonQuery();
                MessageBox.Show($"Удалено {num} ");
                connection.Close();
                UpdateGrid();
            }
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            Window4 window = new Window4();
            window.Show();
            UpdateGrid();
        }
        private void CheckBox_Checked(object sender, RoutedEventArgs e)
        {
            CheckBox cb = (CheckBox)sender;
            int id = Convert.ToInt32(cb.Tag);
            using (MySqlConnection connection = new MySqlConnection(ConnectionString))
            {


                string command = $"Update todoitems set isblocked = 1 where  idUsers = {id}";


                connection.Open();
                MySqlCommand cmd = new MySqlCommand(command, connection);
                int num = cmd.ExecuteNonQuery();
                MessageBox.Show($"{num}");
                connection.Close();
            }
        }

        private void CheckBox_Unchecked(object sender, RoutedEventArgs e)
        {
            CheckBox cb = (CheckBox)sender;
            int id = Convert.ToInt32(cb.Tag);
            using (MySqlConnection connection = new MySqlConnection(ConnectionString))
            {


                string command = $"Update todoitems set isblocked = 0 where  idUsers = {id}";


                connection.Open();
                MySqlCommand cmd = new MySqlCommand(command, connection);
                int num = cmd.ExecuteNonQuery();
                MessageBox.Show($"{num}");
                connection.Close();
            }
        }
    }
}
