using System;
using BookMark.service;
using BookMark.command;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NSubstitute;

namespace BootMarkTest.command.import;

[TestClass]
public class ImportCommandTest
{

    [TestMethod]
    public void TestImportOperation()
    {
        IBookService service =  Substitute.For<IBookService>();

        
    }
}
