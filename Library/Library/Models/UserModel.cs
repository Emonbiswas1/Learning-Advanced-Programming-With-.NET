using System.ComponentModel.DataAnnotations;

namespace Library.Models
{
    public class UserModel
    {
        [Required]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = null!;

        [Required]
        public int BookCount { get; set; }


        public string BorrowDate { get; set; } = null!;


        public string ReturnDate { get; set; } = null!;
    }
}
