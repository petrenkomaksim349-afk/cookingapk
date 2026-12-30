namespace cookingapk;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
        UserAppTheme = AppTheme.Light; // однаковий світлий вигляд на всіх телефонах (для скриншотів)
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        // NavigationPage дає верхню панель із заголовком і кнопку «Назад»
        return new Window(new NavigationPage(new MainPage()));
    }
}
