using BookNest.Data; 
using BookNest.Models;

namespace BookNest.Forms;

//Класс формы "Библиотека"
public partial class LibraryForm : Form
{
    private BindingSource _bindingSource = new();
    private int _sortColumn = -1;
    private bool _ascending;
    
    
    //Настройка таблицы для просмотра книг
    public LibraryForm()
    {
        InitializeComponent();
        StartPosition = FormStartPosition.CenterScreen;
        dataGridViewBooks.DataSource = BookRepository.Books;
        dataGridViewBooks.ReadOnly = true;
        dataGridViewBooks.AllowUserToDeleteRows = false;
        dataGridViewBooks.AllowUserToAddRows = false;
        dataGridViewBooks.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dataGridViewBooks.MultiSelect = false;
        dataGridViewBooks.Cursor = Cursors.Hand;
        
    }
    
    //Настройки формы при загрузке
    private void LibraryForm_Load(object sender, EventArgs e)
    {
        BackColor = Color.PeachPuff;
        buttonAddNewBook.ForeColor = Color.DarkSeaGreen;
        buttonBookDetails.ForeColor =  Color.DarkSeaGreen;
        dataGridViewBooks.Columns["CoverPath"]!.Visible = false;
        _bindingSource.DataSource = BookRepository.Books;
        dataGridViewBooks.DataSource  = _bindingSource;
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
        OpenSelectedBook();
    }

    // Обрабатывает двойной клик по ячейке таблицы.
    private void dataGridViewBooks_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
    {
        OpenSelectedBook();
    }

    // Открывает карточку выбранной книги
    private void OpenSelectedBook()
    {
        if (dataGridViewBooks.CurrentRow != null)
        {
            Book selectedBook = (Book)dataGridViewBooks.CurrentRow.DataBoundItem;
            BookDetailsForm form = new BookDetailsForm(selectedBook);
            form.ShowDialog();
        }
    }

    // Сортирует книги при нажатии на заголовок колонки
    private void dataGridViewBooks_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
    {
        if (_sortColumn == e.ColumnIndex)
        {
            _ascending = !_ascending;
        }
        else
        {
            _sortColumn = e.ColumnIndex;
            _ascending = true;
        }
        var books =  BookRepository.Books.ToList();
        switch (e.ColumnIndex)
        {
            case 0:
                books = _ascending ? books.OrderBy(x => x.Title).ToList() 
                    : books.OrderByDescending(x => x.Title).ToList();
                break;
            case 1:
                books = _ascending ? books.OrderBy(x => x.Author).ToList() 
                    : books.OrderByDescending(x => x.Author).ToList();
                break;
            case 2:
                books = _ascending ? books.OrderBy(x => x.Genre).ToList() 
                    : books.OrderByDescending(x => x.Genre).ToList();
                break;
            case 3:
                books = _ascending ? books.OrderBy(x => x.Year).ToList() 
                    : books.OrderByDescending(x => x.Year).ToList();
                break;
        }
        _bindingSource.DataSource = books;
    }

    // Выполняет поиск книг по названию или автору
    private void testBoxFinder_TextChanged(object sender, EventArgs e)
    {
        var libraryText = "🔍 Введите название или автора...";
        var findText = textBoxFinder.Text;
        if (textBoxFinder.Text == libraryText || string.IsNullOrWhiteSpace(findText))
        {
            _bindingSource.DataSource = BookRepository.Books;
            return;
        }
        _bindingSource.DataSource = BookRepository.Books
            .Where(book => book.Title.Contains(findText, StringComparison.OrdinalIgnoreCase) || book.Author.Contains(findText, StringComparison.OrdinalIgnoreCase));
    }
    
    // Возвращает текст-подсказку, если поле поиска осталось пустым
    private void textBoxSearch_Leave(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(textBoxFinder.Text))
        {
            textBoxFinder.Text = "🔍 Введите название или автора...";
            _bindingSource.DataSource = BookRepository.Books;
        }
    }

    // Очищает поле поиска от текста-подсказки при входе в него
    private void textBoxFinder_Enter(object sender, EventArgs e)
    {
        if (textBoxFinder.Text == "🔍 Введите название или автора...")
            textBoxFinder.Clear();
    }
}