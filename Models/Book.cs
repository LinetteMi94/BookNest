namespace BookNest.Models;

//Модель книги для хранения информации о произведении
public class Book
{
    public string Title { get; set; } = "";
    public string Author { get; set; } = "";
    public Genre Genre { get; set; }
    public int Year { get; set; }
    public string Description { get; set; } = "";
    
    public string CoverPath { get; set; } = "Images/Covers/no-book-cover.png";
}