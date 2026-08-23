using System;

using BookMark.entity;
namespace BookMark.service;

public class BookMarkService: IBookService
{
    private readonly List<BookMarkEntity> _bookmarks;

    public BookMarkService()
    {
        _bookmarks = new List<BookMarkEntity>();
    }

    public void AddBookMark(string name, string url, string category)
    {
        _bookmarks.Add(new BookMarkEntity { Name = name, Url = url, Category = category });
    }

    public List<BookMarkEntity> ListBookMarks()
    {
        return this._bookmarks;    
    }

    public BookMarkEntity? GetBookMark(string name)
    {
        if(!IsEmpty())
        {
            return _bookmarks.FirstOrDefault(b => b.Name == name);
        }

        return null;
    }

    public BookMarkEntity DeleteBookMark(string name)
    {
        var bookmark = GetBookMark(name);
        if (bookmark != null)
        {
            _bookmarks.Remove(bookmark);
        }
        return bookmark ?? new BookMarkEntity();
    }

    public BookMarkEntity UpdateBookMark(string name, string url, string category)
    {
        var bookmark = GetBookMark(name);
        if (bookmark != null)
        {
            _bookmarks.Remove(bookmark);
            _bookmarks.Add(new BookMarkEntity(name, url, category));
        }
        return bookmark ?? new BookMarkEntity();
    }


    public bool IsEmpty()
    {
        return _bookmarks is null || _bookmarks.Count == 0;
    }

    public List<BookMarkEntity> ImportBookMarks(List<BookMarkEntity> bookmarks)
    {
        
        foreach (var book in bookmarks)
        {
            var existsbook = GetBookMark(book.Name);
            if (existsbook is null)
            {
                _bookmarks.Add(book);
            }else 
            {
                _bookmarks.Remove(existsbook);
                _bookmarks.Add(book);
            }
        }
        return _bookmarks;
    }

    public void ExportBookMarks(string filePath)
    {
        // Implement the logic to export bookmarks to a file here
        // For example, you can serialize the bookmarks list to JSON and write it to a file
        var json = System.Text.Json.JsonSerializer.Serialize(_bookmarks);
        System.IO.File.WriteAllText(filePath, json);
    }

}
