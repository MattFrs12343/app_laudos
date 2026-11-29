using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

using AutoUpdaterDotNET;
using System.Reflection;
using System.IO;
using Firebase.Auth;
using DevExpress.XtraSplashScreen;

namespace SUBIR_LAUDOS
{
    public partial class Form1 : Form
    {
        [DllImport("Gdi32.dll", EntryPoint = "CreateRoundRectRgn")]
        private static extern IntPtr CreateRoundRectRgn
       (
           int nLeftRect,     // x-coordinate of upper-left corner
           int nTopRect,      // y-coordinate of upper-left corner
           int nRightRect,    // x-coordinate of lower-right corner
           int nBottomRect,   // y-coordinate of lower-right corner
           int nWidthEllipse, // width of ellipse
           int nHeightEllipse // height of ellipse
       );

        public static string nombreUsuario = "";
        public static string idUsuario = "";
        public Form1()
        {
            InitializeComponent();
            this.FormBorderStyle = FormBorderStyle.None;
            Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, Width, Height, 20, 20));
        }

        public class Usuario
        {
            public string UsuarioNombre { get; set; }
            public string Contrasena { get; set; }
        }

        public class MySqlHelper
        {
            private static string ConnectionString = "server=neurosp.ddns.net;user=jmloli88;password=jmloli88;database=neuro_sp;";

            public static MySqlConnection GetConnection()
            {
                return new MySqlConnection(ConnectionString);
            }
        }

        public class LoginService
        {
            public async Task<bool> IniciarSesionAsync(Usuario usuario)
            {
                try
                {
                    var authProvider = new FirebaseAuthProvider(new FirebaseConfig(FirebaseConfigProvider.WebApiKey));
                    var auth = await authProvider.SignInWithEmailAndPasswordAsync(usuario.UsuarioNombre, usuario.Contrasena);                    
                    return true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al iniciar sesión: {ex.Message}");
                    return false;
                }

            }
        }



        private void Form1_Load(object sender, EventArgs e)
        {

            if (File.Exists("cuenta.cfg"))
            {

                string [] lineas = File.ReadAllLines("cuenta.cfg");
                textBoxNombreUsuario.Text = lineas[0];
                textBoxPassword.Text = lineas[1];

                
            }
           


            labelVersion.Text = "Version: " + Assembly.GetEntryAssembly().GetName().Version;
            AutoUpdater.Mandatory = true;
            AutoUpdater.UpdateMode = AutoUpdaterDotNET.Mode.Forced;
            AutoUpdater.AppTitle = "'NeuroSP Sistema de Laudos'";
            AutoUpdater.Start("http://neurosp.ddns.net:8081/UPDATES_NSP/AutoUpdater.xml");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            
            
        }

        private async void simpleButton1_Click(object sender, EventArgs e)
        {
            if(checkBoxGuardarDatos.Checked)
            {
                string[] datos = { textBoxNombreUsuario.Text, textBoxPassword.Text};
                File.WriteAllLines("cuenta.cfg", datos);
            }

            bool resultado = false;
            Usuario usuario = new Usuario();
            usuario.UsuarioNombre = textBoxNombreUsuario.Text;
            usuario.Contrasena = textBoxPassword.Text;            

            // CON ESTA LINEA EN LUGAR DE USAR splashScreenManager1.ShowWaitForm() SE PUEDE BLOQUEAR LA VENTANA DE ATRAS MIENTRAS SE MUESTRA EL CUADRO DE ESPERA
            SplashScreenManager.ShowForm(this, typeof(WaitForm1), true, true, SplashFormStartPosition.Default, new Point(0, 0), ParentFormState.Locked);

            try
            {
                var authProvider = new FirebaseAuthProvider(new FirebaseConfig(FirebaseConfigProvider.WebApiKey));
                var auth = await authProvider.SignInWithEmailAndPasswordAsync(usuario.UsuarioNombre, usuario.Contrasena);
                nombreUsuario = auth.User.DisplayName;
                idUsuario = auth.User.LocalId;
                resultado = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al iniciar sesión: {ex.Message}");
                resultado = false;
            }

            SplashScreenManager.CloseForm();
            

            if (resultado)
            {
                Dashboard dashboard = new Dashboard();
                this.Hide();
                dashboard.ShowDialog();
                this.Show();
                Application.Exit();
            }
        }

        private void simpleButton2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

    }
}
