using System;

namespace BookMark.entity;

public class BookMarkEntity
{
    public required string Name { get; set; }
    public required string Url { get; set; }

    public BookMarkEntity()
    {
        Name = string.Empty;
        Url = string.Empty;
    }
}
