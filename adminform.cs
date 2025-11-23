using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EXSIDMIT
{
    public partial class adminform : Form
    {
        public adminform()
        {
            InitializeComponent();
            dtpicker.Format = DateTimePickerFormat.Custom;
            dtpicker.CustomFormat = "dddd, MMMM dd, yyyy hh:mm tt";
        }

        private void adminform_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }
    }
}
