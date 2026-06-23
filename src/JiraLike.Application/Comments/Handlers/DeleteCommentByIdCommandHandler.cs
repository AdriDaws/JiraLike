using JiraLike.Application.Comments.Commands;
using JiraLike.Application.Comments.Interfaces;
using JiraLike.Application.Common.Interfaces;
using JiraLike.Application.Common.Exceptions;
using MediatR;

namespace JiraLike.Application.Comments.Handlers;

public class DeleteCommentByIdCommandHandler(ICommentRepository commentRepository, IUnitOfWork unitOfWork) : IRequestHandler<DeleteCommentByIdCommand, Unit>
{
    public async Task<Unit> Handle(DeleteCommentByIdCommand request, CancellationToken cancellationToken)
    {
        var comment = await commentRepository.GetByIdAsync(request.Id, cancellationToken);
        if (comment is null)
            throw new NotFoundException("Comment not found");

        commentRepository.Remove(comment);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}