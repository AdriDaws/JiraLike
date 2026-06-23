using MediatR;
using JiraLike.Application.Projects.DTOs;

namespace JiraLike.Application.Projects.Queries;

public record GetProjectsQuery : IRequest<List<ProjectDto>>;