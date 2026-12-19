using API.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace API.Data;

public class UnitOfWork(AppDbContext context) : IUnitOfWork
{
    private MemberRepository? _memberRepository;
    private MessageRepository? _messageRepository;
    private LikesRepository? _likesRepository;
    private PhotoRepository? _photoRepository;

    public IMemberRepository MemberRepository => _memberRepository ??= new MemberRepository(context);

    public IMessageRepository MessageRepository => _messageRepository ??= new MessageRepository(context);

    public ILikesRepository LikesRepository => _likesRepository ??= new LikesRepository(context);
    public IPhotoRepository PhotoRepository => _photoRepository ??= new PhotoRepository(context);

    public async Task<bool> Complete()
    {
        try
        {
            var changes = await context.SaveChangesAsync();
            return changes > 0;
        }
        catch (DbUpdateException ex)
        {
            throw new Exception("An eeror occured while saving changes", ex);
        }
    }

    public bool HasChanges()
    {
        return context.ChangeTracker.HasChanges();
    }
}
