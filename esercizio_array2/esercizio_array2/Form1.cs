using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace esercizio_array2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            
           
        }

        private void btn_n1_Click(object sender, EventArgs e)
        {
            // I tuoi nomi già pronti
            string[] nomi = { "Rossi Mario,Bianchi Luigi, Belli Giulia, Dotti Fabio, Merli Gianna, Zeri Giulio, Botti Maria " };

            // Svuota prima la ListBox (così se premi il bottone due volte non duplica i nomi)
            lst_nomi.Items.Clear();
            lst_nomi.MultiColumn = false;

            foreach (string nome in nomi)
            {
                lst_nomi.Items.Add(nome);
            }
        }
    }
}
