namespace bookmark;

public class Program
{
    public static void Main(string[] args)
    {
        var bookMarkService = new BookMark.service.BookMarkService();
        var commandOptionsService = new BookMark.service.CommandOptionsService(bookMarkService);
        var rootCommand = commandOptionsService.BuildRootCommand();
        
        rootCommand.Parse(args).Invoke();
    }
}
