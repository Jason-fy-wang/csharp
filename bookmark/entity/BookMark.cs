using System;
using System.Diagnostics.CodeAnalysis;

namespace BookMark.entity;

[ExcludeFromCodeCoverage]
public class BookMarkEntity
{
    public required string Name { get; set; }
    public required string Url { get; set; }

    public required string Category { get; set; }

    [SetsRequiredMembers]
    public BookMarkEntity()
    {
        Name = string.Empty;
        Url = string.Empty;
        Category = string.Empty;
    }

    [SetsRequiredMembers]
    public BookMarkEntity(string name, string url, string category)
    {
        Name = name;
        Url = url;
        Category = category;
    }
}
