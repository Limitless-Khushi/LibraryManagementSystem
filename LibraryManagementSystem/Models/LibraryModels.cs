using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystem.Models
{
    // Represents a structural Book entity row inside our SQL cluster database
    public class Book
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Book Title identity cannot be blank.")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Author metadata name is required.")]
        public string Author { get; set; } = string.Empty;

        [Required(ErrorMessage = "Standard ISBN registration string code is required.")]
        public string ISBN { get; set; } = string.Empty;

        [Range(0, 500, ErrorMessage = "Stock inventory volume allocations must hold valid positive values.")]
        public int TotalCopies { get; set; }
    }

    // Tracks transaction distribution logs mapping which borrower holds which book active link
    public class BorrowerLog
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Borrower client display name string value is required.")]
        public string BorrowerName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Registered validation Email location link required.")]
        [EmailAddress(ErrorMessage = "Invalid electronic email routing coordinates formatting patterns.")]
        public string Email { get; set; } = string.Empty;

        [Required]
        public int BookId { get; set; }

        // Navigation assembly properties mapping links back to physical book items rows
        public Book? BorrowedBook { get; set; }

        [Required]
        public DateTime BorrowDate { get; set; } = DateTime.Now;

        public DateTime? ReturnDate { get; set; }
    }
}