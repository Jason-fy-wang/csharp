using System;
using System.CommandLine;
using BookMark.service;
namespace BookMark.command.link.subcmd;

public class LinkDeleteCommand: Command
{
    private readonly IBookService _bookService;

    private readonly Option<string> _nameOption;

    public LinkDeleteCommand(IBookService bookService) : base("delete", "Delete a bookmark")
    {
        _bookService = bookService;
        
        _nameOption = new Option<string>("--name", ["-n"])
        {
            Description = "Name of the bookmark to delete",
            Required = true
        };
        this.Options.Add(_nameOption);

        SetAction();
    }

    public void SetAction()
    {
        this.SetAction((parseResult) =>
        {
            string name = parseResult.GetRequiredValue<string>(_nameOption);
            DeleteOperation(name);
        });
    }

    public void DeleteOperation(string name)
    {
        // Implement the logic to delete a bookmark here
        Console.WriteLine($"Bookmark deleted: Name = {name}");
        _bookService.DeleteBookMark(name);
    }
}
