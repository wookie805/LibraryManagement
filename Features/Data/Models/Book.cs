namespace LibraryManagement.Features.Data.Models
{
    public class Book
    {
        public int BookId { get; set; }
        public required string Title { get; set; }
        public required string ISBN { get; set; }
        public int AuthorId { get; set; }
        public int CategoryId { get; set; }
        public int TotalCopies { get; set; }
        public int AvailableCopies { get; set; }
        public DateTime PublishedDate { get; set; }
    }
}
