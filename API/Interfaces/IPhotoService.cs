using CloudinaryDotNet.Actions;

namespace API.Interfaces;

public interface IPhotoService
{
    public Task<ImageUploadResult> UploadPhotoAsync(IFormFile file);
    public Task<DeletionResult> DeletePhotoAsync(string publicId);
}
