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

        string[] vNomi = { "Rossi Mario", "Bianchi Luigi", "Belli Giulia", "Dotti Fabio", "Merli Gianna", "Zeri Giulio", "Botti Maria" };
        string[] vConti = { "11264", "99780", "00342", "03419", "34562", "09887", "02341" };
        double[] vSaldi = { 11534, -2345, 3451, 127, 45673, -13, 3452 };
        public Form1()
        {
            InitializeComponent();
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            
           
        }

        private void btn_n1_Click(object sender, EventArgs e)
        {
            int i = Array.IndexOf(vConti, txt_numero.Text.Trim());

            if (i != -1)
                MessageBox.Show($"{vNomi[i]}, {vSaldi[i]}");
            else
                MessageBox.Show("Conto non trovato, inserire il numero del conto e riprovare");
        }

        private void btn_n3_Click(object sender, EventArgs e)
        {
            string ris = "";

           
            for (int i = 0; i < vSaldi.Length; i++)
            {
                
                if (vSaldi[i] < 0)
                {
                    
                    ris += vNomi[i] + "\n";
                }
            }

            
            if (ris != "")
            {
                MessageBox.Show("Clienti con il conto in rosso:\n\n" + ris);
            }
            else
            {
                MessageBox.Show("Nessun conto in rosso");
            }
        }

        private void btn_n2_Click(object sender, EventArgs e)
        {


            int i = lst_nomi.SelectedIndex;

           
            if (i != -1)
            {
               
                MessageBox.Show(vNomi[i] + ": ---------→ " + vConti[i] + ", " + vSaldi[i]);
            }
            else
            {
                MessageBox.Show("Per favore, seleziona prima un cliente dalla lista.");
            }
        }

        private void btn_n4_Click(object sender, EventArgs e)
        {
           
            if (vSaldi.Length == 0) return;

            int maxIndex = 0;

           
            for (int i = 1; i < vSaldi.Length; i++)
            {
                if (vSaldi[i] > vSaldi[maxIndex])
                {
                    maxIndex = i; 
                }
            }

          
            MessageBox.Show("Cliente con il saldo massimo:\n\n" + vNomi[maxIndex] + " ---------→ Saldo: " + vSaldi[maxIndex]);
        }

        private void btn_n5_Click(object sender, EventArgs e)
        {
            
            if (vSaldi.Length == 0) return;

            double somma = 0;

            
            for (int i = 0; i < vSaldi.Length; i++)
            {
                somma += vSaldi[i];
            }

            
            double media = somma / vSaldi.Length;

           
            MessageBox.Show("La media dei saldi è: " + media.ToString("0.00"));
        }

        private void btn_n6_Click(object sender, EventArgs e)
        { 
        
           
            for (int i = 0; i < vSaldi.Length - 1; i++)
            {
                for (int j = 0; j < vSaldi.Length - 1 - i; j++)
                {
                    if (vSaldi[j] > vSaldi[j + 1])
                    {
                        
                        double tempSaldo = vSaldi[j];
                        vSaldi[j] = vSaldi[j + 1];
                        vSaldi[j + 1] = tempSaldo;

                        
                        string tempNome = vNomi[j];
                        vNomi[j] = vNomi[j + 1];
                        vNomi[j + 1] = tempNome;
                    }
                }
            }

            
            string elenco = "";
            for (int i = 0; i < vNomi.Length; i++)
            {
                elenco += vNomi[i] + " (" + vSaldi[i] + ")\n";
            }

            MessageBox.Show(elenco, "Ordinati per saldo");
        
        
        }

        private void button1_Click(object sender, EventArgs e)
        {
            lst_nomi.Items.Clear();
            lst_numeri.Items.Clear();
            lst_saldo.Items.Clear();
            for (int i = 0; i < vNomi.Length; i++)
            {
                lst_nomi.Items.Add(vNomi[i]);
                lst_numeri.Items.Add(vConti[i]);
                lst_saldo.Items.Add(vSaldi[i]);
            }
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            int indice = lst_nomi.SelectedIndex;

            if (indice != -1)
            {
               
                vNomi[indice] = txt_nuovonome.Text.Trim();

                
                lst_nomi.Items[indice] = vNomi[indice];
                MessageBox.Show("Modificato con successo!");
            }
            else
            {
                MessageBox.Show("Seleziona prima un elemento dalla lista.");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            int indice = lst_nomi.SelectedIndex;

            if (indice != -1)
            {
               
                cognomeNome.RemoveAt(indice);
                numeroConto.RemoveAt(indice);
                saldo.RemoveAt(indice);

                
                lst_nomi.Items.RemoveAt(indice);

                MessageBox.Show("Elemento eliminato con successo!");
            }
            else
            {
                MessageBox.Show("Seleziona prima l'elemento da eliminare.");
            }
        }
    }
}
