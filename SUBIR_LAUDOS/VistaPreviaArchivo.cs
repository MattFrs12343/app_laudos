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
    public partial class VistaPreviaArchivo : DevExpress.XtraBars.Ribbon.RibbonForm
    {
        public static string rutaArchivo;
        public VistaPreviaArchivo()
        {
            InitializeComponent();
        }

        private void VistaPreviaArchivo_Load(object sender, EventArgs e)
        {
            richEditControl1.OpenXmlBytes = File.ReadAllBytes(rutaArchivo);
        }

        private void ribbonControl1_Click(object sender, EventArgs e)
        {

        }
    }
}
