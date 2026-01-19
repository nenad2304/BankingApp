using BankingApp.Presentation;

var config = new Configuration();

try
{ 
    var app = config.GetService<BankApplication>();
    app.Run();
}
finally
{ 
    config.Dispose();
}
