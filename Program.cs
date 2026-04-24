namespace TransportManagement;

static class Program
{
    /// <summary>
    ///  The main entry point for the application.
    /// </summary>
    [STAThread]
    static void Main()
    {
        // To customize application configuration such as set high DPI settings or default font,
        // see https://aka.ms/applicationconfiguration.
        ApplicationConfiguration.Initialize();
        
        // Try initializing Oracle Database Tables automatically
        var oracleService = new TransportManagement.Data.OracleDataService();
        oracleService.InitializeDatabase();

        Application.Run(new LoginForm());
    }    
}