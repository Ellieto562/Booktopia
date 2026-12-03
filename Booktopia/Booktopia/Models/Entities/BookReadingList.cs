using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Booktopia.Models.Entities
{
    public class BookReadingList
    {
        [Required]
        public int BookId { get; set; }

        [Required]
        public int ReadingListId { get; set; }

        [ForeignKey(nameof(BookId))]
        public Book Book { get; set; } = null!;

        [ForeignKey(nameof(ReadingListId))]
        public ReadingList ReadingList { get; set; } = null!;
    }
}
