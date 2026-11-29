using DevExpress.XtraWaitForm;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace SUBIR_LAUDOS
{
   
    public partial class WaitForm2 : WaitForm
    {

        public static int totalLaudos;
        public static int totalLaudosSubidos;
        public WaitForm2()
        {
            InitializeComponent();
            this.progressPanel1.AutoHeight = true;
        }

        #region Overrides

        public override void SetCaption(string caption)
        {
            base.SetCaption(caption);
            this.progressPanel1.Caption = caption;
        }
        public override void SetDescription(string description)
        {
            base.SetDescription(description);
            this.progressPanel1.Description = description;
        }
        public override void ProcessCommand(Enum cmd, object arg)
        {
            base.ProcessCommand(cmd, arg);
        }

        #endregion

        public enum WaitFormCommand
        {
        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }


        private void WaitForm2_Load(object sender, EventArgs e)
        {
            progressBarControl1.Properties.Maximum = totalLaudos;
            timer1.Interval = 100;
            timer1.Enabled = true;
            timer1.Start();

        }

        private void timer1_Tick_1(object sender, EventArgs e)
        {
            progressPanel1.Description = "Carregando " + totalLaudosSubidos + " de " + totalLaudos + " arquivos";
            progressBarControl1.EditValue = totalLaudosSubidos;
        }
    }
}