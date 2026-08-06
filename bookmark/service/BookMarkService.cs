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

    public void AddBookMark(string name, string url)
    {
        _bookmarks.Add(new BookMarkEntity { Name = name, Url = url });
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
        return bookmark ?? new BookMarkEntity(){ Name = string.Empty, Url = string.Empty };
    }

    public BookMarkEntity UpdateBookMark(string name, string url)
    {
        var bookmark = GetBookMark(name);
        if (bookmark != null)
        {
            _bookmarks.Remove(bookmark);
            _bookmarks.Add(new BookMarkEntity { Name = name, Url = url });
        }
        return bookmark ?? new BookMarkEntity(){ Name = string.Empty, Url = string.Empty };
    }


    public bool IsEmpty()
    {
        return _bookmarks is null || _bookmarks.Count == 0;
    }

}
