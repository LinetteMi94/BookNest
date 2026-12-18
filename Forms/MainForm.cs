using System;
using System.Drawing;
using System.Windows.Forms;
using BookNest.Models;

namespace BookNest.Forms;

//Главная форма приложения
public partial class MainForm : Form
{
    public MainForm()
    {
        InitializeComponent();
        StartPosition = FormStartPosition.CenterScreen;
    }

    //Настройки формы при загрузке
    private void MainForm_Load(object sender, EventArgs e)
    {
        this.BackColor = Color.PeachPuff;
        buttonEnterYourDiary.BackColor = Color.DarkSeaGreen;
        buttonLibrary.BackColor = Color.DarkSeaGreen;
        buttonAbout.BackColor = Color.DarkSeaGreen;
        buttonPopularBooks.BackColor = Color.DarkSeaGreen;
    }

    //Обработчик нажатия кнопки "О приложении"
    private void buttonAbout_Click(object sender, EventArgs e)
    {
        AboutForm form = new AboutForm();
        form.ShowDialog();
    }

    //Обработчик нажатия кнопки "Библиотека"
    private void buttonLibrary_Click(object sender, EventArgs e)
    {
        LibraryForm form = new LibraryForm();
        form.ShowDialog();
    }

    //Обработчик нажатия кнопки "Подробнее"
    private void linkLabelAboutBook_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
    {
        BookDetailsForm form = new BookDetailsForm(new Book());
        form.ShowDialog();
    }

    //Обработчик нажатия кнопки "Войти в свой читательский дневник"
    private void buttonEnterYourDiary_Click(object sender, EventArgs e)
    {
        DiaryForm form = new DiaryForm();
        form.ShowDialog();
    }

    //Обработчик нажатия кнопки "Популярные книги"
    private void buttonPopularBooks_Click(object sender, EventArgs e)
    {
        throw new System.NotImplementedException();
    }
}