namespace MVC_TASK.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;//I put string .empty to avoid nullable warnings
    }
}
