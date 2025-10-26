namespace CLI_Library_Management_System.Src.Models
{
    internal abstract class LibraryItem
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public string Location { get; set; }

        protected LibraryItem(int id, string name, string location)
        {
            ID = id;
            Name = name;
            Location = location;
        }

        public abstract void DisplayDetails();
    }
}
