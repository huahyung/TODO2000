using MySql.Data.MySqlClient;
using Org.BouncyCastle.Tls;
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
    /// Логика взаимодействия для Window1.xaml
    /// </summary>
    public partial class Window1 : Window
    {

        public Window1()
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

                string command = $"Select * from todoitems";


                connection.Open();
                using (MySqlCommand cmd = new MySqlCommand(command, connection))
                {
                    DataSet data = new DataSet();
                    MySqlDataAdapter dataAdapter = new MySqlDataAdapter(cmd);
                    dataAdapter.Fill(data, "todoitems");
                    dt.ItemsSource = data.Tables["todoitems"].DefaultView;

                }
                connection.Close();
            }
        }
        public class TodoItems
        {
            public int idToDoItems { get; set; }
            public int idUsers { get; set; }
            public string Title { get; set; } = string.Empty;
            public bool Iscompleted { get; set; }
            public DateTime TimeCreated { get; set; }
            public Users Users { get; set; } = null!;
        }

        private void CheckBox(object sender, RoutedEventArgs e)
        {

            CheckBox cb = (CheckBox)sender;
            int id = Convert.ToInt32(cb.Tag);
            using (MySqlConnection connection = new MySqlConnection(ConnectionString))
                {
                    

                    string command = $"Update todoitems set iscompleted = 1 where  idToDoItems = {id}";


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


                string command = $"Update todoitems set iscompleted = 0 where  idToDoItems = {id}";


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


                string command = $"DELETE FROM todoitems WHERE idToDoItems = {id};";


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
            Window2 window2 = new Window2();
            window2.ShowDialog();
            UpdateGrid();
        }
    }
}
