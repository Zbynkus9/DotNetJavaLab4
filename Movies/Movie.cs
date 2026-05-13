using System.ComponentModel.DataAnnotations;

namespace Movies;

public class Movie
{
    public int Id { get; set; }
    public string? Title { get; set; }
    public string? Description { get; set; }
    
    [DataType(DataType.Date)]
    public DateTime? ReleaseDate { get; set; }
    
    public float? Rate { get; set; }
    public int RatingCount { get; set; }
    public string? ImageUrl { get; set; }
}