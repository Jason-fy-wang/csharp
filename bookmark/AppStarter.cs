namespace bookmark;
using BookMark.service;
using BookMark.command;
using Microsoft.Extensions.DependencyInjection;

public class Program
{
    public static async Task<int> Main(string[] args)
    {
        var rootCommand = CommandEntry.BuildRootCommand();
        
        return await rootCommand.Parse(args).InvokeAsync();
    }
}
