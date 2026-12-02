using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Net;
using MySql.Data.MySqlClient;
using System.Data;
using TODO2000;
namespace to_do_wpf
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            HttpListener server = new HttpListener();
            server.Prefixes.Add("http://127.0.0.1:8888/connection/");

        }
        static string serverName = "localhost";
        static string userName = "root";
        static string dbname = "todo";
        static string port = "3306";
        static string password = "vika_17092007";
        public string ConnectionString = $"Server={serverName};Port={port};Database={dbname};User ID={userName};Password={password};AllowPublicKeyRetrieval=True;";

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            string password1 = pass.Password;
            string login1 = log.Text;
            string commandText = $"Select idUsers, Nickname, password , isadmin,isblocked from users where Nickname = '{login1}' and password = '{password1}'";
            MySqlConnection conn = new MySqlConnection(ConnectionString);
            conn.Open();
            MySqlDataAdapter mySqlDataAdapter = new MySqlDataAdapter(commandText,conn);
            DataTable dataTable = new DataTable();
            mySqlDataAdapter.Fill(dataTable);
            if (dataTable.Rows.Count > 0)
            {
                sbyte? adm = dataTable.Rows[0]["isadmin"] == DBNull.Value
                ? null
                : (sbyte)dataTable.Rows[0]["isadmin"];
                switch (adm) {
                    case 1:
                        
                        this.Hide();
                        break;
                    case 0:
                        Window1 window1 = new Window1();
                        window1.Show();
                        this.Hide();
                        break;
                    case null:
                        Window5 window5 = new Window5();
                        window5.Show();
                        this.Hide();
                        break;

                }
            }

        }
    }
}