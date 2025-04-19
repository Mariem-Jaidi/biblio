namespace biblio
{
    partial class borrow_book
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
            this.prenomtxt = new System.Windows.Forms.TextBox();
            this.CINtxt = new System.Windows.Forms.TextBox();
            this.nomtxt = new System.Windows.Forms.TextBox();
            this.borrowbtn = new System.Windows.Forms.Button();
            this.dateretour = new System.Windows.Forms.DateTimePicker();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // prenomtxt
            // 
            this.prenomtxt.Location = new System.Drawing.Point(307, 88);
            this.prenomtxt.Name = "prenomtxt";
            this.prenomtxt.Size = new System.Drawing.Size(100, 22);
            this.prenomtxt.TabIndex = 0;
            // 
            // CINtxt
            // 
            this.CINtxt.Location = new System.Drawing.Point(307, 221);
            this.CINtxt.Name = "CINtxt";
            this.CINtxt.Size = new System.Drawing.Size(100, 22);
            this.CINtxt.TabIndex = 1;
            // 
            // nomtxt
            // 
            this.nomtxt.Location = new System.Drawing.Point(307, 157);
            this.nomtxt.Name = "nomtxt";
            this.nomtxt.Size = new System.Drawing.Size(100, 22);
            this.nomtxt.TabIndex = 2;
            // 
            // borrowbtn
            // 
            this.borrowbtn.Location = new System.Drawing.Point(307, 348);
            this.borrowbtn.Name = "borrowbtn";
            this.borrowbtn.Size = new System.Drawing.Size(123, 40);
            this.borrowbtn.TabIndex = 3;
            this.borrowbtn.Text = "Emprunter ";
            this.borrowbtn.UseVisualStyleBackColor = true;
            this.borrowbtn.Click += new System.EventHandler(this.borrowbtn_Click);
            // 
            // dateretour
            // 
            this.dateretour.Location = new System.Drawing.Point(270, 280);
            this.dateretour.Name = "dateretour";
            this.dateretour.Size = new System.Drawing.Size(269, 22);
            this.dateretour.TabIndex = 4;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(159, 88);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(66, 16);
            this.label1.TabIndex = 5;
            this.label1.Text = "PRENOM";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(159, 160);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(38, 16);
            this.label2.TabIndex = 6;
            this.label2.Text = "NOM";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(159, 224);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(29, 16);
            this.label3.TabIndex = 7;
            this.label3.Text = "CIN";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(114, 285);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(138, 16);
            this.label4.TabIndex = 8;
            this.label4.Text = "Date de retour du livre";
            // 
            // borrow_book
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dateretour);
            this.Controls.Add(this.borrowbtn);
            this.Controls.Add(this.nomtxt);
            this.Controls.Add(this.CINtxt);
            this.Controls.Add(this.prenomtxt);
            this.Name = "borrow_book";
            this.Text = "borrow_book";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox prenomtxt;
        private System.Windows.Forms.TextBox CINtxt;
        private System.Windows.Forms.TextBox nomtxt;
        private System.Windows.Forms.Button borrowbtn;
        private System.Windows.Forms.DateTimePicker dateretour;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
    }
}