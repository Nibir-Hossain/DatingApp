using System.Security.Claims;
using API.DTOs;
using API.Entities;
using API.Extensions;
using API.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Authorize]
    public class MembersController(IMemberRepository memberRepository) : BaseAPIController
    {
        [HttpGet] // api/members
        public async Task<ActionResult<IReadOnlyList<Member>>> GetMembers()
        {
            var members = await memberRepository.GetMembersAsync();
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
    }
}
