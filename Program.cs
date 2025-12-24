using DbWrapper.Core;
using DbWrapper.Core.ORM;
using DbWrapper.UI.ORM;

namespace ConsoleApp99
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            GlobalStyle.ApplyStyle("#FFFFFF", "#7FFF00", "#00FA9A");
            DbInstance db = new PostgreDb();
            db.SetConnectionParams("kval", "localhost", 5432, "postgres", "pass");
            AppState.SetDbInstance(db);
            AppDbContext context = new AppDbContext(db);
            context.AddSet<Trip>();
            context.AddSet<Ticket>();
            context.AddSet<Company>();
            AppState.SetContext(context);
            ApplicationConfiguration.Initialize();
            Application.Run(new AuthForm());
        }
    }
}