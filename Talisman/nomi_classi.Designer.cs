namespace Talisman
{
    partial class nomi_classi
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
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.lbl_giocatore = new System.Windows.Forms.Label();
            this.btn_prossimo = new System.Windows.Forms.Button();
            this.txt_nome = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBox1
            // 
            this.pictureBox1.Location = new System.Drawing.Point(80, 179);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(437, 241);
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // comboBox1
            // 
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Location = new System.Drawing.Point(80, 87);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(121, 21);
            this.comboBox1.TabIndex = 1;
            this.comboBox1.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            // 
            // lbl_giocatore
            // 
            this.lbl_giocatore.AutoSize = true;
            this.lbl_giocatore.Location = new System.Drawing.Point(267, 31);
            this.lbl_giocatore.Name = "lbl_giocatore";
            this.lbl_giocatore.Size = new System.Drawing.Size(62, 13);
            this.lbl_giocatore.TabIndex = 2;
            this.lbl_giocatore.Text = "Giocatore 1";
            // 
            // btn_prossimo
            // 
            this.btn_prossimo.Location = new System.Drawing.Point(261, 449);
            this.btn_prossimo.Name = "btn_prossimo";
            this.btn_prossimo.Size = new System.Drawing.Size(75, 23);
            this.btn_prossimo.TabIndex = 3;
            this.btn_prossimo.Text = "button1";
            this.btn_prossimo.UseVisualStyleBackColor = true;
            this.btn_prossimo.Click += new System.EventHandler(this.btn_prossimo_Click);
            // 
            // txt_nome
            // 
            this.txt_nome.Location = new System.Drawing.Point(417, 88);
            this.txt_nome.Name = "txt_nome";
            this.txt_nome.Size = new System.Drawing.Size(100, 20);
            this.txt_nome.TabIndex = 4;
            this.txt_nome.TextChanged += new System.EventHandler(this.txt_nome_TextChanged);
            // 
            // nomi_classi
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(597, 498);
            this.Controls.Add(this.txt_nome);
            this.Controls.Add(this.btn_prossimo);
            this.Controls.Add(this.lbl_giocatore);
            this.Controls.Add(this.comboBox1);
            this.Controls.Add(this.pictureBox1);
            this.Name = "nomi_classi";
            this.Text = "nomi_classi";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.Label lbl_giocatore;
        private System.Windows.Forms.Button btn_prossimo;
        private System.Windows.Forms.TextBox txt_nome;
    }
}