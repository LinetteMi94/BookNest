using BookNest.Models;
namespace BookNest.Forms;

//Класс формы "О книге"
public partial class BookDetailsForm : Form
{
    private Book _book;
    
    //Настройки формы при загрузке
    public BookDetailsForm(Book book)
    {
        InitializeComponent();
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.PeachPuff;
        _book = book;
        labelTitle.Text = _book.Title;
        labelAuthor.Text = _book.Author;
        labelYear.Text = _book.Year.ToString();
        labelGenre.Text = _book.Genre.ToString();
        labelDescription.Text = _book.Description;
        pictureBoxCover.Image = Image.FromFile(_book.CoverPath);
    }
}