#!/bin/bash

#####################  project ##############################
dotnet new console -n BookMark -o bookmark --use-program-main --framework net10.0
dotnet new console --help
dotnet new solution -n BookMarkSolution -o .

#####################  solution ##############################
dotnet solution ./csharp.sln add ./bookmark/BookMark.csproj


#####################  package ##############################
dotnet package add System.CommandLine 
dotnet package add System.CommandLine -h

#####################  build ##############################
dotnet build -f net10.0 --sc -a x64 --os win 

#####################  publish ##############################


#####################  test ##############################
dotnet test

#####################  reference ##############################
dotnet reference add --project BootMarkTest.csproj  ../bookmark/BookMark.csproj

#####################  restore ##############################
dotnet restore 
