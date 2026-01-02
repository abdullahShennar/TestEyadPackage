namespace WebApplication2.Models
{
    public class Item
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Title { get; set; }
        public string Url { get; set; }
        public bool IsDeleted { get; set; }
        = false;
        public bool IsModified { get; set; }
        = false;

    }
}
