using FluentAssertions;
using JiraLike.Domain.Entities;

namespace JiraLike.Domain.Tests.Entities;

public class CommentTests
{
    [Fact]
    public void WhenCreatingComment_ShouldSetContent()
    {
        var comment = new Comment(Guid.NewGuid(), Guid.NewGuid(), null, "Looks good");

        comment.Content.Should().Be("Looks good");
    }

    [Fact]
    public void WhenUpdatingContent_ShouldUpdateContent()
    {
        var comment = new Comment(Guid.NewGuid(), Guid.NewGuid(), null, "Looks good");

        comment.UpdateContent("Needs changes");

        comment.Content.Should().Be("Needs changes");
    }
}
