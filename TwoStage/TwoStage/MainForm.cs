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
    public partial class MainForm : Form
    {
        //Skapar en referens för en listbox åt Linkedformen
        public ListBox MFormLb;
        
        public MainForm()
        {
            InitializeComponent();
            MFormLb = listBox1; //Sätter listboxen efter att allt har skapats.
        }


        //-------------------------------------
        //Den här klickfuntionen skapar en direkt koppling mellan Mainfönstret och det skapde fönstret.
        //Bra om de två forumen behöver aktivt uppdatera varandra.
        public void OpenLinked_Click(object sender, EventArgs e)
        {
            //Skapar den nya formen. Formen har en egen variabel som sätt redan här i Main.
            LinkedForm linked = new LinkedForm();
            linked.MForm = this;

            //Byter fönster
            linked.Show();
            this.Hide();

        }


        //-------------------------------------
        //Dem här klickfunktioen skapar ett nytt form och gör att Main väntar på svar från det nya formen.
        //Bra när du vill använda den skapade formen som t.ex. ett inloggnings fönster
        //  där bara en form behöver information från den andra.

        private void OpenChild_Click(object sender, EventArgs e)
        {
            //Skapa formen
            ChildForm childForm = new ChildForm();

            //Väntar på att DialogResultatet "OK" skickas från child formen
            if(childForm.ShowDialog() == DialogResult.OK)
            {
                listBox1.Items.Add("Namn: " + childForm.Namn + " | Ålder: " + childForm.Ålder);
            }
            
        }
    }
}
