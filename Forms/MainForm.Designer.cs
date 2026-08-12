using System.ComponentModel;

namespace BookNest.Forms;

partial class MainForm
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
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
        buttonEnterYourDiary = new System.Windows.Forms.Button();
        label1 = new System.Windows.Forms.Label();
        pictureBoxLogo = new System.Windows.Forms.PictureBox();
        label2 = new System.Windows.Forms.Label();
        buttonLibrary = new System.Windows.Forms.Button();
        buttonPopularBooks = new System.Windows.Forms.Button();
        buttonAbout = new System.Windows.Forms.Button();
        label3 = new System.Windows.Forms.Label();
        pictureBox1 = new System.Windows.Forms.PictureBox();
        label4 = new System.Windows.Forms.Label();
        linkLabelAboutBook = new System.Windows.Forms.LinkLabel();
        ((System.ComponentModel.ISupportInitialize)pictureBoxLogo).BeginInit();
        ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
        SuspendLayout();
        // 
        // buttonEnterYourDiary
        // 
        buttonEnterYourDiary.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        buttonEnterYourDiary.Font = new System.Drawing.Font("Snap ITC", 13.8F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)0));
        buttonEnterYourDiary.Location = new System.Drawing.Point(545, 175);
        buttonEnterYourDiary.Name = "buttonEnterYourDiary";
        buttonEnterYourDiary.Size = new System.Drawing.Size(280, 104);
        buttonEnterYourDiary.TabIndex = 0;
        buttonEnterYourDiary.Text = "Войти в свой читательский дневник";
        buttonEnterYourDiary.UseVisualStyleBackColor = true;
        buttonEnterYourDiary.Click += buttonEnterYourDiary_Click;
        // 
        // label1
        // 
        label1.Font = new System.Drawing.Font("Viner Hand ITC", 25.800001F, ((System.Drawing.FontStyle)(System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic)), System.Drawing.GraphicsUnit.Point, ((byte)0));
        label1.Location = new System.Drawing.Point(389, 15);
        label1.Name = "label1";
        label1.Size = new System.Drawing.Size(552, 75);
        label1.TabIndex = 1;
        label1.Text = "Библиотека BookNest";
        // 
        // pictureBoxLogo
        // 
        pictureBoxLogo.Image = ((System.Drawing.Image)resources.GetObject("pictureBoxLogo.Image"));
        pictureBoxLogo.Location = new System.Drawing.Point(12, -1);
        pictureBoxLogo.Name = "pictureBoxLogo";
        pictureBoxLogo.Size = new System.Drawing.Size(333, 271);
        pictureBoxLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
        pictureBoxLogo.TabIndex = 2;
        pictureBoxLogo.TabStop = false;
        // 
        // label2
        // 
        label2.Font = new System.Drawing.Font("Segoe UI", 16.2F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)204));
        label2.Location = new System.Drawing.Point(446, 90);
        label2.Name = "label2";
        label2.Size = new System.Drawing.Size(469, 44);
        label2.TabIndex = 3;
        label2.Text = "Твой личный дневник чтения";
        // 
        // buttonLibrary
        // 
        buttonLibrary.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        buttonLibrary.Font = new System.Drawing.Font("Snap ITC", 13.8F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)0));
        buttonLibrary.Location = new System.Drawing.Point(545, 324);
        buttonLibrary.Name = "buttonLibrary";
        buttonLibrary.Size = new System.Drawing.Size(280, 89);
        buttonLibrary.TabIndex = 4;
        buttonLibrary.Text = "Библиотека";
        buttonLibrary.UseVisualStyleBackColor = true;
        buttonLibrary.Click += buttonLibrary_Click;
        // 
        // buttonPopularBooks
        // 
        buttonPopularBooks.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        buttonPopularBooks.Font = new System.Drawing.Font("Snap ITC", 13.8F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)0));
        buttonPopularBooks.Location = new System.Drawing.Point(545, 464);
        buttonPopularBooks.Name = "buttonPopularBooks";
        buttonPopularBooks.Size = new System.Drawing.Size(280, 93);
        buttonPopularBooks.TabIndex = 5;
        buttonPopularBooks.Text = "Популярные книги";
        buttonPopularBooks.UseVisualStyleBackColor = true;
        buttonPopularBooks.Click += buttonPopularBooks_Click;
        // 
        // buttonAbout
        // 
        buttonAbout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        buttonAbout.Font = new System.Drawing.Font("Snap ITC", 13.8F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)0));
        buttonAbout.Location = new System.Drawing.Point(545, 596);
        buttonAbout.Name = "buttonAbout";
        buttonAbout.Size = new System.Drawing.Size(279, 62);
        buttonAbout.TabIndex = 6;
        buttonAbout.Text = "О приложении";
        buttonAbout.UseVisualStyleBackColor = true;
        buttonAbout.Click += buttonAbout_Click;
        // 
        // label3
        // 
        label3.Font = new System.Drawing.Font("Segoe UI", 16.2F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)204));
        label3.Location = new System.Drawing.Point(118, 301);
        label3.Name = "label3";
        label3.Size = new System.Drawing.Size(206, 37);
        label3.TabIndex = 7;
        label3.Text = "Книга дня:";
        // 
        // pictureBox1
        // 
        pictureBox1.Image = ((System.Drawing.Image)resources.GetObject("pictureBox1.Image"));
        pictureBox1.Location = new System.Drawing.Point(12, 351);
        pictureBox1.Name = "pictureBox1";
        pictureBox1.Size = new System.Drawing.Size(194, 216);
        pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
        pictureBox1.TabIndex = 8;
        pictureBox1.TabStop = false;
        // 
        // label4
        // 
        label4.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)204));
        label4.Location = new System.Drawing.Point(212, 381);
        label4.Name = "label4";
        label4.Size = new System.Drawing.Size(295, 121);
        label4.TabIndex = 9;
        label4.Text = "Маленький принц        \r\n\r\nАнтуан де Сент-Экзюпери  ";
        // 
        // linkLabelAboutBook
        // 
        linkLabelAboutBook.LinkColor = System.Drawing.Color.Black;
        linkLabelAboutBook.Location = new System.Drawing.Point(212, 502);
        linkLabelAboutBook.Name = "linkLabelAboutBook";
        linkLabelAboutBook.Size = new System.Drawing.Size(136, 35);
        linkLabelAboutBook.TabIndex = 11;
        linkLabelAboutBook.TabStop = true;
        linkLabelAboutBook.Text = "[Подробнее...]";
        linkLabelAboutBook.LinkClicked += linkLabelAboutBook_LinkClicked;
        // 
        // MainForm
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        ClientSize = new System.Drawing.Size(1074, 733);
        Controls.Add(linkLabelAboutBook);
        Controls.Add(label4);
        Controls.Add(pictureBox1);
        Controls.Add(label3);
        Controls.Add(buttonAbout);
        Controls.Add(buttonPopularBooks);
        Controls.Add(buttonLibrary);
        Controls.Add(label2);
        Controls.Add(pictureBoxLogo);
        Controls.Add(label1);
        Controls.Add(buttonEnterYourDiary);
        Text = "BookNest";
        Load += MainForm_Load;
        ((System.ComponentModel.ISupportInitialize)pictureBoxLogo).EndInit();
        ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
        ResumeLayout(false);
    }

    private System.Windows.Forms.LinkLabel linkLabelAboutBook;

    private System.Windows.Forms.Label label4;

    private System.Windows.Forms.PictureBox pictureBox1;

    private System.Windows.Forms.Label label3;

    private System.Windows.Forms.Button buttonPopularBooks;
    private System.Windows.Forms.Button buttonAbout;

    private System.Windows.Forms.Button buttonLibrary;

    private System.Windows.Forms.Label label2;

    private System.Windows.Forms.PictureBox pictureBoxLogo;

    private System.Windows.Forms.Label label1;

    private System.Windows.Forms.Button buttonEnterYourDiary;

    #endregion
}