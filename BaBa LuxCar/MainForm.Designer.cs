namespace BaBa_LuxCar
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            panel1 = new Panel();
            btnLoeschen = new Button();
            btnBearbeiten = new Button();
            btnNeu = new Button();
            label1 = new Label();
            txtSuche = new TextBox();
            dgvFahrzeuge = new DataGridView();
            tabPage2 = new TabPage();
            dgvKunden = new DataGridView();
            panel2 = new Panel();
            btnLoeschenKunde = new Button();
            btnBearbeitenKunde = new Button();
            btnNeuKunde = new Button();
            txtSucheKunde = new TextBox();
            label2 = new Label();
            tabPage3 = new TabPage();
            dgvMiet = new DataGridView();
            panel3 = new Panel();
            btnLoeschenMiet = new Button();
            label3 = new Label();
            btnNeuMiet = new Button();
            txtSucheMiet = new TextBox();
            tabPage4 = new TabPage();
            dgvLeasing = new DataGridView();
            panelLeasing = new Panel();
            btnNeuLeasing = new Button();
            btnLoeschenLeasing = new Button();
            tabPage5 = new TabPage();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            label10 = new Label();
            lblVerfuegbar = new Label();
            lblVermietet = new Label();
            lblVerleast = new Label();
            lblAktivMiet = new Label();
            lblAktivLeasing = new Label();
            lblUmsatzMiet = new Label();
            lblUmsatzLeasing = new Label();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvFahrzeuge).BeginInit();
            tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvKunden).BeginInit();
            panel2.SuspendLayout();
            tabPage3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMiet).BeginInit();
            panel3.SuspendLayout();
            tabPage4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLeasing).BeginInit();
            panelLeasing.SuspendLayout();
            tabPage5.SuspendLayout();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.AccessibleName = "";
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Controls.Add(tabPage3);
            tabControl1.Controls.Add(tabPage4);
            tabControl1.Controls.Add(tabPage5);
            tabControl1.Location = new Point(0, 3);
            tabControl1.Margin = new Padding(3, 2, 3, 2);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(704, 332);
            tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(panel1);
            tabPage1.Controls.Add(dgvFahrzeuge);
            tabPage1.Location = new Point(4, 24);
            tabPage1.Margin = new Padding(3, 2, 3, 2);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3, 2, 3, 2);
            tabPage1.Size = new Size(696, 304);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Fahrzeuge";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // panel1
            // 
            panel1.Controls.Add(btnLoeschen);
            panel1.Controls.Add(btnBearbeiten);
            panel1.Controls.Add(btnNeu);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(txtSuche);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(3, 2);
            panel1.Margin = new Padding(3, 2, 3, 2);
            panel1.Name = "panel1";
            panel1.Size = new Size(690, 38);
            panel1.TabIndex = 3;
            // 
            // btnLoeschen
            // 
            btnLoeschen.Location = new Point(466, 8);
            btnLoeschen.Margin = new Padding(3, 2, 3, 2);
            btnLoeschen.Name = "btnLoeschen";
            btnLoeschen.Size = new Size(82, 22);
            btnLoeschen.TabIndex = 4;
            btnLoeschen.Text = "Löschen";
            btnLoeschen.UseVisualStyleBackColor = true;
            btnLoeschen.Click += btnLoeschen_Click;
            // 
            // btnBearbeiten
            // 
            btnBearbeiten.Location = new Point(370, 8);
            btnBearbeiten.Margin = new Padding(3, 2, 3, 2);
            btnBearbeiten.Name = "btnBearbeiten";
            btnBearbeiten.Size = new Size(82, 22);
            btnBearbeiten.TabIndex = 3;
            btnBearbeiten.Text = "Bearbeiten";
            btnBearbeiten.UseVisualStyleBackColor = true;
            // 
            // btnNeu
            // 
            btnNeu.Location = new Point(271, 8);
            btnNeu.Margin = new Padding(3, 2, 3, 2);
            btnNeu.Name = "btnNeu";
            btnNeu.Size = new Size(82, 22);
            btnNeu.TabIndex = 2;
            btnNeu.Text = "Neu";
            btnNeu.UseVisualStyleBackColor = true;
            btnNeu.Click += btnNeu_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(117, 15);
            label1.Name = "label1";
            label1.Size = new Size(42, 15);
            label1.TabIndex = 1;
            label1.Text = "Suche:";
            // 
            // txtSuche
            // 
            txtSuche.Location = new Point(11, 10);
            txtSuche.Margin = new Padding(3, 2, 3, 2);
            txtSuche.Name = "txtSuche";
            txtSuche.Size = new Size(110, 23);
            txtSuche.TabIndex = 0;
            txtSuche.TextChanged += txtSuche_TextChanged;
            // 
            // dgvFahrzeuge
            // 
            dgvFahrzeuge.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvFahrzeuge.Location = new Point(6, 44);
            dgvFahrzeuge.Margin = new Padding(3, 2, 3, 2);
            dgvFahrzeuge.Name = "dgvFahrzeuge";
            dgvFahrzeuge.RowHeadersWidth = 51;
            dgvFahrzeuge.Size = new Size(687, 258);
            dgvFahrzeuge.TabIndex = 2;
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(dgvKunden);
            tabPage2.Controls.Add(panel2);
            tabPage2.Location = new Point(4, 24);
            tabPage2.Margin = new Padding(3, 2, 3, 2);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3, 2, 3, 2);
            tabPage2.Size = new Size(696, 304);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Kunden";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // dgvKunden
            // 
            dgvKunden.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvKunden.Location = new Point(0, 52);
            dgvKunden.Name = "dgvKunden";
            dgvKunden.RowHeadersWidth = 51;
            dgvKunden.Size = new Size(696, 252);
            dgvKunden.TabIndex = 1;
            // 
            // panel2
            // 
            panel2.Controls.Add(btnLoeschenKunde);
            panel2.Controls.Add(btnBearbeitenKunde);
            panel2.Controls.Add(btnNeuKunde);
            panel2.Controls.Add(txtSucheKunde);
            panel2.Controls.Add(label2);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(3, 2);
            panel2.Name = "panel2";
            panel2.Size = new Size(690, 50);
            panel2.TabIndex = 0;
            // 
            // btnLoeschenKunde
            // 
            btnLoeschenKunde.Location = new Point(495, 19);
            btnLoeschenKunde.Name = "btnLoeschenKunde";
            btnLoeschenKunde.Size = new Size(75, 23);
            btnLoeschenKunde.TabIndex = 4;
            btnLoeschenKunde.Text = "Löschen";
            btnLoeschenKunde.UseVisualStyleBackColor = true;
            btnLoeschenKunde.Click += btnLoeschenKunde_Click;
            // 
            // btnBearbeitenKunde
            // 
            btnBearbeitenKunde.Location = new Point(389, 19);
            btnBearbeitenKunde.Name = "btnBearbeitenKunde";
            btnBearbeitenKunde.Size = new Size(75, 23);
            btnBearbeitenKunde.TabIndex = 3;
            btnBearbeitenKunde.Text = "Bearbeiten";
            btnBearbeitenKunde.UseVisualStyleBackColor = true;
            btnBearbeitenKunde.Click += btnBearbeitenKunde_Click;
            // 
            // btnNeuKunde
            // 
            btnNeuKunde.Location = new Point(284, 19);
            btnNeuKunde.Name = "btnNeuKunde";
            btnNeuKunde.Size = new Size(75, 23);
            btnNeuKunde.TabIndex = 2;
            btnNeuKunde.Text = "Neu";
            btnNeuKunde.UseVisualStyleBackColor = true;
            btnNeuKunde.Click += btnNeuKunde_Click;
            // 
            // txtSucheKunde
            // 
            txtSucheKunde.Location = new Point(67, 16);
            txtSucheKunde.Name = "txtSucheKunde";
            txtSucheKunde.Size = new Size(100, 23);
            txtSucheKunde.TabIndex = 1;
            txtSucheKunde.TextChanged += txtSucheKunde_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(19, 19);
            label2.Name = "label2";
            label2.Size = new Size(42, 15);
            label2.TabIndex = 0;
            label2.Text = "Suche:";
            // 
            // tabPage3
            // 
            tabPage3.Controls.Add(dgvMiet);
            tabPage3.Controls.Add(panel3);
            tabPage3.Location = new Point(4, 24);
            tabPage3.Margin = new Padding(3, 2, 3, 2);
            tabPage3.Name = "tabPage3";
            tabPage3.Padding = new Padding(3, 2, 3, 2);
            tabPage3.Size = new Size(696, 304);
            tabPage3.TabIndex = 2;
            tabPage3.Text = "Mietverträge";
            tabPage3.UseVisualStyleBackColor = true;
            // 
            // dgvMiet
            // 
            dgvMiet.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMiet.Location = new Point(0, 42);
            dgvMiet.Margin = new Padding(3, 2, 3, 2);
            dgvMiet.Name = "dgvMiet";
            dgvMiet.RowHeadersWidth = 51;
            dgvMiet.Size = new Size(695, 189);
            dgvMiet.TabIndex = 1;
            // 
            // panel3
            // 
            panel3.Controls.Add(btnLoeschenMiet);
            panel3.Controls.Add(label3);
            panel3.Controls.Add(btnNeuMiet);
            panel3.Controls.Add(txtSucheMiet);
            panel3.Dock = DockStyle.Top;
            panel3.Location = new Point(3, 2);
            panel3.Margin = new Padding(3, 2, 3, 2);
            panel3.Name = "panel3";
            panel3.Size = new Size(690, 38);
            panel3.TabIndex = 0;
            // 
            // btnLoeschenMiet
            // 
            btnLoeschenMiet.Location = new Point(584, 14);
            btnLoeschenMiet.Margin = new Padding(3, 2, 3, 2);
            btnLoeschenMiet.Name = "btnLoeschenMiet";
            btnLoeschenMiet.Size = new Size(82, 22);
            btnLoeschenMiet.TabIndex = 4;
            btnLoeschenMiet.Text = "Löschen";
            btnLoeschenMiet.UseVisualStyleBackColor = true;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(4, 10);
            label3.Name = "label3";
            label3.Size = new Size(42, 15);
            label3.TabIndex = 1;
            label3.Text = "Suche:";
            // 
            // btnNeuMiet
            // 
            btnNeuMiet.Location = new Point(385, 14);
            btnNeuMiet.Margin = new Padding(3, 2, 3, 2);
            btnNeuMiet.Name = "btnNeuMiet";
            btnNeuMiet.Size = new Size(173, 22);
            btnNeuMiet.TabIndex = 3;
            btnNeuMiet.Text = "Neuer Vertrag";
            btnNeuMiet.UseVisualStyleBackColor = true;
            btnNeuMiet.Click += btnNeuMiet_Click;
            // 
            // txtSucheMiet
            // 
            txtSucheMiet.Location = new Point(54, 8);
            txtSucheMiet.Margin = new Padding(3, 2, 3, 2);
            txtSucheMiet.Name = "txtSucheMiet";
            txtSucheMiet.Size = new Size(110, 23);
            txtSucheMiet.TabIndex = 2;
            txtSucheMiet.TextChanged += txtSucheMiet_TextChanged;
            // 
            // tabPage4
            // 
            tabPage4.Controls.Add(dgvLeasing);
            tabPage4.Controls.Add(panelLeasing);
            tabPage4.Location = new Point(4, 24);
            tabPage4.Margin = new Padding(3, 2, 3, 2);
            tabPage4.Name = "tabPage4";
            tabPage4.Padding = new Padding(3, 2, 3, 2);
            tabPage4.Size = new Size(696, 304);
            tabPage4.TabIndex = 3;
            tabPage4.Text = "Leasingverträge";
            tabPage4.UseVisualStyleBackColor = true;
            // 
            // dgvLeasing
            // 
            dgvLeasing.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvLeasing.Location = new Point(-4, 58);
            dgvLeasing.Name = "dgvLeasing";
            dgvLeasing.Size = new Size(704, 250);
            dgvLeasing.TabIndex = 1;
            // 
            // panelLeasing
            // 
            panelLeasing.Controls.Add(btnNeuLeasing);
            panelLeasing.Controls.Add(btnLoeschenLeasing);
            panelLeasing.Dock = DockStyle.Top;
            panelLeasing.Location = new Point(3, 2);
            panelLeasing.Name = "panelLeasing";
            panelLeasing.Size = new Size(690, 50);
            panelLeasing.TabIndex = 0;
            // 
            // btnNeuLeasing
            // 
            btnNeuLeasing.Location = new Point(14, 12);
            btnNeuLeasing.Name = "btnNeuLeasing";
            btnNeuLeasing.Size = new Size(133, 23);
            btnNeuLeasing.TabIndex = 1;
            btnNeuLeasing.Text = "Neuer Vertrag";
            btnNeuLeasing.UseVisualStyleBackColor = true;
            btnNeuLeasing.Click += btnNeuLeasing_Click;
            // 
            // btnLoeschenLeasing
            // 
            btnLoeschenLeasing.Location = new Point(165, 12);
            btnLoeschenLeasing.Name = "btnLoeschenLeasing";
            btnLoeschenLeasing.Size = new Size(75, 23);
            btnLoeschenLeasing.TabIndex = 2;
            btnLoeschenLeasing.Text = "Löschen";
            btnLoeschenLeasing.UseVisualStyleBackColor = true;
            btnLoeschenLeasing.Click += btnLoeschenLeasing_Click;
            // 
            // tabPage5
            // 
            tabPage5.Controls.Add(lblUmsatzLeasing);
            tabPage5.Controls.Add(lblUmsatzMiet);
            tabPage5.Controls.Add(lblAktivLeasing);
            tabPage5.Controls.Add(lblAktivMiet);
            tabPage5.Controls.Add(lblVerleast);
            tabPage5.Controls.Add(lblVermietet);
            tabPage5.Controls.Add(lblVerfuegbar);
            tabPage5.Controls.Add(label10);
            tabPage5.Controls.Add(label9);
            tabPage5.Controls.Add(label8);
            tabPage5.Controls.Add(label7);
            tabPage5.Controls.Add(label6);
            tabPage5.Controls.Add(label5);
            tabPage5.Controls.Add(label4);
            tabPage5.Location = new Point(4, 24);
            tabPage5.Margin = new Padding(3, 2, 3, 2);
            tabPage5.Name = "tabPage5";
            tabPage5.Padding = new Padding(3, 2, 3, 2);
            tabPage5.Size = new Size(696, 304);
            tabPage5.TabIndex = 4;
            tabPage5.Text = "Statistik";
            tabPage5.UseVisualStyleBackColor = true;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(19, 17);
            label4.Name = "label4";
            label4.Size = new Size(124, 15);
            label4.TabIndex = 0;
            label4.Text = "Verfügbare Fahrzeuge:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(19, 56);
            label5.Name = "label5";
            label5.Size = new Size(123, 15);
            label5.TabIndex = 1;
            label5.Text = "Vermietete Fahrzeuge:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(19, 97);
            label6.Name = "label6";
            label6.Size = new Size(111, 15);
            label6.TabIndex = 2;
            label6.Text = "Geleaste Fahrzeuge:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(19, 140);
            label7.Name = "label7";
            label7.Size = new Size(113, 15);
            label7.TabIndex = 3;
            label7.Text = "Aktive Mietverträge:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(19, 189);
            label8.Name = "label8";
            label8.Size = new Size(129, 15);
            label8.TabIndex = 4;
            label8.Text = "Aktive Leasingverträge:";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(19, 236);
            label9.Name = "label9";
            label9.Size = new Size(121, 15);
            label9.TabIndex = 5;
            label9.Text = "Gesamtumsatz Miete:";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(19, 272);
            label10.Name = "label10";
            label10.Size = new Size(131, 15);
            label10.TabIndex = 6;
            label10.Text = "Gesamtumsatz Leasing:";
            // 
            // lblVerfuegbar
            // 
            lblVerfuegbar.AutoSize = true;
            lblVerfuegbar.Location = new Point(207, 17);
            lblVerfuegbar.Name = "lblVerfuegbar";
            lblVerfuegbar.Size = new Size(13, 15);
            lblVerfuegbar.TabIndex = 7;
            lblVerfuegbar.Text = "0";
            // 
            // lblVermietet
            // 
            lblVermietet.AutoSize = true;
            lblVermietet.Location = new Point(207, 56);
            lblVermietet.Name = "lblVermietet";
            lblVermietet.Size = new Size(13, 15);
            lblVermietet.TabIndex = 8;
            lblVermietet.Text = "0";
            // 
            // lblVerleast
            // 
            lblVerleast.AutoSize = true;
            lblVerleast.Location = new Point(207, 97);
            lblVerleast.Name = "lblVerleast";
            lblVerleast.Size = new Size(13, 15);
            lblVerleast.TabIndex = 9;
            lblVerleast.Text = "0";
            // 
            // lblAktivMiet
            // 
            lblAktivMiet.AutoSize = true;
            lblAktivMiet.Location = new Point(207, 140);
            lblAktivMiet.Name = "lblAktivMiet";
            lblAktivMiet.Size = new Size(13, 15);
            lblAktivMiet.TabIndex = 10;
            lblAktivMiet.Text = "0";
            lblAktivMiet.Click += lblAktivMiet_Click;
            // 
            // lblAktivLeasing
            // 
            lblAktivLeasing.AutoSize = true;
            lblAktivLeasing.Location = new Point(207, 189);
            lblAktivLeasing.Name = "lblAktivLeasing";
            lblAktivLeasing.Size = new Size(13, 15);
            lblAktivLeasing.TabIndex = 11;
            lblAktivLeasing.Text = "0";
            // 
            // lblUmsatzMiet
            // 
            lblUmsatzMiet.AutoSize = true;
            lblUmsatzMiet.Location = new Point(207, 236);
            lblUmsatzMiet.Name = "lblUmsatzMiet";
            lblUmsatzMiet.Size = new Size(37, 15);
            lblUmsatzMiet.TabIndex = 12;
            lblUmsatzMiet.Text = "0,00 €";
            // 
            // lblUmsatzLeasing
            // 
            lblUmsatzLeasing.AutoSize = true;
            lblUmsatzLeasing.Location = new Point(207, 272);
            lblUmsatzLeasing.Name = "lblUmsatzLeasing";
            lblUmsatzLeasing.Size = new Size(37, 15);
            lblUmsatzLeasing.TabIndex = 13;
            lblUmsatzLeasing.Text = "0,00 €";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(700, 338);
            Controls.Add(tabControl1);
            Margin = new Padding(3, 2, 3, 2);
            Name = "MainForm";
            Text = "BaBa LuxCar";
            WindowState = FormWindowState.Maximized;
            Load += MainForm_Load;
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvFahrzeuge).EndInit();
            tabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvKunden).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            tabPage3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvMiet).EndInit();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            tabPage4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvLeasing).EndInit();
            panelLeasing.ResumeLayout(false);
            tabPage5.ResumeLayout(false);
            tabPage5.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabControl1;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private TabPage tabPage3;
        private TabPage tabPage4;
        private TabPage tabPage5;
        private Label label1;
        private TextBox txtSuche;
        private DataGridView dgvFahrzeuge;
        private Panel panel1;
        private Button btnLoeschen;
        private Button btnBearbeiten;
        private Button btnNeu;
        private Panel panel2;
        private TextBox txtSucheKunde;
        private Label label2;
        private Button btnLoeschenKunde;
        private Button btnBearbeitenKunde;
        private Button btnNeuKunde;
        private DataGridView dgvKunden;
        private TextBox txtSucheMiet;
        private Label label3;
        private Panel panel3;
        private DataGridView dgvMiet;
        private Button btnLoeschenMiet;
        private Button btnNeuMiet;
        private Panel panelLeasing;
        private DataGridView dgvLeasing;
        private Button btnNeuLeasing;
        private Button btnLoeschenLeasing;
        private Label lblUmsatzLeasing;
        private Label lblUmsatzMiet;
        private Label lblAktivLeasing;
        private Label lblAktivMiet;
        private Label lblVerleast;
        private Label lblVermietet;
        private Label lblVerfuegbar;
        private Label label10;
        private Label label9;
        private Label label8;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label4;
    }
}
