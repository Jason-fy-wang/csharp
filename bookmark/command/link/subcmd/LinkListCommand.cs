using System;
using System.CommandLine;
using BookMark.service;
namespace BookMark.command.link.subcmd;

public class LinkListCommand: Command
{
    private readonly IBookService _bookService;


    public LinkListCommand(IBookService bookService) : base("list", "List all bookmarks")
    {
        _bookService = bookService;
        SetAction();
    }

    public void SetAction()
    {
        this.SetAction((parseResult) =>
        {
            ListOperation();
        });
    }

    public void ListOperation()
    {
        // Implement the logic to list bookmarks here
        Console.WriteLine("Listing all bookmarks:");
        var bookmarks = _bookService.ListBookMarks();
        foreach (var bookmark in bookmarks)
        {
            Console.WriteLine($"Name: {bookmark.Name}, URL: {bookmark.Url}, Category: {bookmark.Category}");
        }
    }
}
