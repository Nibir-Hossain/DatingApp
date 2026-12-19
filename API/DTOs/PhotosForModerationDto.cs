namespace API.DTOs;

public class PhotosForModerationDto
{
    public int PhotoId { get; set; }
    public string? Url { get; set; }
    public bool IsApproved { get; set; }
}
