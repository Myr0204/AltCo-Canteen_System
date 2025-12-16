using SQLite;

namespace AltCo_Canteen_System.Models
{
    public class ConcessionaireModel
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public string ConcessionName { get; set; }
        public string StoreName { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string TemporaryPassword { get; set; }
        public DateTime DateCreated { get; set; }
        public bool IsActive { get; set; }
        public bool IsFirstLogin { get; set; }

        // NEW: Store Image and Details
        public string StoreImagePath { get; set; }
        public string Categories { get; set; }
        public string Description { get; set; }
    }
}