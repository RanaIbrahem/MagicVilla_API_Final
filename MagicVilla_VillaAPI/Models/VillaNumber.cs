using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MagicVilla_VillaAPI.Models
{
    public class VillaNumber
    {
        // 'Villa' represents the villa type (e.g., "Luxury Villa").
        // 'VillaNumber' represents individual units of that type (e.g., 101, 102, 103).
        // This helps manage availability and reservations per unit, not just per type.

        //sth provided by the user
        [Key, DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int VillaNo { get; set; }

        [ForeignKey("Villa")]
        public int VillaId { get; set; }
        public Villa Villa { get; set; } // Navigation property to the Villa entity
        public string SpecialDetails { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime UpdatedDate { get; set; }
    }
}
