using System.ComponentModel;
using BookNest.Models;
using BookNest.Services;

namespace BookNest.Data;

//Класс для хранения списка книг в памяти
public class BookRepository
{
    public static BindingList<Book> Books { get; } = BookService.LoadBooks();
}