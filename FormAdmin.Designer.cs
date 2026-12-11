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
            this.SuspendLayout();
            // 
            // cmbArtikli
            // 
            this.cmbArtikli.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbArtikli.FormattingEnabled = true;
            this.cmbArtikli.Location = new System.Drawing.Point(847, 86);
            this.cmbArtikli.Name = "cmbArtikli";
            this.cmbArtikli.Size = new System.Drawing.Size(121, 24);
            this.cmbArtikli.TabIndex = 0;
            // 
            // txtCena
            // 
            this.txtCena.Location = new System.Drawing.Point(850, 137);
            this.txtCena.Name = "txtCena";
            this.txtCena.Size = new System.Drawing.Size(118, 22);
            this.txtCena.TabIndex = 1;
            // 
            // txtPopust
            // 
            this.txtPopust.Location = new System.Drawing.Point(850, 193);
            this.txtPopust.Name = "txtPopust";
            this.txtPopust.Size = new System.Drawing.Size(118, 22);
            this.txtPopust.TabIndex = 2;
            // 
            // cmbDanPopusta
            // 
            this.cmbDanPopusta.FormattingEnabled = true;
            this.cmbDanPopusta.Location = new System.Drawing.Point(847, 328);
            this.cmbDanPopusta.Name = "cmbDanPopusta";
            this.cmbDanPopusta.Size = new System.Drawing.Size(121, 24);
            this.cmbDanPopusta.TabIndex = 3;
            // 
            // lblTrenutnaKolicina
            // 
            this.lblTrenutnaKolicina.Location = new System.Drawing.Point(847, 385);
            this.lblTrenutnaKolicina.Name = "lblTrenutnaKolicina";
            this.lblTrenutnaKolicina.Size = new System.Drawing.Size(175, 28);
            this.lblTrenutnaKolicina.TabIndex = 4;
            this.lblTrenutnaKolicina.Text = "Trenutno na stanju: 0 / 10";
            // 
            // txtDodajKolicinu
            // 
            this.txtDodajKolicinu.Location = new System.Drawing.Point(847, 429);
            this.txtDodajKolicinu.Name = "txtDodajKolicinu";
            this.txtDodajKolicinu.Size = new System.Drawing.Size(100, 22);
            this.txtDodajKolicinu.TabIndex = 5;
            this.txtDodajKolicinu.Text = "0";
            // 
            // btnSacuvajArtikal
            // 
            this.btnSacuvajArtikal.Location = new System.Drawing.Point(847, 476);
            this.btnSacuvajArtikal.Name = "btnSacuvajArtikal";
            this.btnSacuvajArtikal.Size = new System.Drawing.Size(196, 23);
            this.btnSacuvajArtikal.TabIndex = 6;
            this.btnSacuvajArtikal.Text = "Sačuvaj izmene artikla";
            this.btnSacuvajArtikal.UseVisualStyleBackColor = true;
            // 
            // cmbApoen
            // 
            this.cmbApoen.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbApoen.FormattingEnabled = true;
            this.cmbApoen.Location = new System.Drawing.Point(180, 86);
            this.cmbApoen.Name = "cmbApoen";
            this.cmbApoen.Size = new System.Drawing.Size(121, 24);
            this.cmbApoen.TabIndex = 7;
            // 
            // txtKolicinaNovca
            // 
            this.txtKolicinaNovca.Location = new System.Drawing.Point(180, 137);
            this.txtKolicinaNovca.Name = "txtKolicinaNovca";
            this.txtKolicinaNovca.Size = new System.Drawing.Size(100, 22);
            this.txtKolicinaNovca.TabIndex = 8;
            this.txtKolicinaNovca.Text = "10";
            // 
            // btnDodajNovac
            // 
            this.btnDodajNovac.Location = new System.Drawing.Point(180, 192);
            this.btnDodajNovac.Name = "btnDodajNovac";
            this.btnDodajNovac.Size = new System.Drawing.Size(132, 23);
            this.btnDodajNovac.TabIndex = 9;
            this.btnDodajNovac.Text = "Dopuni kasu";
            this.btnDodajNovac.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.label1.Location = new System.Drawing.Point(782, 86);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(69, 24);
            this.label1.TabIndex = 10;
            this.label1.Text = "Artikal:";
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.label2.Location = new System.Drawing.Point(782, 137);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(69, 23);
            this.label2.TabIndex = 11;
            this.label2.Text = "Cena:";
            // 
            // label3
            // 
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.label3.Location = new System.Drawing.Point(751, 193);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(100, 23);
            this.label3.TabIndex = 12;
            this.label3.Text = "Popust(%):";
            // 
            // label4
            // 
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.label4.Location = new System.Drawing.Point(722, 329);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(119, 23);
            this.label4.TabIndex = 13;
            this.label4.Text = "Dan popusta:";
            // 
            // label5
            // 
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.label5.Location = new System.Drawing.Point(712, 429);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(129, 22);
            this.label5.TabIndex = 14;
            this.label5.Text = "Dodaj komada:";
            // 
            // label6
            // 
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.label6.Location = new System.Drawing.Point(110, 87);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(64, 23);
            this.label6.TabIndex = 15;
            this.label6.Text = "Apoen:";
            // 
            // label7
            // 
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.label7.Location = new System.Drawing.Point(96, 193);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(78, 23);
            this.label7.TabIndex = 16;
            this.label7.Text = "Kolicina:";
            // 
            // FormAdmin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1090, 641);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnDodajNovac);
            this.Controls.Add(this.txtKolicinaNovca);
            this.Controls.Add(this.cmbApoen);
            this.Controls.Add(this.btnSacuvajArtikal);
            this.Controls.Add(this.txtDodajKolicinu);
            this.Controls.Add(this.lblTrenutnaKolicina);
            this.Controls.Add(this.cmbDanPopusta);
            this.Controls.Add(this.txtPopust);
            this.Controls.Add(this.txtCena);
            this.Controls.Add(this.cmbArtikli);
            this.Name = "FormAdmin";
            this.Text = "FormAdmin";
            this.ResumeLayout(false);
            this.PerformLayout();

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
    }
}