using API.DTOs;
using API.Entities;
using API.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API.Controllers;

public class AdminController(UserManager<AppUser> userManager, IUnitOfWork unitOfWork, IPhotoService photoService) : BaseAPIController
{
    [Authorize(Policy = "RequireAdminRole")]
    [HttpGet("users-with-roles")]
    public async Task<ActionResult> GetUsersWithRoles()
    {
        var users = await userManager.Users.ToListAsync();
        var userList = new List<object>();
        foreach (var user in users)
        {
            var roles = await userManager.GetRolesAsync(user);
            userList.Add(new
            {
                user.Id,
                user.Email,
                Roles = roles
            });
        }
        return Ok(userList);
    }

    [Authorize(Policy = "RequireAdminRole")]
    [HttpPost("edit-roles/{userId}")]
    public async Task<ActionResult> EditRoles(string userId, [FromQuery] string roles)
    {
        if (string.IsNullOrEmpty(roles)) return BadRequest("You must select at least one role");

        var user = await userManager.FindByIdAsync(userId);
        if (user is null) return BadRequest("Could not retrieve user");

        var selectedRoles = roles.Split(",").ToArray();
        var userRoles = await userManager.GetRolesAsync(user);

        var result = await userManager.AddToRolesAsync(user, selectedRoles.Except(userRoles));
        if (!result.Succeeded) return BadRequest("Failed to add to roles");

        result = await userManager.RemoveFromRolesAsync(user, userRoles.Except(selectedRoles));
        if (!result.Succeeded) return BadRequest("Failed to remove from roles");

        return Ok(await userManager.GetRolesAsync(user));
    }

    [Authorize(Policy = "ModeratePhotoRole")]
    [HttpGet("photos-to-moderate")]
    public async Task<ActionResult<PhotosForModerationDto>> GetPhotosForModeration()
    {
        return Ok(await unitOfWork.PhotoRepository.GetPhotosForModeration());
    }

    [Authorize(Policy = "ModeratePhotoRole")]
    [HttpPut("approve-photo/{id}")]
    public async Task<ActionResult> ApprovePhoto(int id)
    {
        var photo = await unitOfWork.PhotoRepository.GetPhotoByIdAsync(id);
        if (photo is null || photo.IsApproved) return BadRequest("Cannot approve this photo");

        var member = await unitOfWork.MemberRepository.GetMemberForUpdateAsync(photo.MemberId);
        if (member is null) return BadRequest("Could not get member");

        await unitOfWork.PhotoRepository.ApprovePhoto(photo.Id);

        if (member.ImageUrl is null)
        {
            member.ImageUrl = photo.Url;
            member.User.ImageUrl = photo.Url;
            member.Photos.Add(photo);
        }

        if (await unitOfWork.Complete()) return Ok();
        return BadRequest("Failed to approve photo");
    }

    [Authorize(Policy = "ModeratePhotoRole")]
    [HttpPut("reject-photo/{id}")]
    public async Task<ActionResult> RejectPhoto(int id)
    {
        var photo = await unitOfWork.PhotoRepository.GetPhotoByIdAsync(id);
        if (photo is null || photo.IsApproved || photo.PublicId is null) return BadRequest("Cannot reject this photo");

        var member = await unitOfWork.MemberRepository.GetMemberForUpdateAsync(photo.MemberId);
        if (member is null) return BadRequest("Could not get member");

        var result = await photoService.DeletePhotoAsync(photo.PublicId);
        if (result.Error is not null) return BadRequest(result.Error.Message);

        member.Photos.Remove(photo);
        if (await unitOfWork.Complete()) return Ok();
        return BadRequest("Failed to reject photo");
    }
}
