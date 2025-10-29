using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace POSSystem
{
    public partial class InputDialogForm : Form
    {
        public string InputText => txtInput.Text;

        public InputDialogForm(string title, string placeholder, string defaultValue = "")
        {
            InitializeComponent();
            txtTitle.Text = title;
            txtInput.PlaceholderText = placeholder;
            txtInput.Text = defaultValue;

            // أحداث الأزرار
            btnOk.Click += (s, e) => { this.DialogResult = DialogResult.OK; this.Close(); };
            btnCancel.Click += (s, e) => { this.DialogResult = DialogResult.Cancel; this.Close(); };

            // إدخال نصي عند التحميل
            txtInput.Focus();
        }
   
    private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void BtnMinimize_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void BtnMaximize_Click(object sender, EventArgs e)
        {
            if (this.WindowState == FormWindowState.Maximized)
            {
                this.WindowState = FormWindowState.Normal;
                BtnMaximize.Text = "□"; // أيقونة التكبير
            }
            else
            {
                this.WindowState = FormWindowState.Maximized;
                BtnMaximize.Text = "❐"; // أيقونة الاستعادة
            }
        }

        private void guna2Panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
