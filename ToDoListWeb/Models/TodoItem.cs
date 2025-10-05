
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ToDoListWeb.Models
{
    public class TodoItem
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        public static string UserName { get; set; } = "User";

        public string Description { get; set; }


        [DataType(DataType.DateTime)]
        public DateTime Deadline { get; set; }


        [NotMapped]
        public string FilePath { get; set; }

        [NotMapped]
        public IFormFile UploadedFile { get; set; }
    }
}