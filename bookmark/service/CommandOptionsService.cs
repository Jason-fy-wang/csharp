using System;
using System.CommandLine;

namespace BookMark.service;

public class CommandOptionsService
{
    private readonly BookMarkService _bookMarkService;

    public CommandOptionsService(BookMarkService bookMarkService)
    {
        _bookMarkService = bookMarkService;
    }

    public Command BuildRootCommand()
    {
        RootCommand rootCommand = new RootCommand("Bookmark Command Line Interface");
        rootCommand.Subcommands.Add(BuildLinkCommand());
        return rootCommand;
    }


    public Command BuildLinkCommand()
    {
        Command LinkCommand = new Command("link", "Add a new bookmark link");
        Option nameOption = new Option<string>("--name", new string[] { "-n" })
        {
           Required = true 
        };
        
        Option urlOption = new Option<string>("--url", new string[]{"-u"})
        {
            Required = true
        };

        LinkCommand.Options.Add(nameOption);
        LinkCommand.Options.Add(urlOption);
        LinkCommand.Subcommands.Add(BuildListCommand());
        LinkCommand.Subcommands.Add(BuildAddCommand());
        LinkCommand.Subcommands.Add(BuildDeleteCommand());
        LinkCommand.Subcommands.Add(BuildUpdateCommand());      
        return LinkCommand;
    }

    
    public Command BuildListCommand()
    {
        Command ListCommand = new Command("list", "List all bookmark links");

        ListCommand.SetAction((parseResult) =>
        {
            _bookMarkService.ListBookMarks().ForEach(bookmark =>
            {
                Console.WriteLine($"Name: {bookmark.Name}, URL: {bookmark.Url}");
            });
        });
        return ListCommand;
    }

    public Command BuildAddCommand()
    {
        Command add = new Command("add", "Add a new bookmark link");
        Option<String> option = new Option<string>("--name", new string[] { "-n" })
        {
            Required = true
        };
        Option<String> option1 = new Option<string>("--url", new string[] { "-u" })
        {
            Required = true
        };
        Option<String> category = new Option<string>("--category", new string[] { "-c" })
        {
            Required = true
        };
        category.AcceptOnlyFromAmong("ToRead","Tech", "Social", "Other");
        add.Options.Add(option);
        add.Options.Add(option1);
        add.Options.Add(category);

        add.SetAction((parseResult) =>
        {
            string name = parseResult.GetRequiredValue(option);
            string url = parseResult.GetRequiredValue(option1);
            string cat = parseResult.GetRequiredValue(category);
            _bookMarkService.AddBookMark(name, url, cat);
        });

        return add;
    }

    public Command BuildDeleteCommand()
    {
        Command delete = new Command("delete", "Delete a bookmark link");
        Option<String> option = new Option<string>("--name", new string[] { "-n" })
        {
            Required = true
        };
        delete.Options.Add(option);

        delete.SetAction((parseResult) =>
        {
            string name = parseResult.GetRequiredValue(option);
            var deletedBookmark = _bookMarkService.DeleteBookMark(name);
            if (deletedBookmark.Name != string.Empty)
            {
                Console.WriteLine($"Deleted bookmark: Name: {deletedBookmark.Name}, URL: {deletedBookmark.Url}");
            }
            else
            {
                Console.WriteLine($"No bookmark found with name: {name}");
            }
        });

        return delete;
    }

    public Command BuildUpdateCommand()
    {
        Command update = new Command("update", "Update a bookmark link");
        Option<String> nameOption = new Option<string>("--name", new string[] { "-n" })
        {
            Required = true
        };
        Option<String> urlOption = new Option<string>("--url", new string[] { "-u" })
        {
            Required = true
        };
        Option<String> categoryOption = new Option<string>("--category", new string[] { "-c" })
        {
            Required = true
        };
        categoryOption.AcceptOnlyFromAmong("ToRead","Tech", "Social", "Other");
        update.Options.Add(nameOption);
        update.Options.Add(urlOption);
        update.Options.Add(categoryOption);

        update.SetAction((parseResult) =>
        {
            string name = parseResult.GetRequiredValue(nameOption);
            string url = parseResult.GetRequiredValue(urlOption);
            string cat = parseResult.GetRequiredValue(categoryOption);
            var updatedBookmark = _bookMarkService.UpdateBookMark(name, url, cat);
            if (updatedBookmark.Name != string.Empty)
            {
                Console.WriteLine($"Updated bookmark: Name: {updatedBookmark.Name}, URL: {updatedBookmark.Url}, Category: {updatedBookmark.Category}");
            }
            else
            {
                Console.WriteLine($"No bookmark found with name: {name}");
            }
        });

        return update;
    }
}
