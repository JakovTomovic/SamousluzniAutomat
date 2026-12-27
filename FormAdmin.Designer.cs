namespace Samousluzni_Automat
{
    partial class FormAdmin
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.cmbArtikli = new System.Windows.Forms.ComboBox();
            this.txtCena = new System.Windows.Forms.TextBox();
            this.txtPopust = new System.Windows.Forms.TextBox();
            this.cmbDanPopusta = new System.Windows.Forms.ComboBox();
            this.lblTrenutnaKolicina = new System.Windows.Forms.Label();
            this.txtDodajKolicinu = new System.Windows.Forms.TextBox();
            this.btnSacuvajArtikal = new System.Windows.Forms.Button();
            this.cmbApoen = new System.Windows.Forms.ComboBox();
            this.txtKolicinaNovca = new System.Windows.Forms.TextBox();
            this.btnDodajNovac = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label8 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.lblStanjeKase = new System.Windows.Forms.Label();
            this.btnIzvadiNovac = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // cmbArtikli
            // 
            this.cmbArtikli.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbArtikli.FormattingEnabled = true;
            this.cmbArtikli.Location = new System.Drawing.Point(119, 62);
            this.cmbArtikli.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cmbArtikli.Name = "cmbArtikli";
            this.cmbArtikli.Size = new System.Drawing.Size(216, 33);
            this.cmbArtikli.TabIndex = 0;
            this.cmbArtikli.SelectedIndexChanged += new System.EventHandler(this.cmbArtikli_SelectedIndexChanged);
            // 
            // txtCena
            // 
            this.txtCena.Location = new System.Drawing.Point(119, 157);
            this.txtCena.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtCena.Name = "txtCena";
            this.txtCena.Size = new System.Drawing.Size(216, 30);
            this.txtCena.TabIndex = 1;
            // 
            // txtPopust
            // 
            this.txtPopust.Location = new System.Drawing.Point(153, 244);
            this.txtPopust.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtPopust.Name = "txtPopust";
            this.txtPopust.Size = new System.Drawing.Size(182, 30);
            this.txtPopust.TabIndex = 2;
            // 
            // cmbDanPopusta
            // 
            this.cmbDanPopusta.FormattingEnabled = true;
            this.cmbDanPopusta.Location = new System.Drawing.Point(153, 315);
            this.cmbDanPopusta.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cmbDanPopusta.Name = "cmbDanPopusta";
            this.cmbDanPopusta.Size = new System.Drawing.Size(182, 33);
            this.cmbDanPopusta.TabIndex = 3;
            // 
            // lblTrenutnaKolicina
            // 
            this.lblTrenutnaKolicina.Location = new System.Drawing.Point(39, 390);
            this.lblTrenutnaKolicina.Name = "lblTrenutnaKolicina";
            this.lblTrenutnaKolicina.Size = new System.Drawing.Size(296, 40);
            this.lblTrenutnaKolicina.TabIndex = 4;
            this.lblTrenutnaKolicina.Text = "Trenutno na stanju: 0 / 10";
            // 
            // txtDodajKolicinu
            // 
            this.txtDodajKolicinu.Location = new System.Drawing.Point(180, 453);
            this.txtDodajKolicinu.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtDodajKolicinu.Name = "txtDodajKolicinu";
            this.txtDodajKolicinu.Size = new System.Drawing.Size(155, 30);
            this.txtDodajKolicinu.TabIndex = 5;
            this.txtDodajKolicinu.Text = "0";
            // 
            // btnSacuvajArtikal
            // 
            this.btnSacuvajArtikal.Location = new System.Drawing.Point(39, 541);
            this.btnSacuvajArtikal.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnSacuvajArtikal.Name = "btnSacuvajArtikal";
            this.btnSacuvajArtikal.Size = new System.Drawing.Size(296, 47);
            this.btnSacuvajArtikal.TabIndex = 6;
            this.btnSacuvajArtikal.Text = "Sačuvaj izmene artikla";
            this.btnSacuvajArtikal.UseVisualStyleBackColor = true;
            this.btnSacuvajArtikal.Click += new System.EventHandler(this.btnSacuvajArtikal_Click);
            // 
            // cmbApoen
            // 
            this.cmbApoen.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbApoen.FormattingEnabled = true;
            this.cmbApoen.Location = new System.Drawing.Point(160, 73);
            this.cmbApoen.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cmbApoen.Name = "cmbApoen";
            this.cmbApoen.Size = new System.Drawing.Size(168, 33);
            this.cmbApoen.TabIndex = 7;
            // 
            // txtKolicinaNovca
            // 
            this.txtKolicinaNovca.Location = new System.Drawing.Point(160, 145);
            this.txtKolicinaNovca.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtKolicinaNovca.Name = "txtKolicinaNovca";
            this.txtKolicinaNovca.Size = new System.Drawing.Size(168, 30);
            this.txtKolicinaNovca.TabIndex = 8;
            this.txtKolicinaNovca.Text = "10";
            // 
            // btnDodajNovac
            // 
            this.btnDodajNovac.Location = new System.Drawing.Point(36, 229);
            this.btnDodajNovac.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnDodajNovac.Name = "btnDodajNovac";
            this.btnDodajNovac.Size = new System.Drawing.Size(349, 47);
            this.btnDodajNovac.TabIndex = 9;
            this.btnDodajNovac.Text = "Dopuni kasu";
            this.btnDodajNovac.UseVisualStyleBackColor = true;
            this.btnDodajNovac.Click += new System.EventHandler(this.btnDodajNovac_Click);
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.label1.Location = new System.Drawing.Point(35, 75);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(78, 34);
            this.label1.TabIndex = 10;
            this.label1.Text = "Artikal:";
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.label2.Location = new System.Drawing.Point(35, 157);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(78, 33);
            this.label2.TabIndex = 11;
            this.label2.Text = "Cena:";
            // 
            // label3
            // 
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.label3.Location = new System.Drawing.Point(35, 244);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(112, 33);
            this.label3.TabIndex = 12;
            this.label3.Text = "Popust(%):";
            // 
            // label4
            // 
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.label4.Location = new System.Drawing.Point(35, 316);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(112, 33);
            this.label4.TabIndex = 13;
            this.label4.Text = "Dan popusta:";
            // 
            // label5
            // 
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.label5.Location = new System.Drawing.Point(35, 453);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(139, 32);
            this.label5.TabIndex = 14;
            this.label5.Text = "Količina (+ / -):";
            // 
            // label6
            // 
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.label6.Location = new System.Drawing.Point(32, 75);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(72, 33);
            this.label6.TabIndex = 15;
            this.label6.Text = "Apoen:";
            // 
            // label7
            // 
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.label7.Location = new System.Drawing.Point(32, 144);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(88, 33);
            this.label7.TabIndex = 16;
            this.label7.Text = "Kolicina:";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.DarkGray;
            this.panel1.Controls.Add(this.label8);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1202, 72);
            this.panel1.TabIndex = 17;
            // 
            // label8
            // 
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F);
            this.label8.Location = new System.Drawing.Point(54, 13);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(466, 59);
            this.label8.TabIndex = 0;
            this.label8.Text = "ADMINISTRACIJA AUTOMATA";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.cmbArtikli);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.txtCena);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.txtPopust);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.btnSacuvajArtikal);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.txtDodajKolicinu);
            this.groupBox1.Controls.Add(this.lblTrenutnaKolicina);
            this.groupBox1.Controls.Add(this.cmbDanPopusta);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.groupBox1.Location = new System.Drawing.Point(83, 128);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.groupBox1.Size = new System.Drawing.Size(382, 662);
            this.groupBox1.TabIndex = 18;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Upravljanjke artiklima:";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.btnIzvadiNovac);
            this.groupBox2.Controls.Add(this.lblStanjeKase);
            this.groupBox2.Controls.Add(this.label6);
            this.groupBox2.Controls.Add(this.cmbApoen);
            this.groupBox2.Controls.Add(this.label7);
            this.groupBox2.Controls.Add(this.btnDodajNovac);
            this.groupBox2.Controls.Add(this.txtKolicinaNovca);
            this.groupBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.groupBox2.Location = new System.Drawing.Point(634, 128);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.groupBox2.Size = new System.Drawing.Size(418, 662);
            this.groupBox2.TabIndex = 19;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Upravljanje kasom:";
            // 
            // lblStanjeKase
            // 
            this.lblStanjeKase.AutoSize = true;
            this.lblStanjeKase.Location = new System.Drawing.Point(147, 437);
            this.lblStanjeKase.Name = "lblStanjeKase";
            this.lblStanjeKase.Size = new System.Drawing.Size(64, 25);
            this.lblStanjeKase.TabIndex = 17;
            this.lblStanjeKase.Text = "label9";
            // 
            // btnIzvadiNovac
            // 
            this.btnIzvadiNovac.Location = new System.Drawing.Point(36, 304);
            this.btnIzvadiNovac.Name = "btnIzvadiNovac";
            this.btnIzvadiNovac.Size = new System.Drawing.Size(349, 52);
            this.btnIzvadiNovac.TabIndex = 18;
            this.btnIzvadiNovac.Text = "Izvadi novac";
            this.btnIzvadiNovac.UseVisualStyleBackColor = true;
            this.btnIzvadiNovac.Click += new System.EventHandler(this.btnIzvadiNovac_Click);
            // 
            // FormAdmin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1202, 848);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.panel1);
            this.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "FormAdmin";
            this.Text = "FormAdmin";
            this.panel1.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ComboBox cmbArtikli;
        private System.Windows.Forms.TextBox txtCena;
        private System.Windows.Forms.TextBox txtPopust;
        private System.Windows.Forms.ComboBox cmbDanPopusta;
        private System.Windows.Forms.Label lblTrenutnaKolicina;
        private System.Windows.Forms.TextBox txtDodajKolicinu;
        private System.Windows.Forms.Button btnSacuvajArtikal;
        private System.Windows.Forms.ComboBox cmbApoen;
        private System.Windows.Forms.TextBox txtKolicinaNovca;
        private System.Windows.Forms.Button btnDodajNovac;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button btnIzvadiNovac;
        private System.Windows.Forms.Label lblStanjeKase;
    }
}