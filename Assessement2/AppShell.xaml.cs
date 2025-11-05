using Assessement2.views;
namespace Assessement2
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute(nameof(MainPage), typeof(MainPage));
            Routing.RegisterRoute(nameof(LivestockPg), typeof(LivestockPg));
            Routing.RegisterRoute(nameof(ReportsPg), typeof(ReportsPg));
            Routing.RegisterRoute(nameof(QueryPg), typeof(QueryPg));
        }
    }
}
