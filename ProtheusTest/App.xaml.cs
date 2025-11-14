using ProtheusTest.Services;

namespace ProtheusTest
{
    public partial class App : Application
    {
        // Agora está dentro da classe App, como deve ser
        public static TestCaseService TestService { get; private set; } = new TestCaseService();

        public App()
        {
            InitializeComponent();

            // Se sua página inicial é DashboardPage, mantenha:
            MainPage = new NavigationPage(new ProtheusTest.Views.DashboardPage());
        }
    }
}

