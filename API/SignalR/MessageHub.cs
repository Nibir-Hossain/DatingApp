using API.DTOs;
using API.Entities;
using API.Extensions;
using API.Interfaces;
using Microsoft.AspNetCore.SignalR;

namespace API.SignalR;

public class MessageHub(IUnitOfWork unitOfWork, IHubContext<PresenceHub> presenceHub) : Hub
{
    public override async Task OnConnectedAsync()
    {
        var httpContext = Context.GetHttpContext();
        var otherUser = httpContext?.Request?.Query["userId"].ToString() ?? throw new HubException("Other user not found");

        var groupName = GetGroupName(GetUserId(), otherUser);
        await Groups.AddToGroupAsync(Context.ConnectionId, groupName);
        await AddToGroup(groupName);

        var messages = await unitOfWork.MessageRepository.GetMessageThread(GetUserId(), otherUser);
        await Clients.Group(groupName).SendAsync("ReceiveMessageThread", messages);
    }

    public async Task SendMessage(CreateMessageDto createMessageDto)
    {
        var sender = await unitOfWork.MemberRepository.GetMemberByIdAsync(GetUserId());
        var recipient = await unitOfWork.MemberRepository.GetMemberByIdAsync(createMessageDto.RecipientId);

        if (sender is null || recipient is null || sender.Id == createMessageDto.RecipientId)
        {
            throw new HubException("Cannot send this message");
        }

        var message = new Message
        {
            Content = createMessageDto.Content,
            RecipientId = createMessageDto.RecipientId,
            SenderId = sender.Id
        };

        var groupName = GetGroupName(sender.Id, recipient.Id);
        var group = await unitOfWork.MessageRepository.GetMessageGroup(groupName);
        var userInGroup = group is not null && group.Connections.Any(x => x.UserId == message.RecipientId);
        if (userInGroup)
        {
            message.DateRead = DateTime.UtcNow;
        }

        unitOfWork.MessageRepository.AddMessage(message);
        if (await unitOfWork.Complete())
        {
            await Clients.Group(groupName).SendAsync("NewMessage", message.ToDto());

            var connections = await PresenceTracker.GetConnectionsForUser(message.RecipientId);
            if (connections is not null && connections.Count > 0 && !userInGroup)
            {
                await presenceHub.Clients.Clients(connections).SendAsync("NewMessageReceived", message.ToDto());
            }
            return;
        }
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        await unitOfWork.MessageRepository.RemoveConnection(Context.ConnectionId);
        await base.OnDisconnectedAsync(exception);
    }

    private static string GetGroupName(string caller, string other)
    {
        var stringCompare = string.CompareOrdinal(caller, other) < 0;
        return stringCompare ? $"{caller}-{other}" : $"{other}-{caller}";
    }

    private async Task<bool> AddToGroup(string groupName)
    {
        var group = await unitOfWork.MessageRepository.GetMessageGroup(groupName);
        var connection = new Connection(Context.ConnectionId, GetUserId());

        if (group is null)
        {
            group = new Group(groupName);
            unitOfWork.MessageRepository.AddGroup(group);
        }

        group.Connections.Add(connection);
        return await unitOfWork.Complete();
    }

    private string GetUserId()
    {
        return Context.User?.GetMemberId() ?? throw new HubException("Cannot get member id");
    }
}
