using System;
using System.CommandLine;
using BookMark.service;

namespace BookMark.command.link.subcmd;

public class LinkUpdateCommand: Command
{
    private readonly IBookService _bookService;
    private readonly Option<string> _nameOption;
    private readonly Option<string> _urlOption ;
    private readonly Option<string> _categoryOption;

    public LinkUpdateCommand(IBookService bookService) : base("update", "Update a bookmark")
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
            UpdateOperation(name, url, category);
        });
    }

    public void UpdateOperation(string name, string url, string category)
    {
        // Implement the logic to update a bookmark here
        Console.WriteLine($"Bookmark updated: Name = {name}, URL = {url}, Category = {category}");
        _bookService.UpdateBookMark(name, url, category);
    }

}
