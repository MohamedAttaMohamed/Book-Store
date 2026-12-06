namespace BookStoreApp;

public sealed class AppConfiguration
{
    public string ConnectionString { get; }

    public AppConfiguration()
    {
        var dataFolder = Path.Combine(AppContext.BaseDirectory, "Data");
        Directory.CreateDirectory(dataFolder);

        var databaseFile = Path.Combine(dataFolder, "BookStore.db");
        ConnectionString = $"Data Source={databaseFile}";
    }
}
