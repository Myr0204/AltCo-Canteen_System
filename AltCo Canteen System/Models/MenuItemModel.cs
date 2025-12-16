using SQLite;

namespace AltCo_Canteen_System.Models
{
    public class MenuItemModel
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public int ConcessionaireId { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int QuantityAvailable { get; set; }
        public bool IsAvailable { get; set; }
        public string ImagePath { get; set; }
        public string Category { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}