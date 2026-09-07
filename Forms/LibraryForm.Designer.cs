using System.ComponentModel;

namespace BookNest.Forms;

partial class LibraryForm
{
    /// <summary>
    /// Required designer variable.
    /// </summary>
    private IContainer components = null;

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
        buttonAddNewBook = new System.Windows.Forms.Button();
        dataGridViewBooks = new System.Windows.Forms.DataGridView();
        buttonBookDetails = new System.Windows.Forms.Button();
        textBoxFinder = new System.Windows.Forms.TextBox();
        ((System.ComponentModel.ISupportInitialize)dataGridViewBooks).BeginInit();
        SuspendLayout();
        // 
        // buttonAddNewBook
        // 
        buttonAddNewBook.Location = new System.Drawing.Point(587, 12);
        buttonAddNewBook.Name = "buttonAddNewBook";
        buttonAddNewBook.Size = new System.Drawing.Size(200, 60);
        buttonAddNewBook.TabIndex = 0;
        buttonAddNewBook.Text = "Добавить новую книгу в библиотеку";
        buttonAddNewBook.UseVisualStyleBackColor = true;
        buttonAddNewBook.Click += buttonAddNewBook_Click;
        // 
        // dataGridViewBooks
        // 
        dataGridViewBooks.BackgroundColor = System.Drawing.SystemColors.Info;
        dataGridViewBooks.ColumnHeadersHeight = 29;
        dataGridViewBooks.Location = new System.Drawing.Point(13, 95);
        dataGridViewBooks.Name = "dataGridViewBooks";
        dataGridViewBooks.RowHeadersWidth = 51;
        dataGridViewBooks.Size = new System.Drawing.Size(990, 376);
        dataGridViewBooks.TabIndex = 1;
        dataGridViewBooks.CellDoubleClick += dataGridViewBooks_CellDoubleClick;
        dataGridViewBooks.ColumnHeaderMouseClick += dataGridViewBooks_ColumnHeaderMouseClick;
        // 
        // buttonBookDetails
        // 
        buttonBookDetails.Location = new System.Drawing.Point(803, 12);
        buttonBookDetails.Name = "buttonBookDetails";
        buttonBookDetails.Size = new System.Drawing.Size(200, 60);
        buttonBookDetails.TabIndex = 2;
        buttonBookDetails.Text = "Карточка книги";
        buttonBookDetails.UseVisualStyleBackColor = true;
        buttonBookDetails.Click += buttonBookDetails_Click;
        // 
        // textBoxFinder
        // 
        textBoxFinder.Location = new System.Drawing.Point(18, 26);
        textBoxFinder.Name = "textBoxFinder";
        textBoxFinder.Size = new System.Drawing.Size(377, 27);
        textBoxFinder.TabIndex = 3;
        textBoxFinder.Text = "🔍 Введите название или автора...";
        textBoxFinder.TextChanged += testBoxFinder_TextChanged;
        textBoxFinder.Enter += textBoxFinder_Enter;
        textBoxFinder.Leave += textBoxSearch_Leave;
        // 
        // LibraryForm
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        ClientSize = new System.Drawing.Size(1028, 553);
        Controls.Add(textBoxFinder);
        Controls.Add(buttonBookDetails);
        Controls.Add(dataGridViewBooks);
        Controls.Add(buttonAddNewBook);
        Text = "Библиотека";
        Load += LibraryForm_Load;
        ((System.ComponentModel.ISupportInitialize)dataGridViewBooks).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    private System.Windows.Forms.TextBox textBoxFinder;

    private System.Windows.Forms.Button buttonBookDetails;

    private System.Windows.Forms.DataGridView dataGridViewBooks;

    private System.Windows.Forms.Button buttonAddNewBook;

    #endregion
}