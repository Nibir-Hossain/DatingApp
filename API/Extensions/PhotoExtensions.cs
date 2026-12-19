using System.Linq.Expressions;
using API.DTOs;
using API.Entities;

namespace API.Extensions;

public static class PhotoExtensions
{
    public static Expression<Func<Photo, PhotosForModerationDto>> ToDtoProjection()
    {
        return photo => new PhotosForModerationDto
        {
            PhotoId = photo.Id,
            Url = photo.Url,
            IsApproved = photo.IsApproved,
        };
    }
}
