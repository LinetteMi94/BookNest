using BookNest.Data; 
using BookNest.Models;

namespace BookNest.Forms;

//Класс формы "Библиотека"
public partial class LibraryForm : Form
{
    //Настройка таблицы для просмотра книг
    public LibraryForm()
    {
        InitializeComponent();
        dataGridViewBooks.DataSource = BookRepository.Books;
        dataGridViewBooks.ReadOnly = true;
        dataGridViewBooks.AllowUserToDeleteRows = false;
        dataGridViewBooks.AllowUserToAddRows = false;
        dataGridViewBooks.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dataGridViewBooks.MultiSelect = false;
        
    }
    
    //Настройки формы при загрузке
    private void LibraryForm_Load(object sender, EventArgs e)
    {
        this.BackColor = Color.PeachPuff;
        buttonAddNewBook.ForeColor = Color.DarkSeaGreen;
        buttonBookDetails.ForeColor =  Color.DarkSeaGreen;
        dataGridViewBooks.Columns["CoverPath"].Visible = false;
    }

    //Обработчик нажатия кнопки "Добавить новую книгу"
    private void buttonAddNewBook_Click(object sender, EventArgs e)
    {
        AddBookForm form = new AddBookForm();
        form.ShowDialog();
    }

    //Обработчик нажатия кнопки "Подробнее о книге"
    private void buttonBookDetails_Click(object sender, EventArgs e)
    {
        if (dataGridViewBooks.CurrentRow != null)
        {
            Book selectedBook = (Book)dataGridViewBooks.CurrentRow.DataBoundItem;
            BookDetailsForm form = new BookDetailsForm(selectedBook);
            form.ShowDialog();
        }
    }
}