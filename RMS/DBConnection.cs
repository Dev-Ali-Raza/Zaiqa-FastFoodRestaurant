using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RMS
{
    class DBConnection
    {
        public string MyConnection()
        {
            string con = @"Data Source=DESKTOP-6S1AT6S;Initial Catalog=RMS;Integrated Security=True";
            return con;
        }
    }
}
