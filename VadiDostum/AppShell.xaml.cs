using VadiDostum.Pages;

namespace VadiDostum;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        Routing.RegisterRoute(Routes.Cottage, typeof(CottagePage));
        Routing.RegisterRoute(Routes.Diary, typeof(DiaryPage));
        Routing.RegisterRoute(Routes.River, typeof(RiverPage));
        Routing.RegisterRoute(Routes.Memory, typeof(MemoryPage));
        Routing.RegisterRoute(Routes.Sort, typeof(SortPage));
    }
}
