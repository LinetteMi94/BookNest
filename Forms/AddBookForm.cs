using BookNest.Models;
using BookNest.Data;
using BookNest.Services;

namespace BookNest.Forms;

//Класс формы "Добавить книгу в библиотеку"
public partial class AddBookForm : Form
{
    public AddBookForm()
    {
        InitializeComponent();
        StartPosition = FormStartPosition.CenterScreen;
        comboBoxGenre.DataSource = Enum.GetValues(typeof(Genre));
    }
    
    //Настройки формы при загрузке
    private void AddBookForm_Load(object sender, EventArgs e)
    {
        this.BackColor = Color.PeachPuff;
        buttonAddBook.ForeColor = Color.DarkSeaGreen;
    }

    //Обработчик нажатия кнопки "Добавить книгу"
    private void buttonAddBook_Click(object sender, EventArgs e)
    {
        Book newBook = new Book();
        //Проверяем, заполнены ли обязательные поля
        if (string.IsNullOrWhiteSpace(textBoxAuthor.Text) ||
            string.IsNullOrWhiteSpace(textBoxTitle.Text) ||
            string.IsNullOrWhiteSpace(textBoxYear.Text) ||
            string.IsNullOrWhiteSpace(richTextBoxDescription.Text) ||
            comboBoxGenre.SelectedItem == null)
        {
            MessageBox.Show("Заполните все поля!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }
        newBook.Title = textBoxTitle.Text;
        newBook.Author = textBoxAuthor.Text;
        //Проверяем, корректно ли введён год написания книги
        if (int.TryParse(textBoxYear.Text, out int year)) newBook.Year = year;
        else
        { 
            MessageBox.Show("Введите корректный год", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }
        newBook.Genre = (Genre)comboBoxGenre.SelectedItem;
        newBook.Description = richTextBoxDescription.Text;
        BookRepository.Books.Add(newBook);
        BookService.SaveBooks(BookRepository.Books);
        Close();
    }

    //Обработчик добавления обложки книги
    private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
    {
        throw new System.NotImplementedException();
    }
}