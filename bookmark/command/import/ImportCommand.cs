using System;

using System.CommandLine;
using System.IO.Abstractions;
using BookMark.service;
using BookMark.entity;
using System.Text.Json;
namespace BookMark.command.import;

public class ImportCommand: Command
{

    private readonly IFileSystem _fileSystem;
    private readonly Option<FileInfo> _filePathOption;

    private readonly IBookService _bookService;

    public ImportCommand(IFileSystem fileSystem, IBookService bookService) : base("import", "Import bookmarks from a file")
    {
        _fileSystem = fileSystem == null ? new FileSystem() : fileSystem;
        _bookService = bookService;

        // Define options for the import command
        _filePathOption = new Option<FileInfo>("--file", new string[]{"-f"})
        {
            Description = "Path to the file containing bookmarks to import",
            Required = true,
        };

        _filePathOption.AcceptLegalFileNamesOnly();
        _filePathOption.AcceptExistingOnly();
        _filePathOption.AcceptLegalFilePathsOnly();
        
        this.Options.Add(_filePathOption);

        // Set the action to be performed when the command is invoked
        this.SetAction((parseResult) =>
        {
            FileInfo filePath = parseResult.GetRequiredValue<FileInfo>(_filePathOption);
            ImportBookmarks(filePath.FullName);
        });
    }

    private void ImportBookmarks(string filePath)
    {
        // Implement the logic to import bookmarks from the specified file
        Console.WriteLine($"Importing bookmarks from: {filePath}");
        var text = _fileSystem.File.ReadAllText(filePath);
        var books = JsonSerializer.Deserialize<List<BookMarkEntity>>(text);
        _bookService.ImportBookMarks(books);
    }
}
