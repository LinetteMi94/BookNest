using System.ComponentModel;

namespace BookNest.Forms;

partial class AboutForm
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
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AboutForm));
        pictureBoxLogo = new System.Windows.Forms.PictureBox();
        label1 = new System.Windows.Forms.Label();
        label2 = new System.Windows.Forms.Label();
        label3 = new System.Windows.Forms.Label();
        label4 = new System.Windows.Forms.Label();
        buttonClose = new System.Windows.Forms.Button();
        ((System.ComponentModel.ISupportInitialize)pictureBoxLogo).BeginInit();
        SuspendLayout();
        // 
        // pictureBoxLogo
        // 
        pictureBoxLogo.Image = ((System.Drawing.Image)resources.GetObject("pictureBoxLogo.Image"));
        pictureBoxLogo.Location = new System.Drawing.Point(-5, -8);
        pictureBoxLogo.Name = "pictureBoxLogo";
        pictureBoxLogo.Size = new System.Drawing.Size(181, 181);
        pictureBoxLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
        pictureBoxLogo.TabIndex = 0;
        pictureBoxLogo.TabStop = false;
        // 
        // label1
        // 
        label1.Font = new System.Drawing.Font("Viner Hand ITC", 16.2F, ((System.Drawing.FontStyle)(System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic)), System.Drawing.GraphicsUnit.Point, ((byte)0));
        label1.Location = new System.Drawing.Point(163, 22);
        label1.Name = "label1";
        label1.Size = new System.Drawing.Size(345, 70);
        label1.TabIndex = 1;
        label1.Text = "Библиотека BookNest";
        // 
        // label2
        // 
        label2.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)204));
        label2.Location = new System.Drawing.Point(163, 92);
        label2.Name = "label2";
        label2.Size = new System.Drawing.Size(400, 60);
        label2.TabIndex = 2;
        label2.Text = "Твой личный дневник чтения";
        // 
        // label3
        // 
        label3.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)204));
        label3.Location = new System.Drawing.Point(34, 194);
        label3.Name = "label3";
        label3.Size = new System.Drawing.Size(187, 88);
        label3.TabIndex = 3;
        label3.Text = "Сохраняй книги,\nмысли, цитаты\nи впечатления.";
        // 
        // label4
        // 
        label4.Location = new System.Drawing.Point(34, 301);
        label4.Name = "label4";
        label4.Size = new System.Drawing.Size(400, 59);
        label4.TabIndex = 4;
        label4.Text = "Version 1.0";
        // 
        // buttonClose
        // 
        buttonClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        buttonClose.Location = new System.Drawing.Point(34, 339);
        buttonClose.Name = "buttonClose";
        buttonClose.Size = new System.Drawing.Size(159, 61);
        buttonClose.TabIndex = 5;
        buttonClose.Text = "Закрыть";
        buttonClose.UseVisualStyleBackColor = true;
        buttonClose.Click += buttonClose_Click;
        // 
        // AboutForm
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        ClientSize = new System.Drawing.Size(540, 451);
        Controls.Add(buttonClose);
        Controls.Add(label4);
        Controls.Add(label3);
        Controls.Add(label2);
        Controls.Add(label1);
        Controls.Add(pictureBoxLogo);
        Text = "О приложении";
        Load += AboutForm_Load;
        ((System.ComponentModel.ISupportInitialize)pictureBoxLogo).EndInit();
        ResumeLayout(false);
    }

    private System.Windows.Forms.PictureBox pictureBoxLogo;
    private System.Windows.Forms.Label label1;
    private System.Windows.Forms.Label label2;
    private System.Windows.Forms.Label label3;
    private System.Windows.Forms.Label label4;
    private System.Windows.Forms.Button buttonClose;

    #endregion
}