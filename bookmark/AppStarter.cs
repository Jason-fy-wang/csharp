namespace bookmark;

public class Program
{
    public static async Task<int> Main(string[] args)
    {
        var bookMarkService = new BookMark.service.BookMarkService();
        var commandOptionsService = new BookMark.service.CommandOptionsService(bookMarkService);
        var rootCommand = commandOptionsService.BuildRootCommand();
        
        return await rootCommand.Parse(args).InvokeAsync();
    }
}
