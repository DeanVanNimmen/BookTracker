namespace BookTrackerApp.Views;

public partial class BookDetailPage : ContentPage
{
    public BookDetailPage(object book)
    {
        InitializeComponent();
        BindingContext = book;
    }
}
