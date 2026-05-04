namespace BaBa_LuxCar.Forms
{
    partial class KundeForm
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            txtVorname = new TextBox();
            txtNachname = new TextBox();
            txtEmail = new TextBox();
            txtTelefon = new TextBox();
            txtAdresse = new TextBox();
            chkFuehrerschein = new CheckBox();
            btnAbbrechen = new Button();
            btnSpeichern = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(20, 20);
            label1.Name = "label1";
            label1.Size = new Size(57, 15);
            label1.TabIndex = 0;
            label1.Text = "Vorname:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(20, 60);
            label2.Name = "label2";
            label2.Size = new Size(68, 15);
            label2.TabIndex = 1;
            label2.Text = "Nachname:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(20, 100);
            label3.Name = "label3";
            label3.Size = new Size(39, 15);
            label3.TabIndex = 2;
            label3.Text = "Email:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(20, 140);
            label4.Name = "label4";
            label4.Size = new Size(52, 15);
            label4.TabIndex = 3;
            label4.Text = "Telefon: ";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(20, 182);
            label5.Name = "label5";
            label5.Size = new Size(54, 15);
            label5.TabIndex = 4;
            label5.Text = "Adresse: ";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(20, 229);
            label6.Name = "label6";
            label6.Size = new Size(75, 15);
            label6.TabIndex = 5;
            label6.Text = "Führerschein";
            // 
            // txtVorname
            // 
            txtVorname.Location = new Point(150, 20);
            txtVorname.Name = "txtVorname";
            txtVorname.Size = new Size(154, 23);
            txtVorname.TabIndex = 6;
            // 
            // txtNachname
            // 
            txtNachname.Location = new Point(150, 60);
            txtNachname.Name = "txtNachname";
            txtNachname.Size = new Size(154, 23);
            txtNachname.TabIndex = 7;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(150, 100);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(154, 23);
            txtEmail.TabIndex = 8;
            // 
            // txtTelefon
            // 
            txtTelefon.Location = new Point(150, 140);
            txtTelefon.Name = "txtTelefon";
            txtTelefon.Size = new Size(154, 23);
            txtTelefon.TabIndex = 9;
            // 
            // txtAdresse
            // 
            txtAdresse.Location = new Point(150, 182);
            txtAdresse.Name = "txtAdresse";
            txtAdresse.Size = new Size(154, 23);
            txtAdresse.TabIndex = 10;
            // 
            // chkFuehrerschein
            // 
            chkFuehrerschein.AutoSize = true;
            chkFuehrerschein.Location = new Point(150, 229);
            chkFuehrerschein.Name = "chkFuehrerschein";
            chkFuehrerschein.Size = new Size(36, 19);
            chkFuehrerschein.TabIndex = 11;
            chkFuehrerschein.Text = "Ja";
            chkFuehrerschein.UseVisualStyleBackColor = true;
            // 
            // btnAbbrechen
            // 
            btnAbbrechen.Location = new Point(20, 292);
            btnAbbrechen.Name = "btnAbbrechen";
            btnAbbrechen.Size = new Size(75, 23);
            btnAbbrechen.TabIndex = 12;
            btnAbbrechen.Text = "Abbrechen";
            btnAbbrechen.UseVisualStyleBackColor = true;
            btnAbbrechen.Click += btnAbbrechen_Click;
            // 
            // btnSpeichern
            // 
            btnSpeichern.Location = new Point(150, 292);
            btnSpeichern.Name = "btnSpeichern";
            btnSpeichern.Size = new Size(75, 23);
            btnSpeichern.TabIndex = 13;
            btnSpeichern.Text = "Speichern";
            btnSpeichern.UseVisualStyleBackColor = true;
            btnSpeichern.Click += btnSpeichern_Click;
            // 
            // KundeForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnSpeichern);
            Controls.Add(btnAbbrechen);
            Controls.Add(chkFuehrerschein);
            Controls.Add(txtAdresse);
            Controls.Add(txtTelefon);
            Controls.Add(txtEmail);
            Controls.Add(txtNachname);
            Controls.Add(txtVorname);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "KundeForm";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private TextBox txtVorname;
        private TextBox txtNachname;
        private TextBox txtEmail;
        private TextBox txtTelefon;
        private TextBox txtAdresse;
        private CheckBox chkFuehrerschein;
        private Button btnAbbrechen;
        private Button btnSpeichern;
    }
}