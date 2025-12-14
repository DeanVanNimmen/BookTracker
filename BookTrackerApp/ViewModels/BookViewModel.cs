using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows.Input;
using BookTrackerApp.Models;

namespace BookTrackerApp.ViewModels;

public class BookViewModel : INotifyPropertyChanged
{
    public ObservableCollection<Book> Books { get; set; }

    private ObservableCollection<Book> _unreadBooks;
    public ObservableCollection<Book> UnreadBooks
    {
        get => _unreadBooks;
        set
        {
            _unreadBooks = value;
            OnPropertyChanged(nameof(UnreadBooks));
        }
    }

    public ICommand AddBookCommand { get; }
    public ICommand DeleteBookCommand { get; }

    public BookViewModel()
    {
        Books = new ObservableCollection<Book>
        {
            new Book { Title = "Dune", Author = "Frank Herbert", IsRead = false },
            new Book { Title = "1984", Author = "George Orwell", IsRead = true }
        };

        // Initialize UnreadBooks
        _unreadBooks = new ObservableCollection<Book>(Books.Where(b => !b.IsRead));

        AddBookCommand = new Command(AddBook);
        DeleteBookCommand = new Command<Book>(DeleteBook);
    }

    void AddBook()
    {
        var newBook = new Book
        {
            Title = "New Book",
            Author = "Unknown",
            IsRead = false
        };

        Books.Add(newBook);
        UnreadBooks.Add(newBook); // Add to observable collection
    }

    void DeleteBook(Book book)
    {
        if (book != null)
        {
            Books.Remove(book);
            UnreadBooks.Remove(book);
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged(string name) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
