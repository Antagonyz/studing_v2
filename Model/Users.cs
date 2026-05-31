using SQLite;

namespace studing.Model
{
    [Table("users")]
    public class User
    {
        [PrimaryKey, AutoIncrement]
        [Column("id")]
        public int Id { get; set; }

        [MaxLength(100)] 
        public string Username { get; set; }

        [MaxLength(100)]
        public string Password { get; set; }

        public int Variant { get; set; }

        public string Role { get; set; }

        public string AvailableTasks { get; set; }
    }
}