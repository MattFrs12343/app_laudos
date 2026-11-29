using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SUBIR_LAUDOS
{
    public partial class crearClinicas : Form
    {
        public crearClinicas()
        {
            InitializeComponent();
        }

        public class MySqlHelper
        {
            private static string ConnectionString = "server=neurosp.ddns.net;user=jmloli88;password=jmloli88;database=neuro_sp;";

            public static MySqlConnection GetConnection()
            {
                return new MySqlConnection(ConnectionString);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            foreach (string linea in richTextBox1.Lines)
            {
                MySqlConnection conn = MySqlHelper.GetConnection();
                string Query = "INSERT INTO clinicas (NOMBRE) values('" + linea + "');";
                //This is  MySqlConnection here i have created the object and pass my connection string.
                //This is command class which will handle the query and connection object.
                MySqlCommand MyCommand2 = new MySqlCommand(Query, conn);
                MySqlDataReader MyReader2;
                conn.Open();
                MyReader2 = MyCommand2.ExecuteReader();     // Here our query will be executed and data saved into the database.
                //MessageBox.Show("Save Data");
                while (MyReader2.Read())
                {
                }
                conn.Close();


                WebRequest request = WebRequest.Create("ftp://neurosp.ddns.net:2121/" + linea);
                request.Method = WebRequestMethods.Ftp.MakeDirectory;
                request.Credentials = new NetworkCredential("jmloli88", "jmloli88");
                using (var response = (FtpWebResponse)request.GetResponse())
                {
                    Console.WriteLine(response.StatusCode);
                }

            }
        }
    }
}
