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
    public partial class ChildForm : Form
    {
        //Variablerna vi vill skicka tillbaka till main
        public string Namn;
        public string Ålder;

        public ChildForm()
        {
            InitializeComponent();
        }

        private void Finish_Click(object sender, EventArgs e)
        {
            //Sätter informationen från textboxarna i formen
            Namn = textBox1.Text;
            Ålder = textBox2.Text;

            //Skickar eventet att dialogresultatet är OK(Att koden är formen är klar i denna kontext)
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
