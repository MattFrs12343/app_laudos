using DevExpress.XtraBars;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using DevExpress.XtraEditors.Repository;
using DevExpress.Utils.CommonDialogs;
using DevExpress.XtraEditors;
using Mysqlx.Crud;
using System.Net;
using System.IO;
using Microsoft.Office.Interop.Word;
using System.Runtime.InteropServices;
using Google.Cloud.Firestore;
using Google.Cloud.Firestore.V1;
using DevExpress.Xpo.DB.Helpers;

namespace SUBIR_LAUDOS
{
    public partial class editarLaudo : DevExpress.XtraBars.Ribbon.RibbonForm
    {
        private static FirestoreDb db;

        public editarLaudo()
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

        private async void editarLaudo_Load(object sender, EventArgs e)
        {
            textEditClinica.Properties.DataSource = Dashboard.dataSetClinica.Tables[0];
            textEditClinica.Properties.ValueMember = "ID";
            textEditClinica.Properties.DisplayMember = "NOMBRE";            
            textEditClinica.Properties.PopulateColumns();
            textEditClinica.Properties.Columns[0].Visible = false;

            textEditEstudio.Properties.DataSource = Dashboard.dataSetEstudios2.Tables[0];
            textEditEstudio.Properties.ValueMember = "ID";
            textEditEstudio.Properties.DisplayMember = "NOMBRE_ESTUDIO";
            textEditEstudio.Properties.PopulateColumns();
            textEditEstudio.Properties.Columns[0].Visible = false;


            // Inicializa Firestore con la credencial de la clinica instalada
            var builder = new FirestoreClientBuilder { Credential = FirebaseConfigProvider.Credential };
            db = FirestoreDb.Create(FirebaseConfigProvider.ProjectId, builder.Build());

            DataSet resultados = await QueryLaudosPorNombreCreador(Form1.nombreUsuario);

            gridControl1.DataSource = resultados.Tables[0];
            gridView1.Columns["ID"].Visible = false;
            //comboBoxClinica.DataSource = dataSet.Tables[0];




            gridView1.Columns[1].Caption = "NOME";
            gridView1.Columns[2].Caption = "DOCUMENTO";
            gridView1.Columns[3].Caption = "DATA DO EXAMEN";
            gridView1.Columns[4].Caption = "CLINICA";
        }

        private void gridView1_SelectionChanged(object sender, DevExpress.Data.SelectionChangedEventArgs e)
        {
            textEditNombres.Text = gridView1.GetFocusedRowCellValue("NOMBRES").ToString();
            textEditDocumento.Text = gridView1.GetFocusedRowCellValue("DOCUMENTO").ToString();
            textEditFechaEstudio.Text = gridView1.GetFocusedRowCellValue("FECHA_ESTUDIO").ToString();
            textEditClinica.Text = gridView1.GetFocusedRowCellValue("NOMBRE").ToString();
            textEditEstudio.Text = gridView1.GetFocusedRowCellValue("NOMBRE_ESTUDIO").ToString();
        }

        private void simpleButton1_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                string rutaArchivo = openFileDialog1.FileName;
                labelRutaArchivo.Text = rutaArchivo;
                labelRutaArchivo.Visible = true;
            }           
        }

        string converitrDocxAPdf()
        {
            
            // Initialize Word application
            Microsoft.Office.Interop.Word.Application wordApp = new Microsoft.Office.Interop.Word.Application();
            wordApp.Visible = false;

            // Open Word document
            Microsoft.Office.Interop.Word.Document wordDoc = wordApp.Documents.Open(openFileDialog1.FileName);            
            string nombrepdf = gridView1.GetFocusedRowCellValue("ID").ToString() + ".pdf";

            string soloCarpeta = Path.GetDirectoryName(openFileDialog1.FileName);
            // Save as PDF
            wordDoc.ExportAsFixedFormat(soloCarpeta + "\\" + nombrepdf, WdExportFormat.wdExportFormatPDF);

            // Close Word document and application
            wordDoc.Close();
            wordApp.Quit();

            // Release COM objects
            Marshal.ReleaseComObject(wordDoc);
            Marshal.ReleaseComObject(wordApp);

            return soloCarpeta + "\\" + nombrepdf;

        }

        private void barButtonItem1_ItemClick(object sender, ItemClickEventArgs e)
        {
            

            DialogResult respuesta = XtraMessageBox.Show("Está seguro que desea guardar los cambios?", "Guardar cambios", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (respuesta == DialogResult.No)
            {
                return;
            }


            using (MySqlConnection conn = MySqlHelper.GetConnection())
            {
                conn.Open();
                MySqlCommand cmd = new MySqlCommand("UPDATE laudos SET ID_CLINICA = " + textEditClinica.EditValue + ", NOMBRES = '" + textEditNombres.Text + "', DOCUMENTO = '" + textEditDocumento.Text + "', FECHA_ESTUDIO = '" + textEditFechaEstudio.Text + "', TIPO_ESTUDIO = '" + textEditEstudio.EditValue + "'  WHERE ID = " + gridView1.GetFocusedRowCellValue("ID").ToString(), conn);
                cmd.ExecuteNonQuery();       
                conn.Close();
            }  
            
            if (labelRutaArchivo.Text != "Sin ruta")
            {
                int archivo_remoto = int.Parse(gridView1.GetFocusedRowCellValue("ID").ToString());                
                string servidorFTP = "ftp://neurosp.ddns.net:2121/" + textEditClinica.Text + "/";
                string ftpUserName = "jmloli88";
                string ftpPassword = "jmloli88";

                try
                {
                    using (var client = new WebClient())
                    {
                        string archivoLocal = converitrDocxAPdf();
                        client.Credentials = new NetworkCredential(ftpUserName, ftpPassword);
                        client.UploadFile(new Uri (servidorFTP + archivo_remoto.ToString() + ".pdf"), "STOR", archivoLocal);
                        File.Delete(archivoLocal);
                    }
                }
                catch (Exception ex)
                {
                    throw ex;

                }
            }

            XtraMessageBox.Show("Laudo actualizado correctamente en el servidor.", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void openFileDialog1_FileOk(object sender, CancelEventArgs e)
        {

        }

        private async void button1_Click(object sender, EventArgs e)
        {
            
        }

        public async Task<DataSet>QueryLaudosPorNombreCreador(string nombreCreador)
        {


            // Crear un DataSet y un DataTable para almacenar los datos
            DataSet dataSet = new DataSet();
            System.Data.DataTable dataTable = new System.Data.DataTable("Laudos");

            // Definir columnas del DataTable
            dataTable.Columns.Add("ID", typeof(string));
            dataTable.Columns.Add("NOMBRES", typeof(string));
            dataTable.Columns.Add("DOCUMENTO", typeof(string));
            dataTable.Columns.Add("FECHA_ESTUDIO", typeof(DateTime));
            dataTable.Columns.Add("NOMBRE", typeof(string));
            dataTable.Columns.Add("NOMBRE_ESTUDIO", typeof(string));

            // Añadir el DataTable al DataSet
            dataSet.Tables.Add(dataTable);


            // Caché para almacenar clínicas y tipos de estudios
            var clinicasCache = new Dictionary<string, string>();
            var tiposEstudiosCache = new Dictionary<string, string>();

            // Cargar las colecciones CLINICAS y TIPOS_ESTUDIOS en paralelo
            Task<QuerySnapshot> clinicasTask = db.Collection("CLINICAS").GetSnapshotAsync();
            Task<QuerySnapshot> tiposEstudiosTask = db.Collection("TIPOS_ESTUDIOS").GetSnapshotAsync();
            await System.Threading.Tasks.Task.WhenAll(clinicasTask, tiposEstudiosTask);

            // Procesar resultados de CLINICAS y llenar caché
            foreach (var clinicaDoc in clinicasTask.Result.Documents)
            {
                clinicasCache[clinicaDoc.Id] = clinicaDoc.GetValue<string>("NOMBRE");
            }

            // Procesar resultados de TIPOS_ESTUDIOS y llenar caché
            foreach (var tipoEstudioDoc in tiposEstudiosTask.Result.Documents)
            {
                var id = tipoEstudioDoc.GetValue<int>("ID");
                var nombreEstudio = tipoEstudioDoc.GetValue<string>("NOMBRE_ESTUDIO");
                tiposEstudiosCache[id.ToString()] = nombreEstudio;
            }

            // Consulta en LAUDOS
            Google.Cloud.Firestore.Query laudosQuery = db.Collection("LAUDOS").WhereEqualTo("NOMBRE_CREADOR", nombreCreador);
            QuerySnapshot laudosSnapshot = await laudosQuery.GetSnapshotAsync();

            // Procesar los documentos de la consulta de LAUDOS
            foreach (DocumentSnapshot laudoDoc in laudosSnapshot.Documents)
            {
                if (laudoDoc.Exists)
                {
                    string idLaudo = laudoDoc.Id;
                    string nombres = laudoDoc.GetValue<string>("NOMBRES");
                    string documento = laudoDoc.GetValue<string>("DOCUMENTO");
                    DateTime fechaEstudio = DateTime.Parse(laudoDoc.GetValue<string>("FECHA_ESTUDIO"));
                    string idClinica = laudoDoc.GetValue<string>("ID_CLINICA");
                    string tipoEstudio = laudoDoc.GetValue<string>("TIPO_ESTUDIO");

                    // Obtener nombre de clínica desde el caché
                    string nombreClinica = clinicasCache.ContainsKey(idClinica) ? clinicasCache[idClinica] : "Clínica desconocida";

                    // Obtener nombre de estudio desde el caché
                    string nombreEstudio = tiposEstudiosCache.ContainsKey(tipoEstudio) ? tiposEstudiosCache[tipoEstudio] : "Estudio desconocido";

                    // Agregar los datos al DataTable
                    dataTable.Rows.Add(idLaudo, nombres, documento, fechaEstudio, nombreClinica, nombreEstudio);
                }
            }
            return dataSet;
        }

        private void ribbon_Click(object sender, EventArgs e)
        {

        }
    }
}