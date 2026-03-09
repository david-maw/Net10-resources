namespace Net10;

public partial class MainPage : ContentPage
{
    int count = 0;

    public MainPage()
    {
        InitializeComponent();
        BindingContext = this;
    }
    public int Counter { get; set; } = 42;
}
