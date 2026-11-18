using API.DTOs;
using API.Entities;
using API.Extensions;
using API.Helpers;
using API.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Authorize]
    public class MembersController(IMemberRepository memberRepository, IPhotoService photoService) : BaseAPIController
    {
        [HttpGet] // api/members
        public async Task<ActionResult<IReadOnlyList<Member>>> GetMembers([FromQuery] MemberParams memberParams)
        {
            memberParams.CurrentMemberId = User.GetMemberId();
            var members = await memberRepository.GetMembersAsync(memberParams);
            return Ok(members);
        }

        [HttpGet("{id}")] // api/members/bob-id
        public async Task<ActionResult<Member>> GetMember(string id)
        {
            var member = await memberRepository.GetMemberByIdAsync(id);
            if (member == null) return NotFound();
            return Ok(member);
        }

        [HttpGet("{id}/photos")] // api/members/bob-id/photos
        public async Task<ActionResult<IReadOnlyList<Photo>>> GetMemberPhotos(string id)
        {
            var photos = await memberRepository.GetMemberPhotosAsync(id);
            return Ok(photos);
        }

        [HttpPut]
        public async Task<ActionResult> UpdateMember(UpdateMemberDto updateMemberDto)
        {
            var memberId = User.GetMemberId();
            if (memberId is null) return BadRequest("Could not find id in token");
            var member = await memberRepository.GetMemberForUpdateAsync(memberId);
            if (member is null) return BadRequest("Could not get member");

            member.DisplayName = updateMemberDto.DisplayName ?? member.DisplayName;
            member.Description = updateMemberDto.Description ?? member.Description;
            member.City = updateMemberDto.City ?? member.City;
            member.Country = updateMemberDto.Country ?? member.Country;

            member.User.DisplayName = updateMemberDto.DisplayName ?? member.User.DisplayName;
            // memberRepository.Update(member); // optional

            if (await memberRepository.SaveAllAsync()) return NoContent();

            return BadRequest("Failed to update member");
        }

        [HttpPost("add-photo")]
        public async Task<ActionResult<Photo>> AddPhoto([FromForm] IFormFile file)
        {
            var memberId = User.GetMemberId();
            if (memberId is null) return BadRequest("Could not find id in token");
            var member = await memberRepository.GetMemberForUpdateAsync(memberId);
            if (member is null) return BadRequest("Could not get member");

            var result = await photoService.UploadPhotoAsync(file);

            if (result.Error is not null) return BadRequest(result.Error.Message);

            var photo = new Photo
            {
                Url = result.SecureUrl.AbsoluteUri,
                PublicId = result.PublicId,
                MemberId = memberId
            };

            if (member.ImageUrl is null)
            {
                member.ImageUrl = photo.Url;
                member.User.ImageUrl = photo.Url;
            }

            member.Photos.Add(photo);

            if (await memberRepository.SaveAllAsync()) return photo;

            return BadRequest("Problem adding photo");
        }

        [HttpPut("set-main-photo/{photoId}")]
        public async Task<ActionResult> SetMainPhoto(int photoId)
        {
            var member = await memberRepository.GetMemberForUpdateAsync(User.GetMemberId());
            if (member is null) return BadRequest("Could not get member");

            var photo = member.Photos.SingleOrDefault(x => x.Id == photoId);
            if (photo is null || member.ImageUrl == photo.Url)
            {
                return BadRequest("Cannot set this as main image");
            }

            member.ImageUrl = photo.Url;
            member.User.ImageUrl = photo.Url;

            if (await memberRepository.SaveAllAsync()) return NoContent();

            return BadRequest("Failed to set main photo");
        }

        [HttpDelete("delete-photo/{photoId}")]
        public async Task<ActionResult> DeletePhoto(int photoId)
        {
            var member = await memberRepository.GetMemberForUpdateAsync(User.GetMemberId());
            if (member is null) return BadRequest("Could not get member");

            var photo = member.Photos.SingleOrDefault(x => x.Id == photoId);
            if (photo is null || member.ImageUrl == photo.Url)
            {
                return BadRequest("Cannot delete this photo");
            }

            if (photo.PublicId is not null)
            {
                var result = await photoService.DeletePhotoAsync(photo.PublicId);
                if (result.Error is not null) return BadRequest(result.Error.Message);
            }

            member.Photos.Remove(photo);

            if (await memberRepository.SaveAllAsync()) return Ok();

            return BadRequest("Failed to delete photo");
        }
    }
}
