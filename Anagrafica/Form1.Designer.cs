namespace Anagrafica
{
    partial class Form1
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
            this.LBLCognome = new System.Windows.Forms.Label();
            this.LBLName = new System.Windows.Forms.Label();
            this.TXTcognome = new System.Windows.Forms.TextBox();
            this.TXTnome = new System.Windows.Forms.TextBox();
            this.LBLdata = new System.Windows.Forms.Label();
            this.dtData = new System.Windows.Forms.DateTimePicker();
            this.btnAggiungi = new System.Windows.Forms.Button();
            this.btnCancella = new System.Windows.Forms.Button();
            this.btnPulisci = new System.Windows.Forms.Button();
            this.LstPersone = new System.Windows.Forms.ListBox();
            this.btnModifica = new System.Windows.Forms.Button();
            this.btnRicerca = new System.Windows.Forms.Button();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.salvaConNomeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.caricaFileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.esciToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.txtRicerca = new System.Windows.Forms.TextBox();
            this.lblRicerca = new System.Windows.Forms.Label();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // LBLCognome
            // 
            this.LBLCognome.AutoSize = true;
            this.LBLCognome.Location = new System.Drawing.Point(53, 62);
            this.LBLCognome.Name = "LBLCognome";
            this.LBLCognome.Size = new System.Drawing.Size(60, 15);
            this.LBLCognome.TabIndex = 0;
            this.LBLCognome.Text = "Cognome";
            // 
            // LBLName
            // 
            this.LBLName.AutoSize = true;
            this.LBLName.Location = new System.Drawing.Point(53, 129);
            this.LBLName.Name = "LBLName";
            this.LBLName.Size = new System.Drawing.Size(39, 15);
            this.LBLName.TabIndex = 1;
            this.LBLName.Text = "Name";
            // 
            // TXTcognome
            // 
            this.TXTcognome.Location = new System.Drawing.Point(53, 91);
            this.TXTcognome.Name = "TXTcognome";
            this.TXTcognome.Size = new System.Drawing.Size(126, 23);
            this.TXTcognome.TabIndex = 2;
            // 
            // TXTnome
            // 
            this.TXTnome.Location = new System.Drawing.Point(53, 168);
            this.TXTnome.Name = "TXTnome";
            this.TXTnome.Size = new System.Drawing.Size(126, 23);
            this.TXTnome.TabIndex = 3;
            // 
            // LBLdata
            // 
            this.LBLdata.AutoSize = true;
            this.LBLdata.Location = new System.Drawing.Point(53, 251);
            this.LBLdata.Name = "LBLdata";
            this.LBLdata.Size = new System.Drawing.Size(84, 15);
            this.LBLdata.TabIndex = 4;
            this.LBLdata.Text = "Data di nascita";
            // 
            // dtData
            // 
            this.dtData.Location = new System.Drawing.Point(53, 289);
            this.dtData.Name = "dtData";
            this.dtData.Size = new System.Drawing.Size(200, 23);
            this.dtData.TabIndex = 5;
            // 
            // btnAggiungi
            // 
            this.btnAggiungi.Location = new System.Drawing.Point(38, 318);
            this.btnAggiungi.Name = "btnAggiungi";
            this.btnAggiungi.Size = new System.Drawing.Size(75, 35);
            this.btnAggiungi.TabIndex = 7;
            this.btnAggiungi.Text = "Aggiungi";
            this.btnAggiungi.UseVisualStyleBackColor = true;
            this.btnAggiungi.Click += new System.EventHandler(this.btnAggiungi_Click);
            // 
            // btnCancella
            // 
            this.btnCancella.Location = new System.Drawing.Point(251, 318);
            this.btnCancella.Name = "btnCancella";
            this.btnCancella.Size = new System.Drawing.Size(75, 35);
            this.btnCancella.TabIndex = 8;
            this.btnCancella.Text = "Cancella";
            this.btnCancella.UseVisualStyleBackColor = true;
            this.btnCancella.Click += new System.EventHandler(this.btnCancella_Click);
            // 
            // btnPulisci
            // 
            this.btnPulisci.Location = new System.Drawing.Point(377, 318);
            this.btnPulisci.Name = "btnPulisci";
            this.btnPulisci.Size = new System.Drawing.Size(75, 35);
            this.btnPulisci.TabIndex = 9;
            this.btnPulisci.Text = "Pulisci Campi";
            this.btnPulisci.UseVisualStyleBackColor = true;
            // 
            // LstPersone
            // 
            this.LstPersone.FormattingEnabled = true;
            this.LstPersone.ItemHeight = 15;
            this.LstPersone.Location = new System.Drawing.Point(404, 97);
            this.LstPersone.Name = "LstPersone";
            this.LstPersone.Size = new System.Drawing.Size(184, 169);
            this.LstPersone.TabIndex = 10;
            // 
            // btnModifica
            // 
            this.btnModifica.Location = new System.Drawing.Point(145, 318);
            this.btnModifica.Name = "btnModifica";
            this.btnModifica.Size = new System.Drawing.Size(75, 35);
            this.btnModifica.TabIndex = 6;
            this.btnModifica.Text = "Modifica";
            this.btnModifica.UseVisualStyleBackColor = true;
            // 
            // btnRicerca
            // 
            this.btnRicerca.Location = new System.Drawing.Point(281, 289);
            this.btnRicerca.Name = "btnRicerca";
            this.btnRicerca.Size = new System.Drawing.Size(75, 23);
            this.btnRicerca.TabIndex = 11;
            this.btnRicerca.Text = "Ricerca";
            this.btnRicerca.UseVisualStyleBackColor = true;
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.salvaConNomeToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(800, 24);
            this.menuStrip1.TabIndex = 12;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // salvaConNomeToolStripMenuItem
            // 
            this.salvaConNomeToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.caricaFileToolStripMenuItem,
            this.esciToolStripMenuItem});
            this.salvaConNomeToolStripMenuItem.Name = "salvaConNomeToolStripMenuItem";
            this.salvaConNomeToolStripMenuItem.Size = new System.Drawing.Size(37, 20);
            this.salvaConNomeToolStripMenuItem.Text = "File";
            // 
            // caricaFileToolStripMenuItem
            // 
            this.caricaFileToolStripMenuItem.Name = "caricaFileToolStripMenuItem";
            this.caricaFileToolStripMenuItem.Size = new System.Drawing.Size(128, 22);
            this.caricaFileToolStripMenuItem.Text = "Carica File";
            // 
            // esciToolStripMenuItem
            // 
            this.esciToolStripMenuItem.Name = "esciToolStripMenuItem";
            this.esciToolStripMenuItem.Size = new System.Drawing.Size(128, 22);
            this.esciToolStripMenuItem.Text = "Esci";
            // 
            // txtRicerca
            // 
            this.txtRicerca.Location = new System.Drawing.Point(53, 225);
            this.txtRicerca.Name = "txtRicerca";
            this.txtRicerca.Size = new System.Drawing.Size(126, 23);
            this.txtRicerca.TabIndex = 13;
            // 
            // lblRicerca
            // 
            this.lblRicerca.AutoSize = true;
            this.lblRicerca.Location = new System.Drawing.Point(53, 207);
            this.lblRicerca.Name = "lblRicerca";
            this.lblRicerca.Size = new System.Drawing.Size(45, 15);
            this.lblRicerca.TabIndex = 14;
            this.lblRicerca.Text = "Ricerca";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lblRicerca);
            this.Controls.Add(this.txtRicerca);
            this.Controls.Add(this.btnRicerca);
            this.Controls.Add(this.LstPersone);
            this.Controls.Add(this.btnPulisci);
            this.Controls.Add(this.btnCancella);
            this.Controls.Add(this.btnAggiungi);
            this.Controls.Add(this.btnModifica);
            this.Controls.Add(this.dtData);
            this.Controls.Add(this.LBLdata);
            this.Controls.Add(this.TXTnome);
            this.Controls.Add(this.TXTcognome);
            this.Controls.Add(this.LBLName);
            this.Controls.Add(this.LBLCognome);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Form1";
            this.Text = "Form1";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Label LBLCognome;
        private Label LBLName;
        private TextBox TXTcognome;
        private TextBox TXTnome;
        private Label LBLdata;
        private DateTimePicker dtData;
        private Button btnAggiungi;
        private Button btnCancella;
        private Button btnPulisci;
        private ListBox LstPersone;
        private Button btnModifica;
        private Button btnRicerca;
        private MenuStrip menuStrip1;
        private TextBox txtRicerca;
        private Label lblRicerca;
        private ToolStripMenuItem salvaConNomeToolStripMenuItem;
        private ToolStripMenuItem caricaFileToolStripMenuItem;
        private ToolStripMenuItem esciToolStripMenuItem;
    }
}