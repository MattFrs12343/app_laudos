using DevExpress.Pdf;
using DevExpress.XtraEditors;
using DevExpress.XtraRichEdit;
using DevExpress.XtraSplashScreen;
using Google.Cloud.Firestore;
using Google.Cloud.Storage.V1;
using Microsoft.Office.Interop.Word;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows.Forms;
using DataTable = System.Data.DataTable;
using Document = Microsoft.Office.Interop.Word.Document;
using Task = System.Threading.Tasks.Task;


namespace SUBIR_LAUDOS
{
    public partial class Dashboard : DevExpress.XtraBars.Ribbon.RibbonForm
    {
        #region Constants and Fields
        private const string NTP_SERVER = "time.windows.com";
        private const string FTP_SERVER = "ftp://neurosp.ddns.net:2121/";
        private const string FTP_USERNAME = "jmloli88";
        private const string FTP_PASSWORD = "jmloli88";

        // Fields
        public string idClinicaSeleccionada;
        public string idEstudioSeleccionado;
        public string idClinicaSeleccionada2;
        public string idEstudioSeleccionado2;
        public static DataSet dataSetClinica = new DataSet();
        public static DataSet dataSetEstudios2 = new DataSet();
        string[] rutaArchivo;
        public static int totalLaudosSubidos;
        public string nombreLaudoLote;
        public string documentoLaudoLote;

        private FirestoreDb db;
        private FirestoreDb _firestoreDb;
        public string localFilePath;
        #endregion

        #region Constructor and Initialization
        public Dashboard()
        {
            InitializeComponent();
        }

        private async void Dashboard_Load(object sender, EventArgs e)
        {
            SplashScreenManager.ShowForm(this, typeof(WaitForm1), true, true, SplashFormStartPosition.Default, new System.Drawing.Point(0, 0), ParentFormState.Locked);

            InitializeUI();
            await InitializeFirestore();
            await LoadClinicsData();
            await LoadStudyTypesData();

            SplashScreenManager.CloseForm();
        }

        private void InitializeUI()
        {
            xtraTabControl1.SelectedTabPageIndex = 1;
            xtraTabControl1.TabPages[0].PageEnabled = false;
            xtraTabControl1.TabPages[0].PageVisible = false;
            label1.Text = "Usuario atual: " + Form1.nombreUsuario;

            if (Form1.nombreUsuario == "Jose Mario Frias Vargas")
            {
                barButtonItem6.Enabled = true;
            }
        }

        private async Task InitializeFirestore()
        {
            db = new FirestoreDbBuilder
            {
                ProjectId = FirebaseConfigProvider.ProjectId,
                Credential = FirebaseConfigProvider.Credential
            }.Build();

        }

        private async Task LoadClinicsData()
        {
            try
            {
                var collection = db.Collection("CLINICAS");
                var snapshot = await collection.GetSnapshotAsync();
                var items = ExtractClinicsList(snapshot);

                ConfigureClinicComboBoxes(items);
                dataSetClinica = CreateDataSet(items, "ID", "NOMBRE");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar datos: {ex.Message}");
            }
        }

        private async Task LoadStudyTypesData()
        {
            try
            {
                var collection = db.Collection("TIPOS_ESTUDIOS");
                var snapshot = await collection.GetSnapshotAsync();
                var items = ExtractStudyTypesList(snapshot);

                ConfigureStudyTypeComboBoxes(items);
                dataSetEstudios2 = CreateDataSet(items, "ID", "NOMBRE_ESTUDIO");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar datos: {ex.Message}");
            }
        }
        #endregion

        #region Data Extraction and Configuration
        private List<ListaClinicas> ExtractClinicsList(QuerySnapshot snapshot)
        {
            var items = new List<ListaClinicas>();
            foreach (DocumentSnapshot document in snapshot.Documents)
            {
                if (document.TryGetValue("NOMBRE", out string name))
                {
                    items.Add(new ListaClinicas
                    {
                        ID = document.Id,
                        NOMBRE = name
                    });
                }
            }
            return items;
        }

        private List<ListaTiposEstudio> ExtractStudyTypesList(QuerySnapshot snapshot)
        {
            var items = new List<ListaTiposEstudio>();
            foreach (DocumentSnapshot document in snapshot.Documents)
            {
                if (document.TryGetValue("NOMBRE_ESTUDIO", out string name) &&
                    document.TryGetValue("ID", out int id))
                {
                    items.Add(new ListaTiposEstudio
                    {
                        ID = id,
                        NOMBRE_ESTUDIO = name
                    });
                }
            }
            return items;
        }

        private void ConfigureClinicComboBoxes(List<ListaClinicas> items)
        {
            comboBoxClinica.Properties.DataSource = items;
            comboBoxClinica.Properties.ValueMember = "ID";
            comboBoxClinica.Properties.DisplayMember = "NOMBRE";

            comboBoxClinica2.Properties.DataSource = items;
            comboBoxClinica2.Properties.ValueMember = "ID";
            comboBoxClinica2.Properties.DisplayMember = "NOMBRE";
            comboBoxClinica2.Properties.PopulateColumns();
            comboBoxClinica2.Properties.Columns[0].Visible = false;
        }

        private void ConfigureStudyTypeComboBoxes(List<ListaTiposEstudio> items)
        {
            comboBoxTipoEstudio.ValueMember = "ID";
            comboBoxTipoEstudio.DisplayMember = "NOMBRE_ESTUDIO";
            comboBoxTipoEstudio.DataSource = items;

            comboBoxTipoEstudio2.Properties.ValueMember = "ID";
            comboBoxTipoEstudio2.Properties.DisplayMember = "NOMBRE_ESTUDIO";
            comboBoxTipoEstudio2.Properties.DataSource = items;
        }

        private DataSet CreateDataSet<T>(List<T> items, string column1Name, string column2Name)
        {
            var dataSet = new DataSet();
            var dataTable = new DataTable();
            dataTable.Columns.Add(column1Name, typeof(string));
            dataTable.Columns.Add(column2Name, typeof(string));

            foreach (var item in items)
            {
                var prop1 = typeof(T).GetProperty(column1Name)?.GetValue(item)?.ToString();
                var prop2 = typeof(T).GetProperty(column2Name)?.GetValue(item)?.ToString();
                dataTable.Rows.Add(prop1, prop2);
            }

            dataSet.Tables.Add(dataTable);
            return dataSet;
        }
        #endregion

        #region Helper Classes
        public static class MySqlHelper
        {
            private static readonly string ConnectionString = "server=neurosp.ddns.net;user=jmloli88;password=jmloli88;database=neuro_sp;";

            public static MySqlConnection GetConnection()
            {
                return new MySqlConnection(ConnectionString);
            }
        }

        public class ListaClinicas
        {
            public string ID { get; set; }
            public string NOMBRE { get; set; }
        }

        public class ListaTiposEstudio
        {
            public int ID { get; set; }
            public string NOMBRE_ESTUDIO { get; set; }
        }
        #endregion

        #region Network and Time Utilities
        public static DateTime GetNetworkTime()
        {
            const byte serverReplyTime = 40;
            var ntpData = new byte[48];
            ntpData[0] = 0x1B;

            try
            {
                var addresses = Dns.GetHostEntry(NTP_SERVER).AddressList;
                var ipEndPoint = new IPEndPoint(addresses[0], 123);

                using (var socket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp))
                {
                    socket.Connect(ipEndPoint);
                    socket.ReceiveTimeout = 3000;
                    socket.Send(ntpData);
                    socket.Receive(ntpData);
                }

                ulong intPart = SwapEndianness(BitConverter.ToUInt32(ntpData, serverReplyTime));
                ulong fractPart = SwapEndianness(BitConverter.ToUInt32(ntpData, serverReplyTime + 4));
                var milliseconds = (intPart * 1000) + ((fractPart * 1000) / 0x100000000L);
                return new DateTime(1900, 1, 1, 0, 0, 0, DateTimeKind.Utc).AddMilliseconds(milliseconds).ToLocalTime();
            }
            catch
            {
                return new DateTime(0001, 01, 01);
            }
        }

        private static uint SwapEndianness(ulong x)
        {
            return (uint)(((x & 0x000000ff) << 24) +
                         ((x & 0x0000ff00) << 8) +
                         ((x & 0x00ff0000) >> 8) +
                         ((x & 0xff000000) >> 24));
        }
        #endregion

        #region PDF and Document Processing
        private void agregarMarcaDeAgua(string text, string fileName, string resultFileName)
        {
            using (var documentProcessor = new PdfDocumentProcessor())
            {
                const string fontName = "Arial Black";
                const int fontSize = 9;
                var stringFormat = PdfStringFormat.GenericTypographic;
                stringFormat.Alignment = PdfStringAlignment.Center;
                stringFormat.LineAlignment = PdfStringAlignment.Center;

                documentProcessor.LoadDocument(fileName);

                using (var brush = new SolidBrush(Color.FromArgb(63, Color.Black)))
                using (var font = new System.Drawing.Font(fontName, fontSize))
                {
                    foreach (var page in documentProcessor.Document.Pages)
                    {
                        var watermarkSize = page.CropBox.Width * 0.75;
                        using (var graphics = documentProcessor.CreateGraphics())
                        {
                            var stringSize = graphics.MeasureString(text, font);
                            var scale = (float)(watermarkSize / stringSize.Width);

                            graphics.TranslateTransform((float)(page.CropBox.Width * 0.5), (float)(page.CropBox.Height * 0.5));
                            graphics.RotateTransform(-45f);
                            graphics.TranslateTransform((float)(-stringSize.Width * scale * 0.5), (float)(-stringSize.Height * scale * 0.5));

                            using (var actualFont = new System.Drawing.Font(fontName, fontSize * scale))
                            {
                                var rect = new RectangleF(0, 0, stringSize.Width * scale, stringSize.Height * scale);
                                graphics.DrawString("SEGUNDA VIA", actualFont, brush, rect, stringFormat);
                            }
                            graphics.AddToPageForeground(page, 72, 72);
                        }
                    }
                }
                documentProcessor.SaveDocument(resultFileName);
            }
        }

        private void unirPdf(string archivo1, string archivo2)
        {
            using (var pdfDocumentProcessor = new PdfDocumentProcessor())
            {
                pdfDocumentProcessor.LoadDocument(archivo1);
                pdfDocumentProcessor.AppendDocument(archivo2);
                pdfDocumentProcessor.SaveDocument(archivo1);
            }
        }

        private string converitrDocxAPdf(string archivoAConvertir)
        {
            var wordApp = new Microsoft.Office.Interop.Word.Application { Visible = false };
            Document wordDoc = null;

            try
            {
                wordDoc = wordApp.Documents.Open(archivoAConvertir);
                string nombrepdf = Path.GetDirectoryName(archivoAConvertir) + "\\" +
                                 Path.GetFileNameWithoutExtension(archivoAConvertir) + "_laudo.pdf";

                wordDoc.ExportAsFixedFormat(nombrepdf, WdExportFormat.wdExportFormatPDF);
                return nombrepdf;
            }
            finally
            {
                wordDoc?.Close();
                wordApp?.Quit();

                if (wordDoc != null) Marshal.ReleaseComObject(wordDoc);
                if (wordApp != null) Marshal.ReleaseComObject(wordApp);
            }
        }
        #endregion

        #region Individual Report Processing
        private void cargarlaudoIndividual()
        {
            if (!ValidateIndividualInput()) return;

            var fechayhora = GetNetworkTime();
            if (fechayhora == new DateTime(0001, 01, 01))
            {
                MessageBox.Show("Erro ao obter data do servidor remoto, verifique sua conexão com a Internet", "Error");
                return;
            }

            if (XtraMessageBox.Show("Tem certeza que deseja continuar? Todos os dados estão corretos?",
                "Continuar", MessageBoxButtons.YesNo, MessageBoxIcon.Error) == DialogResult.No)
            {
                return;
            }

            if (!ValidateClinicSelection()) return;

            splashScreenManager1.ShowWaitForm();

            try
            {
                ProcessIndividualReport();
                MessageBox.Show("Laudo enviado com sucesso ao servidor.", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                splashScreenManager1.CloseWaitForm();
            }
        }

        private bool ValidateIndividualInput()
        {
            if (string.IsNullOrEmpty(openFileDialog1.FileName))
            {
                XtraMessageBox.Show("Selecione um laudo", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (string.IsNullOrEmpty(textBoxNombres.Text) ||
                string.IsNullOrEmpty(textBoxDocumento.Text) ||
                string.IsNullOrEmpty(comboBoxClinica.Text) ||
                string.IsNullOrEmpty(comboBoxTipoEstudio2.Text))
            {
                XtraMessageBox.Show("Por favor insira todas as informações do paciente", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            return true;
        }

        private bool ValidateClinicSelection()
        {
            var coincidencias = dataSetClinica.Tables[0].AsEnumerable()
                .Count(row => comboBoxClinica.Text == row["NOMBRE"].ToString());

            if (coincidencias == 0)
            {
                XtraMessageBox.Show("Selecione uma clínica válida na lista", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            return true;
        }

        private void ProcessIndividualReport()
        {
            var archivo_remoto = GetNextReportId();
            var archivoLocal = ProcessReportFile(openFileDialog1.FileName);

            UploadToFTP(archivoLocal, archivo_remoto);
            SaveToDatabase();
            CleanupTempFiles(archivoLocal);
        }

        private int GetNextReportId()
        {
            using (var conn = MySqlHelper.GetConnection())
            {
                conn.Open();
                var cmd = new MySqlCommand("SELECT ID FROM laudos ORDER BY ID DESC LIMIT 1", conn);
                var reader = cmd.ExecuteReader();
                reader.Read();
                return int.Parse(reader["ID"].ToString()) + 1;
            }
        }

        private string ProcessReportFile(string fileName)
        {
            var archivoLocal = converitrDocxAPdf(fileName);
            // Desactivado temporalmente por solicitud del cliente
            //agregarMarcaDeAgua("SEGUNDA VIA", archivoLocal, archivoLocal);

            if (comboBoxTipoEstudio2.Text == "ELETROENCEFALOGRAMA")
            {
                var archivoddeondas = Path.ChangeExtension(fileName, "pdf");
                unirPdf(archivoLocal, archivoddeondas);
            }

            return archivoLocal;
        }

        private void UploadToFTP(string archivoLocal, int archivo_remoto)
        {
            var servidorFTP = FTP_SERVER + comboBoxClinica.Text + "/";

            using (var client = new WebClient())
            {
                client.Credentials = new NetworkCredential(FTP_USERNAME, FTP_PASSWORD);
                client.UploadFile(servidorFTP + archivo_remoto + ".pdf", "STOR", archivoLocal);
            }
        }

        private void SaveToDatabase()
        {
            idClinicaSeleccionada = comboBoxClinica.EditValue.ToString();
            idEstudioSeleccionado = comboBoxTipoEstudio.SelectedValue.ToString();

            using (var conn = MySqlHelper.GetConnection())
            {
                var query = "INSERT INTO laudos (ID_CLINICA,NOMBRES,DOCUMENTO,FECHA_ESTUDIO,TIPO_ESTUDIO,NOMBRE_CREADOR) VALUES(@idClinica,@nombres,@documento,@fechaEstudio,@tipoEstudio,@nombreCreador)";
                var cmd = new MySqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@idClinica", int.Parse(idClinicaSeleccionada));
                cmd.Parameters.AddWithValue("@nombres", textBoxNombres.Text);
                cmd.Parameters.AddWithValue("@documento", textBoxDocumento.Text);
                cmd.Parameters.AddWithValue("@fechaEstudio", dateTimePickerFechaEstudio.Value.ToString("dd/MM/yyyy"));
                cmd.Parameters.AddWithValue("@tipoEstudio", idEstudioSeleccionado);
                cmd.Parameters.AddWithValue("@nombreCreador", Form1.nombreUsuario);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        private void CleanupTempFiles(string archivoLocal)
        {
            if (File.Exists(archivoLocal))
            {
                File.Delete(archivoLocal);
            }
        }
        #endregion

        #region Batch Processing
        private async void cargarlaudoEnLoteFirebase()
        {
            if (!ValidateBatchInput()) return;

            if (XtraMessageBox.Show("Tem certeza que deseja continuar? Todos os dados estão corretos?",
                "Continuar", MessageBoxButtons.YesNo, MessageBoxIcon.Error) == DialogResult.No)
            {
                return;
            }

            if (!ValidateClinicSelection2()) return;

            if (await CheckForDuplicateReports()) return;

            await ProcessBatchReports();
        }

        private bool ValidateBatchInput()
        {
            if (string.IsNullOrEmpty(openFileDialog2.FileName))
            {
                XtraMessageBox.Show("Selecione uma pasta", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (string.IsNullOrEmpty(comboBoxClinica2.Text) || string.IsNullOrEmpty(comboBoxTipoEstudio2.Text))
            {
                XtraMessageBox.Show("Por favor insira todas as informações", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            return true;
        }

        private bool ValidateClinicSelection2()
        {
            var coincidencias = dataSetClinica.Tables[0].AsEnumerable()
                .Count(row => comboBoxClinica2.Text == row["NOMBRE"].ToString());

            if (coincidencias == 0)
            {
                XtraMessageBox.Show("Selecione uma clínica válida na lista", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            return true;
        }

        private async Task<bool> CheckForDuplicateReports()
        {
            foreach (string archivoDocx in listaLaudosLote.Items)
            {
                bool existe = await obtenerNombreYDocumentoLoteParaVerificarExisteAsync(archivoDocx);
                if (existe) return true;
            }
            return false;
        }

        private async Task ProcessBatchReports()
        {
            WaitForm2.totalLaudos = listaLaudosLote.ItemCount;
            WaitForm2.totalLaudosSubidos = 0;
            splashScreenManager2.ShowWaitForm();

            try
            {
                foreach (string archivoDocx in listaLaudosLote.Items)
                {
                    await ProcessSingleBatchReport(archivoDocx);
                }

                MessageBox.Show("Laudos enviados com sucesso ao servidor.", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            finally
            {
                splashScreenManager2.CloseWaitForm();
            }
        }

        private async Task ProcessSingleBatchReport(string archivoDocx)
        {
            obtenerNombreYDocumentoLote(archivoDocx);
            var archivo_remoto = await SaveBatchReportToFirestore();
            var archivoLocal = ProcessReportFile(archivoDocx);
            await UploadToFirebaseStorage(archivoLocal, archivo_remoto);
            CleanupTempFiles(archivoLocal);
        }

        private async Task<string> SaveBatchReportToFirestore()
        {
            idClinicaSeleccionada2 = comboBoxClinica2.EditValue.ToString();
            idEstudioSeleccionado2 = comboBoxTipoEstudio2.EditValue.ToString();

            var firestoreDb = new FirestoreDbBuilder
            {
                ProjectId = FirebaseConfigProvider.ProjectId,
                Credential = FirebaseConfigProvider.Credential
            }.Build();

            var collection = firestoreDb.Collection("LAUDOS");
            var laudo = new
            {
                ID_CLINICA = idClinicaSeleccionada2,
                NOMBRES = nombreLaudoLote,
                DOCUMENTO = documentoLaudoLote,
                FECHA_ESTUDIO = dateTimePickerFechaEstudio2.Value.ToString("dd/MM/yyyy"),
                TIPO_ESTUDIO = idEstudioSeleccionado2,
                NOMBRE_CREADOR = Form1.nombreUsuario
            };

            var docRef = await collection.AddAsync(laudo);
            return docRef.Id;
        }

        private async Task UploadToFirebaseStorage(string archivoLocal, string archivo_remoto)
        {
            var storageClient = StorageClient.Create(FirebaseConfigProvider.Credential);

            var subcarpeta = "LAUDOS/" + comboBoxClinica2.Text + "/";
            localFilePath = archivo_remoto + ".pdf";
            var rutaCompleta = $"{subcarpeta}{localFilePath}";

            using (var fileStream = File.OpenRead(archivoLocal))
            {
                await storageClient.UploadObjectAsync(FirebaseConfigProvider.BucketName, rutaCompleta, null, fileStream);
                WaitForm2.totalLaudosSubidos++;
            }
        }

        public async Task<bool> ExisteDocumento(string nombres, string idClinica, string documento, string tipoEstudio, string fechaEstudio)
        {
            _firestoreDb = new FirestoreDbBuilder
            {
                ProjectId = FirebaseConfigProvider.ProjectId,
                Credential = FirebaseConfigProvider.Credential
            }.Build();


            var query = _firestoreDb.Collection("LAUDOS")
                .WhereEqualTo("NOMBRES", nombres)
                .WhereEqualTo("ID_CLINICA", idClinica)
                .WhereEqualTo("DOCUMENTO", documento)
                .WhereEqualTo("TIPO_ESTUDIO", tipoEstudio)
                .WhereEqualTo("FECHA_ESTUDIO", fechaEstudio);

            var snapshot = await query.GetSnapshotAsync();
            return snapshot.Documents.Any();
        }
        #endregion

        #region Document Processing Utilities
        private void obtenerNombreYDocumentoLote(string archivoDocx)
        {
            var wordProcessor = new RichEditDocumentServer();
            wordProcessor.LoadDocument(archivoDocx);

            nombreLaudoLote = ExtractPatientData(wordProcessor.Text, "PACIENTE:", "Paciente:");
            documentoLaudoLote = ExtractPatientData(wordProcessor.Text, "RG:");
        }

        private async Task<bool> obtenerNombreYDocumentoLoteParaVerificarExisteAsync(string archivoDocx)
        {
            obtenerNombreYDocumentoLote(archivoDocx);

            var laudoExistente = await ExisteDocumento(
                nombreLaudoLote,
                comboBoxClinica2.EditValue.ToString(),
                documentoLaudoLote,
                comboBoxTipoEstudio2.EditValue.ToString(),
                dateTimePickerFechaEstudio2.Value.ToString("dd/MM/yyyy")
            );

            if (laudoExistente)
            {
                XtraMessageBox.Show($"O laudo do paciente {nombreLaudoLote} já existe no banco de dados da clínica selecionada.\nAção abortada, verifique e tente novamente.",
                    "Laudo duplicado.", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return true;
            }
            return false;
        }

        private void rellenarCuadros()
        {
            var wordProcessor = new RichEditDocumentServer();
            wordProcessor.LoadDocument(openFileDialog1.FileName);

            var clinica = ExtractPatientData(wordProcessor.Text, "CLÍNICA:");
            labelClinicaEnArchivo.Text = "No arquivo: " + clinica;
            labelClinicaEnArchivo.Visible = true;

            textBoxNombres.Text = ExtractPatientData(wordProcessor.Text, "PACIENTE:");
            textBoxDocumento.Text = ExtractPatientData(wordProcessor.Text, "RG:");
            dateTimePickerFechaEstudio.Text = ExtractPatientData(wordProcessor.Text, "DATA DE EXAME:");

            var tipoLaudo = ExtractStudyType(wordProcessor.Text);
            labelEstudioEnArchivo.Text = "No arquivo: " + tipoLaudo;
            labelEstudioEnArchivo.Visible = true;
        }

        private string ExtractPatientData(string text, string marker, string alternativeMarker = null)
        {
            var index = text.IndexOf(marker);
            if (index < 0 && !string.IsNullOrEmpty(alternativeMarker))
            {
                index = text.IndexOf(alternativeMarker);
                if (index >= 0) index += alternativeMarker.Length;
            }
            else if (index >= 0)
            {
                index += marker.Length;
            }

            if (index < 0) return string.Empty;

            var data = text.Substring(index);
            data = data.Substring(0, data.IndexOf('\r'));
            return eliminarEspaciosInicioFinal(data);
        }

        private string ExtractStudyType(string text)
        {
            var tipoLaudo = text.IndexOf("LAUDO DE") == -1 ?
                text.Substring(text.IndexOf("LAUDO ") + 6) :
                text.Substring(text.IndexOf("LAUDO ") + 9);

            tipoLaudo = tipoLaudo.Substring(0, tipoLaudo.IndexOf('\r'));
            return eliminarEspaciosInicioFinal(tipoLaudo);
        }

        private string eliminarEspaciosInicioFinal(string cadenaDeTexto)
        {
            return cadenaDeTexto?.Trim() ?? string.Empty;
        }

        private void renombrarArchivos()
        {
            try
            {
                foreach (string archivo in rutaArchivo)
                {
                    var nombreArchivo = Path.GetFileNameWithoutExtension(archivo);
                    var extension = Path.GetExtension(archivo);
                    var nuevoNombreArchivo = nombreArchivo.Trim();
                    var nuevaRutaArchivo = archivo;

                    if (nombreArchivo != nuevoNombreArchivo)
                    {
                        nuevaRutaArchivo = Path.Combine(Path.GetDirectoryName(archivo), nuevoNombreArchivo + extension);
                        File.Move(archivo, nuevaRutaArchivo);
                    }

                    if (extension == ".docx" || extension == ".doc")
                    {
                        listaLaudosLote.Items.Add(nuevaRutaArchivo);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
        #endregion

        #region Event Handlers
        private void barButtonItem1_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (!ValidateEEGFiles()) return;
            if (!ValidateDate()) return;
            if (!ValidateStudyType()) return;

            if (xtraTabControl1.SelectedTabPage.Text == "Individual")
            {
                cargarlaudoIndividual();
            }
            else if (xtraTabControl1.SelectedTabPage.Text == "Em lote")
            {
                cargarlaudoEnLoteFirebase();
            }
        }

        private bool ValidateEEGFiles()
        {
            if (comboBoxTipoEstudio2.Text == "ELETROENCEFALOGRAMA")
            {
                foreach (string archivoDocx in listaLaudosLote.Items)
                {
                    var archivoPdf = Path.ChangeExtension(archivoDocx, "pdf");
                    if (!File.Exists(archivoPdf))
                    {
                        XtraMessageBox.Show($"Arquivo PDF não encontrado: {Path.GetFileName(archivoPdf)}\nO sistema não pode continuar se um arquivo PDF estiver faltando.",
                            "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return false;
                    }
                }
            }
            return true;
        }

        private bool ValidateDate()
        {
            if (dateTimePickerFechaEstudio2.Text == "01/01/2020")
            {
                XtraMessageBox.Show("Data inválida, insira uma data válida.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            return true;
        }

        private bool ValidateStudyType()
        {
            if (string.IsNullOrEmpty(comboBoxTipoEstudio2.Text))
            {
                XtraMessageBox.Show("Selecione um tipo de estudo.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            return true;
        }

        private void barButtonItem3_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            var cosme = new editarLaudo();
            cosme.ShowDialog();
        }

        private void barButtonItem6_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            var crearClinicas = new crearClinicas();
            crearClinicas.ShowDialog();
        }

        private void simpleButton3_Click(object sender, EventArgs e)
        {
            if (openFileDialog2.ShowDialog() == DialogResult.OK)
            {
                listaLaudosLote.Items.Clear();
                rutaArchivo = openFileDialog2.FileNames;
                renombrarArchivos();
                labelRutaCarpeta.Text = Path.GetDirectoryName(rutaArchivo[0]);
                labelRutaCarpeta.Visible = true;
            }
        }

        private void simpleButton1_Click_1(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                rutaArchivo = openFileDialog1.FileNames;
                labelRutaArchivo.Text = Path.GetDirectoryName(rutaArchivo[0]);
                labelRutaArchivo.Visible = true;
                rellenarCuadros();
            }
        }

        private void simpleButton2_Click(object sender, EventArgs e)
        {
            VistaPreviaArchivo.rutaArchivo = openFileDialog1.FileName;
            var vistaPrevia = new VistaPreviaArchivo();
            vistaPrevia.ShowDialog();
        }

        private void simpleButton5_Click(object sender, EventArgs e)
        {
            if (listaLaudosLote.SelectedIndex >= 0)
            {
                listaLaudosLote.Items.RemoveAt(listaLaudosLote.SelectedIndex);
            }
        }

        private void barButtonItem7_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            var cambiarContrasena = new cambiarContrasena();
            cambiarContrasena.ShowDialog();
        }
        #endregion
    }
}