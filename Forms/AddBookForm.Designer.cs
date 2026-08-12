using System.ComponentModel;

namespace BookNest.Forms;

partial class AddBookForm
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
        label1 = new System.Windows.Forms.Label();
        label2 = new System.Windows.Forms.Label();
        label3 = new System.Windows.Forms.Label();
        label4 = new System.Windows.Forms.Label();
        pictureBox1 = new System.Windows.Forms.PictureBox();
        label5 = new System.Windows.Forms.Label();
        label6 = new System.Windows.Forms.Label();
        label7 = new System.Windows.Forms.Label();
        linkLabel1 = new System.Windows.Forms.LinkLabel();
        textBoxTitle = new System.Windows.Forms.TextBox();
        textBoxAuthor = new System.Windows.Forms.TextBox();
        textBoxYear = new System.Windows.Forms.TextBox();
        richTextBoxDescription = new System.Windows.Forms.RichTextBox();
        buttonAddBook = new System.Windows.Forms.Button();
        comboBoxGenre = new System.Windows.Forms.ComboBox();
        ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
        SuspendLayout();
        // 
        // label1
        // 
        label1.Font = new System.Drawing.Font("Segoe UI Semibold", 13.8F, ((System.Drawing.FontStyle)(System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic)), System.Drawing.GraphicsUnit.Point, ((byte)204));
        label1.Location = new System.Drawing.Point(16, 8);
        label1.Name = "label1";
        label1.Size = new System.Drawing.Size(565, 43);
        label1.TabIndex = 0;
        label1.Text = "Какую книгу Вы хотите добавить в BookNest?";
        // 
        // label2
        // 
        label2.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)204));
        label2.Location = new System.Drawing.Point(12, 63);
        label2.Name = "label2";
        label2.Size = new System.Drawing.Size(120, 43);
        label2.TabIndex = 1;
        label2.Text = "Обложка";
        // 
        // label3
        // 
        label3.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)204));
        label3.Location = new System.Drawing.Point(12, 179);
        label3.Name = "label3";
        label3.Size = new System.Drawing.Size(120, 43);
        label3.TabIndex = 2;
        label3.Text = "Название";
        // 
        // label4
        // 
        label4.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)204));
        label4.Location = new System.Drawing.Point(12, 231);
        label4.Name = "label4";
        label4.Size = new System.Drawing.Size(120, 43);
        label4.TabIndex = 3;
        label4.Text = "Автор";
        // 
        // pictureBox1
        // 
        pictureBox1.Location = new System.Drawing.Point(157, 62);
        pictureBox1.Name = "pictureBox1";
        pictureBox1.Size = new System.Drawing.Size(103, 94);
        pictureBox1.TabIndex = 4;
        pictureBox1.TabStop = false;
        // 
        // label5
        // 
        label5.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)204));
        label5.Location = new System.Drawing.Point(12, 284);
        label5.Name = "label5";
        label5.Size = new System.Drawing.Size(120, 43);
        label5.TabIndex = 5;
        label5.Text = "Год написания";
        // 
        // label6
        // 
        label6.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)204));
        label6.Location = new System.Drawing.Point(12, 339);
        label6.Name = "label6";
        label6.Size = new System.Drawing.Size(120, 43);
        label6.TabIndex = 6;
        label6.Text = "Жанр";
        // 
        // label7
        // 
        label7.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)204));
        label7.Location = new System.Drawing.Point(12, 398);
        label7.Name = "label7";
        label7.Size = new System.Drawing.Size(120, 43);
        label7.TabIndex = 7;
        label7.Text = "Описание книги";
        // 
        // linkLabel1
        // 
        linkLabel1.LinkColor = System.Drawing.Color.Black;
        linkLabel1.Location = new System.Drawing.Point(12, 99);
        linkLabel1.Name = "linkLabel1";
        linkLabel1.Size = new System.Drawing.Size(119, 56);
        linkLabel1.TabIndex = 8;
        linkLabel1.TabStop = true;
        linkLabel1.Text = "[Выбрать изображение...]";
        linkLabel1.LinkClicked += linkLabel1_LinkClicked;
        // 
        // textBoxTitle
        // 
        textBoxTitle.Location = new System.Drawing.Point(157, 179);
        textBoxTitle.Name = "textBoxTitle";
        textBoxTitle.Size = new System.Drawing.Size(424, 27);
        textBoxTitle.TabIndex = 9;
        // 
        // textBoxAuthor
        // 
        textBoxAuthor.Location = new System.Drawing.Point(157, 231);
        textBoxAuthor.Name = "textBoxAuthor";
        textBoxAuthor.Size = new System.Drawing.Size(424, 27);
        textBoxAuthor.TabIndex = 10;
        // 
        // textBoxYear
        // 
        textBoxYear.Location = new System.Drawing.Point(157, 284);
        textBoxYear.Name = "textBoxYear";
        textBoxYear.Size = new System.Drawing.Size(424, 27);
        textBoxYear.TabIndex = 11;
        // 
        // richTextBoxDescription
        // 
        richTextBoxDescription.Location = new System.Drawing.Point(157, 398);
        richTextBoxDescription.Name = "richTextBoxDescription";
        richTextBoxDescription.Size = new System.Drawing.Size(424, 226);
        richTextBoxDescription.TabIndex = 13;
        richTextBoxDescription.Text = "";
        // 
        // buttonAddBook
        // 
        buttonAddBook.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        buttonAddBook.Location = new System.Drawing.Point(16, 652);
        buttonAddBook.Name = "buttonAddBook";
        buttonAddBook.Size = new System.Drawing.Size(257, 37);
        buttonAddBook.TabIndex = 14;
        buttonAddBook.Text = "Добавить книгу";
        buttonAddBook.UseVisualStyleBackColor = true;
        buttonAddBook.Click += buttonAddBook_Click;
        // 
        // comboBoxGenre
        // 
        comboBoxGenre.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        comboBoxGenre.FormattingEnabled = true;
        comboBoxGenre.Location = new System.Drawing.Point(157, 339);
        comboBoxGenre.Name = "comboBoxGenre";
        comboBoxGenre.Size = new System.Drawing.Size(337, 28);
        comboBoxGenre.TabIndex = 15;
        // 
        // AddBookForm
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        ClientSize = new System.Drawing.Size(641, 709);
        Controls.Add(comboBoxGenre);
        Controls.Add(buttonAddBook);
        Controls.Add(richTextBoxDescription);
        Controls.Add(textBoxYear);
        Controls.Add(textBoxAuthor);
        Controls.Add(textBoxTitle);
        Controls.Add(linkLabel1);
        Controls.Add(label7);
        Controls.Add(label6);
        Controls.Add(label5);
        Controls.Add(pictureBox1);
        Controls.Add(label4);
        Controls.Add(label3);
        Controls.Add(label2);
        Controls.Add(label1);
        Text = "AddBookForm";
        Load += AddBookForm_Load;
        ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    private System.Windows.Forms.ComboBox comboBoxGenre;

    private System.Windows.Forms.TextBox textBoxTitle;
    private System.Windows.Forms.TextBox textBoxAuthor;
    private System.Windows.Forms.TextBox textBoxYear;
    private System.Windows.Forms.RichTextBox richTextBoxDescription;
    private System.Windows.Forms.Button buttonAddBook;

    private System.Windows.Forms.LinkLabel linkLabel1;

    private System.Windows.Forms.Label label1;
    private System.Windows.Forms.Label label2;
    private System.Windows.Forms.Label label3;
    private System.Windows.Forms.Label label4;
    private System.Windows.Forms.PictureBox pictureBox1;
    private System.Windows.Forms.Label label5;
    private System.Windows.Forms.Label label6;
    private System.Windows.Forms.Label label7;

    #endregion
}