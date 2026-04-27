namespace LibraryManagement.Features.Data.Models
{

namespace LibraryManagement.Models
    {
        public class Return
        {
            public int ReturnId { get; set; }

            //Borrow record
            public int BorrowId { get; set; }

            //  (who returned the book)
            public int UserId { get; set; }

            // Foreign key to Book
            public int BookId { get; set; }

            public DateTime ReturnDate { get; set; }

            public int DaysOverdue { get; set; }

            // Fayns charged for late return
            public decimal FineCharged { get; set; }

            public bool IsFineCollected { get; set; }

            public string Remarks { get; set; } 
        }
    }
}
