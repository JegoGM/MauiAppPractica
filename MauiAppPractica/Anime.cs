namespace MauiAppPractica
{
    
    public class JikanResponse
    {
        public AnimeData? data { get; set; }
    }

    
    public class AnimeData
    {
        public string? title_english { get; set; }
        public string? synopsis { get; set; }
        public Images? images { get; set; }
    }

    
    public class Images
    {
        public Jpg? jpg { get; set; }
    }

    
    public class Jpg
    {
        public string? image_url { get; set; }
    }
}