using MediatR;
using JiraLike.Application.Comments.DTOs;

namespace JiraLike.Application.Comments.Commands;

public record UpdateCommentCommand(Guid Id, string Content) : IRequest<CommentDto>;