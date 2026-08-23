using System;
using BookMark.entity;
namespace BookMark.service;

public interface IBookService
{
    void AddBookMark(string name, string url, string category);

    List<BookMarkEntity> ListBookMarks();

    BookMarkEntity? GetBookMark(string name);

    BookMarkEntity DeleteBookMark(string name);

    BookMarkEntity UpdateBookMark(string name, string url, string category);

    List<BookMarkEntity> ImportBookMarks(List<BookMarkEntity> bookmarks);

    void ExportBookMarks(string filePath);
}
