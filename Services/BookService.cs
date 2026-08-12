using System.ComponentModel;
using System.Text.Json;
using BookNest.Models;
using System.Text.Unicode;
using System.Text.Encodings.Web;

namespace BookNest.Services;

//Класс для работы с сохранением и загрузкой книг
public static class BookService
{
    private const string FileName = "Books.json";

    //Сохраняет список книг в JSON-файл
    public static void SaveBooks(BindingList<Book> books)
    {
        var json = JsonSerializer.Serialize(books,  new JsonSerializerOptions{WriteIndented = true, Encoder =  JavaScriptEncoder.Create(UnicodeRanges.All)});
        File.WriteAllText(FileName, json);
    }

    //Загружает список книг из JSON-файла
    public static BindingList<Book> LoadBooks()
    {
        if (File.Exists(FileName))
        {
            var json = File.ReadAllText(FileName);
            return JsonSerializer.Deserialize<BindingList<Book>>(json) ?? [];
        }
        return [];
    }
}