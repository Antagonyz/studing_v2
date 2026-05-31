using SQLite;

namespace studing.Model
{
    [Table("task_data")]
    public class TaskData
    {
        [PrimaryKey, AutoIncrement]
        [Column("id")]
        public int Id { get; set; }

        [Indexed]
        public int VariantNumber { get; set; }
        public int TaskNumber { get; set; }
        public string InputParameters { get; set; }
    }
}