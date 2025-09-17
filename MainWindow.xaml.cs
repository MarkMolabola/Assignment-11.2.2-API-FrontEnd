using System.Net.Http;
using System.Text;
using System.Windows;
using System.Net.Http.Json;
using System.Text.Json;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Assignment_11._2._2_API_FrontEnd
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    
    public partial class MainWindow : Window
    {
        HttpClient booksClient = new HttpClient();
        public MainWindow()
        {

            InitializeComponent();
            booksClient.BaseAddress = new Uri("http://localhost:5285/api/Books");
        }
        Book selectedBook;
        private async void UpdateBookBtn_Click(object sender, RoutedEventArgs e)
        {
            selectedBook = (sender as FrameworkElement).DataContext as Book;
            int ID = Convert.ToInt32(UpBookIdBox.Text);
            using StringContent content = new(JsonSerializer.Serialize(new Book
            {
                BookId = ID,
                Title = UpTitleBox.Text,
                Author = UpAuthorBox.Text,
                Description = UpDescriptionBox.Text
            }), Encoding.UTF8, "application/json");
            var response = await booksClient.PutAsync($"/api/Books/{ID}",content);
            response.EnsureSuccessStatusCode();

            var response1 = await booksClient.GetAsync(booksClient.BaseAddress);

            var books = await response1.Content.ReadFromJsonAsync<List<Book>>();
            BookDG.ItemsSource = books;
        }
  
        private async void AddBookBtn_Click(object sender, RoutedEventArgs e)
        {
            using StringContent content = new(JsonSerializer.Serialize(new Book
            {
                BookId = Convert.ToInt32(AddBookIdBox.Text),
                Title = AddTitleBox.Text,
                Author = AddAuthorBox.Text,
                Description = AddDescriptionBox.Text
            }), Encoding.UTF8, "application/json");
            using var response = booksClient.PostAsync(booksClient.BaseAddress, content).Result;
            if (response.IsSuccessStatusCode)
            {
                MessageBox.Show("Movie added successfully");
            }
            else
            {
                MessageBox.Show("Error " + response.StatusCode);
            }
            var response1 = await booksClient.GetAsync(booksClient.BaseAddress);

            var books = await response1.Content.ReadFromJsonAsync<List<Book>>();
            BookDG.ItemsSource = books;

        }

        
       
        
        private void UpdateBook(object sender, RoutedEventArgs e)
        {
            selectedBook = (sender as FrameworkElement).DataContext as Book;
            UpdateBookGrid.DataContext = selectedBook;
        }
        private async void DeleteBookAsync(object sender, RoutedEventArgs e)
        {
            selectedBook = (sender as FrameworkElement).DataContext as Book;
            int ID = selectedBook.BookId;

            var response = await booksClient.DeleteAsync($"/api/Books/{ID}");
            response.EnsureSuccessStatusCode();

            var response1 = await booksClient.GetAsync(booksClient.BaseAddress);

            var books = await response1.Content.ReadFromJsonAsync<List<Book>>();
            BookDG.ItemsSource = books;
        }
        private async void RefreshBtn_Click(object sender, RoutedEventArgs e)
        {
            var response = await booksClient.GetAsync(booksClient.BaseAddress);
        
            var books = await response.Content.ReadFromJsonAsync<List<Book>>();
            BookDG.ItemsSource = books;
        }

    }
}