using System;

using System.CommandLine;
using BookMark.service;

namespace BookMark.command.link;

public class LinkCommand : Command
{
    private readonly IBookService _bookService;
    private readonly Option<string> _nameOption;
    private readonly Option<string> _urlOption ;
    private readonly Option<string> _categoryOption;


    public LinkCommand(IBookService bookService) : base("link", "Manage bookmarks")
    {
        _bookService = bookService;

        _nameOption = new Option<string>("--name", new string[] { "-n" })
        {
            Description = "Name of the bookmark",
        };
        _urlOption = new Option<string>("--url", new string[] { "-u" })
        {
            Description = "URL of the bookmark",
        };
        _categoryOption = new Option<string>("--category", new string[] { "-c" })
        {
        };
        _categoryOption.AcceptOnlyFromAmong("ToRead","Tech", "Social", "Other");

        this.Options.Add(_nameOption);
        this.Options.Add(_urlOption);
        this.Options.Add(_categoryOption);

        SubCommands();
    }

    public void SubCommands()
    {
        Subcommands.Add(new subcmd.LinkAddCommand(_bookService));
        Subcommands.Add(new subcmd.LinkUpdateCommand(_bookService));
        Subcommands.Add(new subcmd.LinkDeleteCommand(_bookService));
        Subcommands.Add(new subcmd.LinkListCommand(_bookService));
    }

}
