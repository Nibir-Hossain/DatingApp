using API.DTOs;
using API.Entities;

namespace API.Interfaces;

public interface IPhotoRepository
{
    Task<IReadOnlyList<PhotosForModerationDto>> GetPhotosForModeration();
    Task<Photo?> GetPhotoByIdAsync(int photoId);
    Task ApprovePhoto(int photoId);
}
