using Nov2026.ConsoleApp;
using Nov2026.ConsoleApp.Services;

// AdoDotNetService adoDotNetService = new AdoDotNetService();

// adoDotNetService.Read();

DapperService dapperService = new DapperService();
dapperService.Read();

Console.Write("Press any key to exit...");
Console.ReadLine();