using DevExpress.XtraEditors;
using FirebaseAdmin;
using FirebaseAdmin.Auth;
using FirebaseAdmin.Messaging;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SUBIR_LAUDOS
{
    public partial class cambiarContrasena : Form
    {
        public cambiarContrasena()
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

        private async void simpleButton1_Click(object sender, EventArgs e)
        {

            if(textEdit1.Text == string.Empty)
            {
                XtraMessageBox.Show("A senha não pode ficar vazia.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if(textEdit1.Text != textEdit2.Text)
            {
                XtraMessageBox.Show("As senhas não correspondem. Verifique e tente novamente.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


            // Inicializa la app Firebase con la credencial de la clinica instalada
            FirebaseApp.Create(new AppOptions()
            {
                Credential = FirebaseConfigProvider.Credential,
            });

            string nuevaContraseña = textEdit1.Text;
            string uid = Form1.idUsuario;

            try
            {
                // Actualiza la contraseña del usuario
                await FirebaseAuth.DefaultInstance.UpdateUserAsync(new UserRecordArgs
                {
                    Password = nuevaContraseña,
                    Uid = uid
                });
                MessageBox.Show("Contraseña actualizada con éxito.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al actualizar la contraseña: {ex.Message}");
            }

        }
    }
}
