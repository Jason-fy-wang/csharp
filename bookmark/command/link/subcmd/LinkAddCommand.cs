using System;
using System.CommandLine;
using BookMark.service;
namespace BookMark.command.link.subcmd;

public class LinkAddCommand: Command
{   
    private readonly Option<string> _nameOption;
    private readonly Option<string> _urlOption ;
    private readonly Option<string> _categoryOption;
    private readonly IBookService _bookService;

    public LinkAddCommand(IBookService bookService) : base("add", "Add a new bookmark")
    {
        _bookService = bookService;
        _nameOption = new Option<string>("--name", ["-n"])
        {
            Description = "Name of the bookmark",
            Required = true
        };
        _urlOption = new Option<string>("--url", ["-u"])
        {
            Description = "URL of the bookmark",
            Required = true
        };
        _categoryOption = new Option<string>("--category", new string[] { "-c" })
        {
            Required = true
        };
        _categoryOption.AcceptOnlyFromAmong("ToRead","Tech", "Social", "Other");

        this.Options.Add(_nameOption);
        this.Options.Add(_urlOption);
        this.Options.Add(_categoryOption);
        SetAction();
    }


    public void SetAction()
    {
        this.SetAction((parseResult) =>
        {
            string name = parseResult.GetRequiredValue<string>(_nameOption);
            string url = parseResult.GetRequiredValue<string>(_urlOption);
            string category = parseResult.GetRequiredValue<string>(_categoryOption);
            AddOperation(name, url, category);
        });
    }

    private void AddOperation(string name, string url, string category)
    {
        // Implement the logic to add a bookmark here
        Console.WriteLine($"Bookmark added: Name = {name}, URL = {url}, Category = {category}");
        _bookService.AddBookMark(name, url, category);
    }
}
