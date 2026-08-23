using System;
using Microsoft.Extensions.DependencyInjection;

namespace BookMark.service;


public class DependencyInjectService
{
    
    public static IServiceProvider ConfigureServices()
    {
        var serviceCollection = new ServiceCollection();
        serviceCollection.AddSingleton<IBookService, BookMarkService>();
        
        return serviceCollection.BuildServiceProvider();
    }
}
