using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TwoStage
{
    public partial class LinkedForm : Form
    {
        public MainForm MForm;
        public LinkedForm()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //Lägger till infon från texboxen direkt till listboxen i Main
            MForm.MFormLb.Items.Add(textBox1.Text);

            //Visar Main, vi skapar inte en ny Main då main redan existerar.
            MForm.Show();
            this.Close();
        }
    }
}
