namespace KartTrackBuddy.Views;

public partial class FaqPage : ContentPage
{
    public FaqPage()
    {
        InitializeComponent();
    }

    private void OnToggle1(object sender, EventArgs e)
    {
        Ans1.IsVisible = !Ans1.IsVisible;
        Arrow1.Text = Ans1.IsVisible ? "?" : "?";
    }

    private void OnToggle2(object sender, EventArgs e)
    {
        Ans2.IsVisible = !Ans2.IsVisible;
        Arrow2.Text = Ans2.IsVisible ? "?" : "?";
    }

    private void OnToggle3(object sender, EventArgs e)
    {
        Ans3.IsVisible = !Ans3.IsVisible;
        Arrow3.Text = Ans3.IsVisible ? "?" : "?";
    }

    private void OnToggle4(object sender, EventArgs e)
    {
        Ans4.IsVisible = !Ans4.IsVisible;
        Arrow4.Text = Ans4.IsVisible ? "?" : "?";
    }

    private void OnToggle5(object sender, EventArgs e)
    {
        Ans5.IsVisible = !Ans5.IsVisible;
        Arrow5.Text = Ans5.IsVisible ? "?" : "?";
    }
}
