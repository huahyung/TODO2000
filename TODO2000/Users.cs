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

    public class Users 
    {
        public int idUsers { get; set; }
        public string Nickname { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public bool IsBlocked { get; set; }
        public int TokenVers { get; set; }

        public ICollection<TodoItems> TodoItems { get; set; } = new List<TodoItems>();
    }
}
