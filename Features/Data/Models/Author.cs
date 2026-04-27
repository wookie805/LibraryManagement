namespace LibraryManagement.Features.Data.Models
{
    public class Author: Book
    {
        public new int AuthorId { get; set; }
        public required string Name { get; set; }
        public required string Description { get; set; }

    }
}

