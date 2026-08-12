using System.ComponentModel;

namespace BookNest.Forms;

partial class BookDetailsForm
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
        pictureBoxCover = new System.Windows.Forms.PictureBox();
        labelTitle = new System.Windows.Forms.Label();
        labelAuthor = new System.Windows.Forms.Label();
        label3 = new System.Windows.Forms.Label();
        label4 = new System.Windows.Forms.Label();
        label5 = new System.Windows.Forms.Label();
        labelYear = new System.Windows.Forms.Label();
        label7 = new System.Windows.Forms.Label();
        labelGenre = new System.Windows.Forms.Label();
        label9 = new System.Windows.Forms.Label();
        labelDescription = new System.Windows.Forms.Label();
        ((System.ComponentModel.ISupportInitialize)pictureBoxCover).BeginInit();
        SuspendLayout();
        // 
        // pictureBoxCover
        // 
        pictureBoxCover.Location = new System.Drawing.Point(27, 19);
        pictureBoxCover.Name = "pictureBoxCover";
        pictureBoxCover.Size = new System.Drawing.Size(152, 195);
        pictureBoxCover.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
        pictureBoxCover.TabIndex = 0;
        pictureBoxCover.TabStop = false;
        // 
        // labelTitle
        // 
        labelTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 13.8F, ((System.Drawing.FontStyle)(System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic)), System.Drawing.GraphicsUnit.Point, ((byte)204));
        labelTitle.Location = new System.Drawing.Point(308, 20);
        labelTitle.Name = "labelTitle";
        labelTitle.Size = new System.Drawing.Size(346, 51);
        labelTitle.TabIndex = 1;
        labelTitle.Text = "label1";
        // 
        // labelAuthor
        // 
        labelAuthor.Font = new System.Drawing.Font("Segoe UI Semibold", 13.8F, ((System.Drawing.FontStyle)(System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic)), System.Drawing.GraphicsUnit.Point, ((byte)204));
        labelAuthor.Location = new System.Drawing.Point(308, 83);
        labelAuthor.Name = "labelAuthor";
        labelAuthor.Size = new System.Drawing.Size(346, 51);
        labelAuthor.TabIndex = 2;
        labelAuthor.Text = "label2";
        // 
        // label3
        // 
        label3.Location = new System.Drawing.Point(199, 29);
        label3.Name = "label3";
        label3.Size = new System.Drawing.Size(103, 51);
        label3.TabIndex = 3;
        label3.Text = "Название:";
        // 
        // label4
        // 
        label4.Location = new System.Drawing.Point(199, 92);
        label4.Name = "label4";
        label4.Size = new System.Drawing.Size(103, 51);
        label4.TabIndex = 4;
        label4.Text = "Автор:";
        // 
        // label5
        // 
        label5.Location = new System.Drawing.Point(199, 163);
        label5.Name = "label5";
        label5.Size = new System.Drawing.Size(103, 51);
        label5.TabIndex = 5;
        label5.Text = "Год создания:";
        // 
        // labelYear
        // 
        labelYear.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)204));
        labelYear.Location = new System.Drawing.Point(308, 154);
        labelYear.Name = "labelYear";
        labelYear.Size = new System.Drawing.Size(317, 51);
        labelYear.TabIndex = 6;
        labelYear.Text = "label6";
        // 
        // label7
        // 
        label7.Location = new System.Drawing.Point(199, 233);
        label7.Name = "label7";
        label7.Size = new System.Drawing.Size(103, 51);
        label7.TabIndex = 7;
        label7.Text = "Жанр:";
        // 
        // labelGenre
        // 
        labelGenre.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)204));
        labelGenre.Location = new System.Drawing.Point(308, 224);
        labelGenre.Name = "labelGenre";
        labelGenre.Size = new System.Drawing.Size(346, 51);
        labelGenre.TabIndex = 8;
        labelGenre.Text = "label8";
        // 
        // label9
        // 
        label9.Location = new System.Drawing.Point(199, 302);
        label9.Name = "label9";
        label9.Size = new System.Drawing.Size(103, 51);
        label9.TabIndex = 9;
        label9.Text = "Описание книги:";
        // 
        // labelDescription
        // 
        labelDescription.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)204));
        labelDescription.Location = new System.Drawing.Point(308, 293);
        labelDescription.Name = "labelDescription";
        labelDescription.Size = new System.Drawing.Size(418, 376);
        labelDescription.TabIndex = 10;
        labelDescription.Text = "label8";
        // 
        // BookDetailsForm
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        ClientSize = new System.Drawing.Size(764, 678);
        Controls.Add(labelDescription);
        Controls.Add(label9);
        Controls.Add(labelGenre);
        Controls.Add(label7);
        Controls.Add(labelYear);
        Controls.Add(label5);
        Controls.Add(label4);
        Controls.Add(label3);
        Controls.Add(labelAuthor);
        Controls.Add(labelTitle);
        Controls.Add(pictureBoxCover);
        Text = "О книге";
        ((System.ComponentModel.ISupportInitialize)pictureBoxCover).EndInit();
        ResumeLayout(false);
    }

    private System.Windows.Forms.Label labelDescription;

    private System.Windows.Forms.Label labelTitle;
    private System.Windows.Forms.Label labelAuthor;
    private System.Windows.Forms.Label label3;
    private System.Windows.Forms.Label label4;
    private System.Windows.Forms.Label label5;
    private System.Windows.Forms.Label labelYear;
    private System.Windows.Forms.Label label7;
    private System.Windows.Forms.Label labelGenre;
    private System.Windows.Forms.Label label9;

    private System.Windows.Forms.PictureBox pictureBoxCover;

    #endregion
}