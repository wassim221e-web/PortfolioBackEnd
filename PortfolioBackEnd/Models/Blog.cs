namespace PortfolioBackEnd.Models
{
    public class Blog
    {
        public Guid Id { get; set; }
        public string Title { get; set; }      
        public string Slug { get; set; }          
        public string ContentJson { get; set; }   
        public string CoverImageUrl { get; set; } 
        public string ShortDescription { get; set; }
        public List<string>Tages { get; set; }
        
        public DateTime DateCreated { get; set; } = DateTime.UtcNow;
        public DateTime? DateUpdated { get; set; }
        public int Loves { get; set; } = 0;
        public int Views { get; set; } = 0;

        public Blog()
        {
            
        }
        public Blog( string title, string slug, string contentJson, string coverImageUrl, string shortDescription, List<string> tages, DateTime? updatedAt, int loves, int views)
        {
            Title = title;
            Slug = slug;
            ContentJson = contentJson;
            CoverImageUrl = coverImageUrl;
            ShortDescription = shortDescription;
            Tages = tages;
            DateUpdated=updatedAt;
            Loves = loves;
            Views = views;
        }
    }
}