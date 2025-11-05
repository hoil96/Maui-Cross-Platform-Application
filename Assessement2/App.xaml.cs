namespace Assessement2
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            // NavigationPage로 MainPage 감싸기 👇
            //MainPage = new NavigationPage(new MainPage());
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }

    }
}