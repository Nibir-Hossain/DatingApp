using API.DTOs;
using API.Entities;
using API.Extensions;
using API.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace API.Data;

public class PhotoRepository(AppDbContext context) : IPhotoRepository
{
    public async Task ApprovePhoto(int photoId)
    {
        var photo = await context.Photos.FindAsync(photoId);
        if (photo is not null)
        {
            photo.IsApproved = true;
        }
    }

    public async Task<IReadOnlyList<PhotosForModerationDto>> GetPhotosForModeration()
    {
        return await context.Photos.Where(x => x.IsApproved == false).Select(PhotoExtensions.ToDtoProjection()).ToListAsync();
    }

    public async Task<Photo?> GetPhotoByIdAsync(int photoId)
    {
        return await context.Photos.FindAsync(photoId);
    }
}
