namespace esercizio_array2
{
    partial class Form1
    {
        /// <summary>
        /// Variabile di progettazione necessaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Pulire le risorse in uso.
        /// </summary>
        /// <param name="disposing">ha valore true se le risorse gestite devono essere eliminate, false in caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Codice generato da Progettazione Windows Form

        /// <summary>
        /// Metodo necessario per il supporto della finestra di progettazione. Non modificare
        /// il contenuto del metodo con l'editor di codice.
        /// </summary>
        private void InitializeComponent()
        {
            this.lbl_nomi = new System.Windows.Forms.Label();
            this.lbl_numeri = new System.Windows.Forms.Label();
            this.lbl_saldi = new System.Windows.Forms.Label();
            this.lst_nomi = new System.Windows.Forms.ListBox();
            this.lst_numeri = new System.Windows.Forms.ListBox();
            this.lst_saldo = new System.Windows.Forms.ListBox();
            this.lbl_titolo = new System.Windows.Forms.Label();
            this.btn_n1 = new System.Windows.Forms.Button();
            this.btn_n2 = new System.Windows.Forms.Button();
            this.btn_n3 = new System.Windows.Forms.Button();
            this.btn_n4 = new System.Windows.Forms.Button();
            this.btn_n5 = new System.Windows.Forms.Button();
            this.btn_n6 = new System.Windows.Forms.Button();
            this.lbl_1 = new System.Windows.Forms.Label();
            this.lbl_2 = new System.Windows.Forms.Label();
            this.lbl_3 = new System.Windows.Forms.Label();
            this.lbl_4 = new System.Windows.Forms.Label();
            this.lbl_5 = new System.Windows.Forms.Label();
            this.lbl_6 = new System.Windows.Forms.Label();
            this.btn_riempimento = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txt_numero = new System.Windows.Forms.TextBox();
            this.lbl_inserimentonumero = new System.Windows.Forms.Label();
            this.lbl_righe = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.btn_modificanome = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.txt_nuovonome = new System.Windows.Forms.TextBox();
            this.lbl_nuovonome = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lbl_nomi
            // 
            this.lbl_nomi.AutoSize = true;
            this.lbl_nomi.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_nomi.Location = new System.Drawing.Point(37, 80);
            this.lbl_nomi.Name = "lbl_nomi";
            this.lbl_nomi.Size = new System.Drawing.Size(59, 24);
            this.lbl_nomi.TabIndex = 0;
            this.lbl_nomi.Text = "Nomi";
            // 
            // lbl_numeri
            // 
            this.lbl_numeri.AutoSize = true;
            this.lbl_numeri.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_numeri.Location = new System.Drawing.Point(222, 80);
            this.lbl_numeri.Name = "lbl_numeri";
            this.lbl_numeri.Size = new System.Drawing.Size(78, 24);
            this.lbl_numeri.TabIndex = 1;
            this.lbl_numeri.Text = "Numeri";
            // 
            // lbl_saldi
            // 
            this.lbl_saldi.AutoSize = true;
            this.lbl_saldi.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_saldi.Location = new System.Drawing.Point(412, 80);
            this.lbl_saldi.Name = "lbl_saldi";
            this.lbl_saldi.Size = new System.Drawing.Size(56, 24);
            this.lbl_saldi.TabIndex = 2;
            this.lbl_saldi.Text = "Saldi";
            // 
            // lst_nomi
            // 
            this.lst_nomi.FormattingEnabled = true;
            this.lst_nomi.Location = new System.Drawing.Point(12, 111);
            this.lst_nomi.Name = "lst_nomi";
            this.lst_nomi.Size = new System.Drawing.Size(113, 147);
            this.lst_nomi.TabIndex = 3;
            this.lst_nomi.SelectedIndexChanged += new System.EventHandler(this.listBox1_SelectedIndexChanged);
            // 
            // lst_numeri
            // 
            this.lst_numeri.FormattingEnabled = true;
            this.lst_numeri.Location = new System.Drawing.Point(207, 111);
            this.lst_numeri.Name = "lst_numeri";
            this.lst_numeri.Size = new System.Drawing.Size(105, 147);
            this.lst_numeri.TabIndex = 4;
            // 
            // lst_saldo
            // 
            this.lst_saldo.FormattingEnabled = true;
            this.lst_saldo.Location = new System.Drawing.Point(394, 111);
            this.lst_saldo.Name = "lst_saldo";
            this.lst_saldo.Size = new System.Drawing.Size(102, 147);
            this.lst_saldo.TabIndex = 5;
            // 
            // lbl_titolo
            // 
            this.lbl_titolo.AutoSize = true;
            this.lbl_titolo.Font = new System.Drawing.Font("Microsoft Sans Serif", 32.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_titolo.ForeColor = System.Drawing.Color.Black;
            this.lbl_titolo.Location = new System.Drawing.Point(188, 9);
            this.lbl_titolo.Name = "lbl_titolo";
            this.lbl_titolo.Size = new System.Drawing.Size(371, 51);
            this.lbl_titolo.TabIndex = 6;
            this.lbl_titolo.Text = "CONTI BANCARI";
            // 
            // btn_n1
            // 
            this.btn_n1.ForeColor = System.Drawing.Color.Red;
            this.btn_n1.Location = new System.Drawing.Point(533, 111);
            this.btn_n1.Name = "btn_n1";
            this.btn_n1.Size = new System.Drawing.Size(113, 79);
            this.btn_n1.TabIndex = 7;
            this.btn_n1.Text = "visualizzare cognome e nome dell\'intestatario e il suo saldo a partire dal numero" +
    "";
            this.btn_n1.UseVisualStyleBackColor = true;
            this.btn_n1.Click += new System.EventHandler(this.btn_n1_Click);
            // 
            // btn_n2
            // 
            this.btn_n2.ForeColor = System.Drawing.Color.Red;
            this.btn_n2.Location = new System.Drawing.Point(675, 111);
            this.btn_n2.Name = "btn_n2";
            this.btn_n2.Size = new System.Drawing.Size(113, 79);
            this.btn_n2.TabIndex = 8;
            this.btn_n2.Text = "visualizzare numero del conto e saldo";
            this.btn_n2.UseVisualStyleBackColor = true;
            this.btn_n2.Click += new System.EventHandler(this.btn_n2_Click);
            // 
            // btn_n3
            // 
            this.btn_n3.ForeColor = System.Drawing.Color.Red;
            this.btn_n3.Location = new System.Drawing.Point(533, 241);
            this.btn_n3.Name = "btn_n3";
            this.btn_n3.Size = new System.Drawing.Size(113, 74);
            this.btn_n3.TabIndex = 9;
            this.btn_n3.Text = "Visualizzare cognome e nome delle persone che hanno il conto in rosso";
            this.btn_n3.UseVisualStyleBackColor = true;
            this.btn_n3.Click += new System.EventHandler(this.btn_n3_Click);
            // 
            // btn_n4
            // 
            this.btn_n4.ForeColor = System.Drawing.Color.Red;
            this.btn_n4.Location = new System.Drawing.Point(533, 359);
            this.btn_n4.Name = "btn_n4";
            this.btn_n4.Size = new System.Drawing.Size(113, 79);
            this.btn_n4.TabIndex = 10;
            this.btn_n4.Text = "Visualizzare cognome e nome del cliente che ha il saldo massimo";
            this.btn_n4.UseVisualStyleBackColor = true;
            this.btn_n4.Click += new System.EventHandler(this.btn_n4_Click);
            // 
            // btn_n5
            // 
            this.btn_n5.ForeColor = System.Drawing.Color.Red;
            this.btn_n5.Location = new System.Drawing.Point(675, 241);
            this.btn_n5.Name = "btn_n5";
            this.btn_n5.Size = new System.Drawing.Size(113, 74);
            this.btn_n5.TabIndex = 11;
            this.btn_n5.Text = "Visualizzare la media dei saldi";
            this.btn_n5.UseVisualStyleBackColor = true;
            this.btn_n5.Click += new System.EventHandler(this.btn_n5_Click);
            // 
            // btn_n6
            // 
            this.btn_n6.ForeColor = System.Drawing.Color.Red;
            this.btn_n6.Location = new System.Drawing.Point(675, 359);
            this.btn_n6.Name = "btn_n6";
            this.btn_n6.Size = new System.Drawing.Size(113, 79);
            this.btn_n6.TabIndex = 12;
            this.btn_n6.Text = "Visualizzare l\'elenco dei cognomi dei clienti ordinati in base al saldo";
            this.btn_n6.UseVisualStyleBackColor = true;
            this.btn_n6.Click += new System.EventHandler(this.btn_n6_Click);
            // 
            // lbl_1
            // 
            this.lbl_1.AutoSize = true;
            this.lbl_1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_1.Location = new System.Drawing.Point(578, 84);
            this.lbl_1.Name = "lbl_1";
            this.lbl_1.Size = new System.Drawing.Size(21, 24);
            this.lbl_1.TabIndex = 13;
            this.lbl_1.Text = "1";
            // 
            // lbl_2
            // 
            this.lbl_2.AutoSize = true;
            this.lbl_2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_2.Location = new System.Drawing.Point(718, 84);
            this.lbl_2.Name = "lbl_2";
            this.lbl_2.Size = new System.Drawing.Size(21, 24);
            this.lbl_2.TabIndex = 14;
            this.lbl_2.Text = "2";
            // 
            // lbl_3
            // 
            this.lbl_3.AutoSize = true;
            this.lbl_3.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_3.Location = new System.Drawing.Point(578, 214);
            this.lbl_3.Name = "lbl_3";
            this.lbl_3.Size = new System.Drawing.Size(21, 24);
            this.lbl_3.TabIndex = 15;
            this.lbl_3.Text = "3";
            // 
            // lbl_4
            // 
            this.lbl_4.AutoSize = true;
            this.lbl_4.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_4.Location = new System.Drawing.Point(718, 214);
            this.lbl_4.Name = "lbl_4";
            this.lbl_4.Size = new System.Drawing.Size(21, 24);
            this.lbl_4.TabIndex = 16;
            this.lbl_4.Text = "4";
            // 
            // lbl_5
            // 
            this.lbl_5.AutoSize = true;
            this.lbl_5.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_5.Location = new System.Drawing.Point(578, 332);
            this.lbl_5.Name = "lbl_5";
            this.lbl_5.Size = new System.Drawing.Size(21, 24);
            this.lbl_5.TabIndex = 17;
            this.lbl_5.Text = "5";
            // 
            // lbl_6
            // 
            this.lbl_6.AutoSize = true;
            this.lbl_6.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_6.Location = new System.Drawing.Point(718, 332);
            this.lbl_6.Name = "lbl_6";
            this.lbl_6.Size = new System.Drawing.Size(21, 24);
            this.lbl_6.TabIndex = 18;
            this.lbl_6.Text = "6";
            // 
            // btn_riempimento
            // 
            this.btn_riempimento.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_riempimento.ForeColor = System.Drawing.Color.Lime;
            this.btn_riempimento.Location = new System.Drawing.Point(197, 359);
            this.btn_riempimento.Name = "btn_riempimento";
            this.btn_riempimento.Size = new System.Drawing.Size(132, 77);
            this.btn_riempimento.TabIndex = 19;
            this.btn_riempimento.Text = "RIEMPI DATI";
            this.btn_riempimento.UseVisualStyleBackColor = true;
            this.btn_riempimento.Click += new System.EventHandler(this.button1_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(13, 305);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(0, 13);
            this.label1.TabIndex = 20;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(394, 305);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(0, 13);
            this.label2.TabIndex = 21;
            // 
            // txt_numero
            // 
            this.txt_numero.Location = new System.Drawing.Point(197, 321);
            this.txt_numero.Name = "txt_numero";
            this.txt_numero.Size = new System.Drawing.Size(132, 20);
            this.txt_numero.TabIndex = 22;
            // 
            // lbl_inserimentonumero
            // 
            this.lbl_inserimentonumero.AutoSize = true;
            this.lbl_inserimentonumero.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_inserimentonumero.Location = new System.Drawing.Point(185, 302);
            this.lbl_inserimentonumero.Name = "lbl_inserimentonumero";
            this.lbl_inserimentonumero.Size = new System.Drawing.Size(160, 13);
            this.lbl_inserimentonumero.TabIndex = 23;
            this.lbl_inserimentonumero.Text = "inserire il numero del conto";
            // 
            // lbl_righe
            // 
            this.lbl_righe.AutoSize = true;
            this.lbl_righe.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_righe.Location = new System.Drawing.Point(158, 84);
            this.lbl_righe.Name = "lbl_righe";
            this.lbl_righe.Size = new System.Drawing.Size(14, 200);
            this.lbl_righe.TabIndex = 24;
            this.lbl_righe.Text = "|\r\n|\r\n|\r\n|\r\n|\r\n|\r\n|\r\n|\r\n|\r\n|";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(349, 83);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(14, 200);
            this.label3.TabIndex = 25;
            this.label3.Text = "|\r\n|\r\n|\r\n|\r\n|\r\n|\r\n|\r\n|\r\n|\r\n|";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(27, 305);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(98, 13);
            this.label4.TabIndex = 26;
            this.label4.Text = "modifica il nome";
            // 
            // btn_modificanome
            // 
            this.btn_modificanome.Location = new System.Drawing.Point(16, 332);
            this.btn_modificanome.Name = "btn_modificanome";
            this.btn_modificanome.Size = new System.Drawing.Size(115, 23);
            this.btn_modificanome.TabIndex = 27;
            this.btn_modificanome.Text = "modifica nome";
            this.btn_modificanome.UseVisualStyleBackColor = true;
            this.btn_modificanome.Click += new System.EventHandler(this.button1_Click_1);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(379, 305);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(0, 13);
            this.label5.TabIndex = 28;
            // 
            // txt_nuovonome
            // 
            this.txt_nuovonome.Location = new System.Drawing.Point(16, 416);
            this.txt_nuovonome.Name = "txt_nuovonome";
            this.txt_nuovonome.Size = new System.Drawing.Size(109, 20);
            this.txt_nuovonome.TabIndex = 30;
            // 
            // lbl_nuovonome
            // 
            this.lbl_nuovonome.AutoSize = true;
            this.lbl_nuovonome.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_nuovonome.Location = new System.Drawing.Point(9, 392);
            this.lbl_nuovonome.Name = "lbl_nuovonome";
            this.lbl_nuovonome.Size = new System.Drawing.Size(136, 13);
            this.lbl_nuovonome.TabIndex = 31;
            this.lbl_nuovonome.Text = "inserisci il nuovo nome";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lbl_nuovonome);
            this.Controls.Add(this.txt_nuovonome);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.btn_modificanome);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.lbl_righe);
            this.Controls.Add(this.lbl_inserimentonumero);
            this.Controls.Add(this.txt_numero);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btn_riempimento);
            this.Controls.Add(this.lbl_6);
            this.Controls.Add(this.lbl_5);
            this.Controls.Add(this.lbl_4);
            this.Controls.Add(this.lbl_3);
            this.Controls.Add(this.lbl_2);
            this.Controls.Add(this.lbl_1);
            this.Controls.Add(this.btn_n6);
            this.Controls.Add(this.btn_n5);
            this.Controls.Add(this.btn_n4);
            this.Controls.Add(this.btn_n3);
            this.Controls.Add(this.btn_n2);
            this.Controls.Add(this.btn_n1);
            this.Controls.Add(this.lbl_titolo);
            this.Controls.Add(this.lst_saldo);
            this.Controls.Add(this.lst_numeri);
            this.Controls.Add(this.lst_nomi);
            this.Controls.Add(this.lbl_saldi);
            this.Controls.Add(this.lbl_numeri);
            this.Controls.Add(this.lbl_nomi);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbl_nomi;
        private System.Windows.Forms.Label lbl_numeri;
        private System.Windows.Forms.Label lbl_saldi;
        private System.Windows.Forms.ListBox lst_nomi;
        private System.Windows.Forms.ListBox lst_numeri;
        private System.Windows.Forms.ListBox lst_saldo;
        private System.Windows.Forms.Label lbl_titolo;
        private System.Windows.Forms.Button btn_n1;
        private System.Windows.Forms.Button btn_n2;
        private System.Windows.Forms.Button btn_n3;
        private System.Windows.Forms.Button btn_n4;
        private System.Windows.Forms.Button btn_n5;
        private System.Windows.Forms.Button btn_n6;
        private System.Windows.Forms.Label lbl_1;
        private System.Windows.Forms.Label lbl_2;
        private System.Windows.Forms.Label lbl_3;
        private System.Windows.Forms.Label lbl_4;
        private System.Windows.Forms.Label lbl_5;
        private System.Windows.Forms.Label lbl_6;
        private System.Windows.Forms.Button btn_riempimento;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txt_numero;
        private System.Windows.Forms.Label lbl_inserimentonumero;
        private System.Windows.Forms.Label lbl_righe;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btn_modificanome;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txt_nuovonome;
        private System.Windows.Forms.Label lbl_nuovonome;
    }
}

