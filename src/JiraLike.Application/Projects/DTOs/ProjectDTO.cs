using JiraLike.Domain.Entities;
using JiraLike.Domain.Enums;

namespace JiraLike.Application.Projects.DTOs;

public record ProjectDto(Guid Id, string Title, string Description, DateOnly DueDate, ProjectStatus Status)
{
    public static ProjectDto FromEntity(Project project) => new(project.Id, project.Title, project.Description, project.DueDate, project.Status);
}

