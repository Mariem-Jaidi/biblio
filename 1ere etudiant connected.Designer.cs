namespace biblio
{
    partial class _1ere_biblio_conncted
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
            this.components = new System.ComponentModel.Container();
            this.searchtxtbox = new System.Windows.Forms.TextBox();
            this.genrecombo = new System.Windows.Forms.ComboBox();
            this.cherchebtn = new System.Windows.Forms.Button();
            this.bIGestionDeBibliothéque20242025BindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.bibiothèqueDataSet = new biblio.bibiothèqueDataSet();
            this._1BI_gestion_de_bibliothéque_2024_2025TableAdapter = new biblio.bibiothèqueDataSetTableAdapters._1BI_gestion_de_bibliothéque_2024_2025TableAdapter();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.nDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.bIBIDDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.iTEMIDDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.codebarreDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dCREATIONDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dMODIFDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.inventaireDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.titreDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.auteurDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.localeDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.staffNoteDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.publicNoteDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.iSBNADataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.iSBNZDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.itemclassDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.bDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.nbPageDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dateeditionDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.editeurDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.prixDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.etatDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Emprunter = new System.Windows.Forms.DataGridViewButtonColumn();
            ((System.ComponentModel.ISupportInitialize)(this.bIGestionDeBibliothéque20242025BindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bibiothèqueDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // searchtxtbox
            // 
            this.searchtxtbox.Location = new System.Drawing.Point(51, 21);
            this.searchtxtbox.Name = "searchtxtbox";
            this.searchtxtbox.Size = new System.Drawing.Size(221, 22);
            this.searchtxtbox.TabIndex = 0;
            this.searchtxtbox.TextChanged += new System.EventHandler(this.searchtxtbox_TextChanged);
            // 
            // genrecombo
            // 
            this.genrecombo.FormattingEnabled = true;
            this.genrecombo.Items.AddRange(new object[] {
            "Title",
            "Author"});
            this.genrecombo.Location = new System.Drawing.Point(302, 21);
            this.genrecombo.Name = "genrecombo";
            this.genrecombo.Size = new System.Drawing.Size(121, 24);
            this.genrecombo.TabIndex = 1;
            // 
            // cherchebtn
            // 
            this.cherchebtn.Location = new System.Drawing.Point(483, 22);
            this.cherchebtn.Name = "cherchebtn";
            this.cherchebtn.Size = new System.Drawing.Size(75, 23);
            this.cherchebtn.TabIndex = 3;
            this.cherchebtn.Text = "SEARCH";
            this.cherchebtn.UseVisualStyleBackColor = true;
            // 
            // bIGestionDeBibliothéque20242025BindingSource
            // 
            this.bIGestionDeBibliothéque20242025BindingSource.DataMember = "1BI gestion de bibliothéque 2024-2025";
            this.bIGestionDeBibliothéque20242025BindingSource.DataSource = this.bibiothèqueDataSet;
            // 
            // bibiothèqueDataSet
            // 
            this.bibiothèqueDataSet.DataSetName = "bibiothèqueDataSet";
            this.bibiothèqueDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // _1BI_gestion_de_bibliothéque_2024_2025TableAdapter
            // 
            this._1BI_gestion_de_bibliothéque_2024_2025TableAdapter.ClearBeforeFill = true;
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.AllowUserToOrderColumns = true;
            this.dataGridView1.AutoGenerateColumns = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.nDataGridViewTextBoxColumn,
            this.bIBIDDataGridViewTextBoxColumn,
            this.iTEMIDDataGridViewTextBoxColumn,
            this.codebarreDataGridViewTextBoxColumn,
            this.dCREATIONDataGridViewTextBoxColumn,
            this.dMODIFDataGridViewTextBoxColumn,
            this.inventaireDataGridViewTextBoxColumn,
            this.titreDataGridViewTextBoxColumn,
            this.auteurDataGridViewTextBoxColumn,
            this.localeDataGridViewTextBoxColumn,
            this.staffNoteDataGridViewTextBoxColumn,
            this.publicNoteDataGridViewTextBoxColumn,
            this.iSBNADataGridViewTextBoxColumn,
            this.iSBNZDataGridViewTextBoxColumn,
            this.itemclassDataGridViewTextBoxColumn,
            this.bDataGridViewTextBoxColumn,
            this.nbPageDataGridViewTextBoxColumn,
            this.dateeditionDataGridViewTextBoxColumn,
            this.editeurDataGridViewTextBoxColumn,
            this.prixDataGridViewTextBoxColumn,
            this.etatDataGridViewTextBoxColumn,
            this.Emprunter});
            this.dataGridView1.DataSource = this.bIGestionDeBibliothéque20242025BindingSource;
            this.dataGridView1.Location = new System.Drawing.Point(13, 76);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(928, 319);
            this.dataGridView1.TabIndex = 6;
            this.dataGridView1.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellClick);
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // nDataGridViewTextBoxColumn
            // 
            this.nDataGridViewTextBoxColumn.DataPropertyName = "N";
            this.nDataGridViewTextBoxColumn.HeaderText = "N";
            this.nDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.nDataGridViewTextBoxColumn.Name = "nDataGridViewTextBoxColumn";
            this.nDataGridViewTextBoxColumn.ReadOnly = true;
            this.nDataGridViewTextBoxColumn.Visible = false;
            this.nDataGridViewTextBoxColumn.Width = 125;
            // 
            // bIBIDDataGridViewTextBoxColumn
            // 
            this.bIBIDDataGridViewTextBoxColumn.DataPropertyName = "BIBID";
            this.bIBIDDataGridViewTextBoxColumn.HeaderText = "BIBID";
            this.bIBIDDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.bIBIDDataGridViewTextBoxColumn.Name = "bIBIDDataGridViewTextBoxColumn";
            this.bIBIDDataGridViewTextBoxColumn.ReadOnly = true;
            this.bIBIDDataGridViewTextBoxColumn.Visible = false;
            this.bIBIDDataGridViewTextBoxColumn.Width = 125;
            // 
            // iTEMIDDataGridViewTextBoxColumn
            // 
            this.iTEMIDDataGridViewTextBoxColumn.DataPropertyName = "ITEMID";
            this.iTEMIDDataGridViewTextBoxColumn.HeaderText = "ITEMID";
            this.iTEMIDDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.iTEMIDDataGridViewTextBoxColumn.Name = "iTEMIDDataGridViewTextBoxColumn";
            this.iTEMIDDataGridViewTextBoxColumn.ReadOnly = true;
            this.iTEMIDDataGridViewTextBoxColumn.Visible = false;
            this.iTEMIDDataGridViewTextBoxColumn.Width = 125;
            // 
            // codebarreDataGridViewTextBoxColumn
            // 
            this.codebarreDataGridViewTextBoxColumn.DataPropertyName = "Code_barre";
            this.codebarreDataGridViewTextBoxColumn.HeaderText = "Code_barre";
            this.codebarreDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.codebarreDataGridViewTextBoxColumn.Name = "codebarreDataGridViewTextBoxColumn";
            this.codebarreDataGridViewTextBoxColumn.ReadOnly = true;
            this.codebarreDataGridViewTextBoxColumn.Visible = false;
            this.codebarreDataGridViewTextBoxColumn.Width = 125;
            // 
            // dCREATIONDataGridViewTextBoxColumn
            // 
            this.dCREATIONDataGridViewTextBoxColumn.DataPropertyName = "D_CREATION";
            this.dCREATIONDataGridViewTextBoxColumn.HeaderText = "D_CREATION";
            this.dCREATIONDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.dCREATIONDataGridViewTextBoxColumn.Name = "dCREATIONDataGridViewTextBoxColumn";
            this.dCREATIONDataGridViewTextBoxColumn.ReadOnly = true;
            this.dCREATIONDataGridViewTextBoxColumn.Visible = false;
            this.dCREATIONDataGridViewTextBoxColumn.Width = 125;
            // 
            // dMODIFDataGridViewTextBoxColumn
            // 
            this.dMODIFDataGridViewTextBoxColumn.DataPropertyName = "D_MODIF";
            this.dMODIFDataGridViewTextBoxColumn.HeaderText = "D_MODIF";
            this.dMODIFDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.dMODIFDataGridViewTextBoxColumn.Name = "dMODIFDataGridViewTextBoxColumn";
            this.dMODIFDataGridViewTextBoxColumn.ReadOnly = true;
            this.dMODIFDataGridViewTextBoxColumn.Visible = false;
            this.dMODIFDataGridViewTextBoxColumn.Width = 125;
            // 
            // inventaireDataGridViewTextBoxColumn
            // 
            this.inventaireDataGridViewTextBoxColumn.DataPropertyName = "Inventaire";
            this.inventaireDataGridViewTextBoxColumn.HeaderText = "Inventaire";
            this.inventaireDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.inventaireDataGridViewTextBoxColumn.Name = "inventaireDataGridViewTextBoxColumn";
            this.inventaireDataGridViewTextBoxColumn.ReadOnly = true;
            this.inventaireDataGridViewTextBoxColumn.Width = 125;
            // 
            // titreDataGridViewTextBoxColumn
            // 
            this.titreDataGridViewTextBoxColumn.DataPropertyName = "Titre";
            this.titreDataGridViewTextBoxColumn.HeaderText = "Titre";
            this.titreDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.titreDataGridViewTextBoxColumn.Name = "titreDataGridViewTextBoxColumn";
            this.titreDataGridViewTextBoxColumn.ReadOnly = true;
            this.titreDataGridViewTextBoxColumn.Width = 125;
            // 
            // auteurDataGridViewTextBoxColumn
            // 
            this.auteurDataGridViewTextBoxColumn.DataPropertyName = "Auteur";
            this.auteurDataGridViewTextBoxColumn.HeaderText = "Auteur";
            this.auteurDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.auteurDataGridViewTextBoxColumn.Name = "auteurDataGridViewTextBoxColumn";
            this.auteurDataGridViewTextBoxColumn.ReadOnly = true;
            this.auteurDataGridViewTextBoxColumn.Width = 125;
            // 
            // localeDataGridViewTextBoxColumn
            // 
            this.localeDataGridViewTextBoxColumn.DataPropertyName = "Locale";
            this.localeDataGridViewTextBoxColumn.HeaderText = "Locale";
            this.localeDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.localeDataGridViewTextBoxColumn.Name = "localeDataGridViewTextBoxColumn";
            this.localeDataGridViewTextBoxColumn.ReadOnly = true;
            this.localeDataGridViewTextBoxColumn.Visible = false;
            this.localeDataGridViewTextBoxColumn.Width = 125;
            // 
            // staffNoteDataGridViewTextBoxColumn
            // 
            this.staffNoteDataGridViewTextBoxColumn.DataPropertyName = "Staff_Note";
            this.staffNoteDataGridViewTextBoxColumn.HeaderText = "Staff_Note";
            this.staffNoteDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.staffNoteDataGridViewTextBoxColumn.Name = "staffNoteDataGridViewTextBoxColumn";
            this.staffNoteDataGridViewTextBoxColumn.ReadOnly = true;
            this.staffNoteDataGridViewTextBoxColumn.Visible = false;
            this.staffNoteDataGridViewTextBoxColumn.Width = 125;
            // 
            // publicNoteDataGridViewTextBoxColumn
            // 
            this.publicNoteDataGridViewTextBoxColumn.DataPropertyName = "Public_Note";
            this.publicNoteDataGridViewTextBoxColumn.HeaderText = "Public_Note";
            this.publicNoteDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.publicNoteDataGridViewTextBoxColumn.Name = "publicNoteDataGridViewTextBoxColumn";
            this.publicNoteDataGridViewTextBoxColumn.ReadOnly = true;
            this.publicNoteDataGridViewTextBoxColumn.Visible = false;
            this.publicNoteDataGridViewTextBoxColumn.Width = 125;
            // 
            // iSBNADataGridViewTextBoxColumn
            // 
            this.iSBNADataGridViewTextBoxColumn.DataPropertyName = "ISBN_A";
            this.iSBNADataGridViewTextBoxColumn.HeaderText = "ISBN_A";
            this.iSBNADataGridViewTextBoxColumn.MinimumWidth = 6;
            this.iSBNADataGridViewTextBoxColumn.Name = "iSBNADataGridViewTextBoxColumn";
            this.iSBNADataGridViewTextBoxColumn.ReadOnly = true;
            this.iSBNADataGridViewTextBoxColumn.Width = 125;
            // 
            // iSBNZDataGridViewTextBoxColumn
            // 
            this.iSBNZDataGridViewTextBoxColumn.DataPropertyName = "ISBN_Z";
            this.iSBNZDataGridViewTextBoxColumn.HeaderText = "ISBN_Z";
            this.iSBNZDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.iSBNZDataGridViewTextBoxColumn.Name = "iSBNZDataGridViewTextBoxColumn";
            this.iSBNZDataGridViewTextBoxColumn.ReadOnly = true;
            this.iSBNZDataGridViewTextBoxColumn.Visible = false;
            this.iSBNZDataGridViewTextBoxColumn.Width = 125;
            // 
            // itemclassDataGridViewTextBoxColumn
            // 
            this.itemclassDataGridViewTextBoxColumn.DataPropertyName = "Item_class";
            this.itemclassDataGridViewTextBoxColumn.HeaderText = "Item_class";
            this.itemclassDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.itemclassDataGridViewTextBoxColumn.Name = "itemclassDataGridViewTextBoxColumn";
            this.itemclassDataGridViewTextBoxColumn.ReadOnly = true;
            this.itemclassDataGridViewTextBoxColumn.Width = 125;
            // 
            // bDataGridViewTextBoxColumn
            // 
            this.bDataGridViewTextBoxColumn.DataPropertyName = "_328_b";
            this.bDataGridViewTextBoxColumn.HeaderText = "_328_b";
            this.bDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.bDataGridViewTextBoxColumn.Name = "bDataGridViewTextBoxColumn";
            this.bDataGridViewTextBoxColumn.ReadOnly = true;
            this.bDataGridViewTextBoxColumn.Visible = false;
            this.bDataGridViewTextBoxColumn.Width = 125;
            // 
            // nbPageDataGridViewTextBoxColumn
            // 
            this.nbPageDataGridViewTextBoxColumn.DataPropertyName = "Nb_Page";
            this.nbPageDataGridViewTextBoxColumn.HeaderText = "Nb_Page";
            this.nbPageDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.nbPageDataGridViewTextBoxColumn.Name = "nbPageDataGridViewTextBoxColumn";
            this.nbPageDataGridViewTextBoxColumn.ReadOnly = true;
            this.nbPageDataGridViewTextBoxColumn.Width = 125;
            // 
            // dateeditionDataGridViewTextBoxColumn
            // 
            this.dateeditionDataGridViewTextBoxColumn.DataPropertyName = "Date_edition";
            this.dateeditionDataGridViewTextBoxColumn.HeaderText = "Date_edition";
            this.dateeditionDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.dateeditionDataGridViewTextBoxColumn.Name = "dateeditionDataGridViewTextBoxColumn";
            this.dateeditionDataGridViewTextBoxColumn.ReadOnly = true;
            this.dateeditionDataGridViewTextBoxColumn.Width = 125;
            // 
            // editeurDataGridViewTextBoxColumn
            // 
            this.editeurDataGridViewTextBoxColumn.DataPropertyName = "Editeur";
            this.editeurDataGridViewTextBoxColumn.HeaderText = "Editeur";
            this.editeurDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.editeurDataGridViewTextBoxColumn.Name = "editeurDataGridViewTextBoxColumn";
            this.editeurDataGridViewTextBoxColumn.ReadOnly = true;
            this.editeurDataGridViewTextBoxColumn.Width = 125;
            // 
            // prixDataGridViewTextBoxColumn
            // 
            this.prixDataGridViewTextBoxColumn.DataPropertyName = "Prix";
            this.prixDataGridViewTextBoxColumn.HeaderText = "Prix";
            this.prixDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.prixDataGridViewTextBoxColumn.Name = "prixDataGridViewTextBoxColumn";
            this.prixDataGridViewTextBoxColumn.ReadOnly = true;
            this.prixDataGridViewTextBoxColumn.Visible = false;
            this.prixDataGridViewTextBoxColumn.Width = 125;
            // 
            // etatDataGridViewTextBoxColumn
            // 
            this.etatDataGridViewTextBoxColumn.DataPropertyName = "etat";
            this.etatDataGridViewTextBoxColumn.HeaderText = "etat";
            this.etatDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.etatDataGridViewTextBoxColumn.Name = "etatDataGridViewTextBoxColumn";
            this.etatDataGridViewTextBoxColumn.ReadOnly = true;
            this.etatDataGridViewTextBoxColumn.Width = 125;
            // 
            // Emprunter
            // 
            this.Emprunter.HeaderText = "Emprunter";
            this.Emprunter.MinimumWidth = 6;
            this.Emprunter.Name = "Emprunter";
            this.Emprunter.ReadOnly = true;
            this.Emprunter.Width = 125;
            // 
            // _1ere_biblio_conncted
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(952, 450);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.cherchebtn);
            this.Controls.Add(this.genrecombo);
            this.Controls.Add(this.searchtxtbox);
            this.Name = "_1ere_biblio_conncted";
            this.Text = "_1ere_biblio_conncted";
            this.Load += new System.EventHandler(this._1ere_biblio_conncted_Load);
            ((System.ComponentModel.ISupportInitialize)(this.bIGestionDeBibliothéque20242025BindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bibiothèqueDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox searchtxtbox;
        private System.Windows.Forms.ComboBox genrecombo;
        private System.Windows.Forms.Button cherchebtn;
        private bibiothèqueDataSet bibiothèqueDataSet;
        private System.Windows.Forms.BindingSource bIGestionDeBibliothéque20242025BindingSource;
        private bibiothèqueDataSetTableAdapters._1BI_gestion_de_bibliothéque_2024_2025TableAdapter _1BI_gestion_de_bibliothéque_2024_2025TableAdapter;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.DataGridViewTextBoxColumn nDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn bIBIDDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn iTEMIDDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn codebarreDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn dCREATIONDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn dMODIFDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn inventaireDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn titreDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn auteurDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn localeDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn staffNoteDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn publicNoteDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn iSBNADataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn iSBNZDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn itemclassDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn bDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn nbPageDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn dateeditionDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn editeurDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn prixDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn etatDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewButtonColumn Emprunter;
    }
}