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
        return LinkCommand;
    }

    
    public Command BuildListCommand()
    {
        Command ListCommand = new Command("list", "List all bookmark links");

        ListCommand.SetAction((parseResult) =>
        {
            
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
        add.Options.Add(option);
        add.Options.Add(option1);

        add.SetAction((parseResult) =>
        {
            string name = parseResult.GetRequiredValue(option);
            string url = parseResult.GetRequiredValue(option1);
            
        });

        return add;
    }
}
