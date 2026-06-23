using JiraLike.Application.Comments.Commands;
using JiraLike.Application.Comments.DTOs;
using JiraLike.Application.Comments.Interfaces;
using JiraLike.Application.Common.Interfaces;
using JiraLike.Application.Common.Exceptions;
using MediatR;

namespace JiraLike.Application.Comments.Handlers;

public class UpdateCommentCommandHandler(ICommentRepository commentRepository, IUnitOfWork unitOfWork) : IRequestHandler<UpdateCommentCommand, CommentDto>
{
    public async Task<CommentDto> Handle(UpdateCommentCommand request, CancellationToken cancellationToken)
    {
        var comment = await commentRepository.GetByIdAsync(request.Id, cancellationToken);
        if (comment is null)
            throw new NotFoundException("Comment not found");

        comment.UpdateContent(request.Content);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return CommentDto.FromEntity(comment);
    }
}