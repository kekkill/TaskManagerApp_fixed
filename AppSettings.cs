namespace TaskManagerApp
{
    public static class AppSettings
    {
        public static string ConnectionString =>
            "Server=(localdb)\\mssqllocaldb;Database=TaskManagerDB;Trusted_Connection=True;TrustServerCertificate=True;";
    }
}