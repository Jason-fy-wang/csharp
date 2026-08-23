using System;
using System.CommandLine;
using BookMark.service;
using Microsoft.Extensions.DependencyInjection;
namespace BookMark.command;

public class CommandEntry
{

    public CommandEntry()
    {

    }

    public static Command BuildRootCommand()
    {
        RootCommand rootCommand = new RootCommand("Bookmark Command Line Interface");
        var service = DependencyInjectService.ConfigureServices().GetRequiredService<IBookService>();
        rootCommand.Subcommands.Add(new link.LinkCommand(service));
        return rootCommand;
    }
}
