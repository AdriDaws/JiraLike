using FluentAssertions;
using JiraLike.Domain.Entities;

namespace JiraLike.Domain.Tests.Entities;

public class CommentTests
{
    [Fact]
    public void WhenCreatingComment_ShouldSetId()
    {
        var comment = new Comment(Guid.NewGuid(), Guid.NewGuid(), null, "content");

        comment.Id.Should().NotBeEmpty();
    }

    [Fact]
    public void WhenCreatingComment_ShouldSetCreatedAtAndUpdatedAt()
    {
        var comment = new Comment(Guid.NewGuid(), Guid.NewGuid(), null, "content");

        comment.CreatedAt.Should().BeCloseTo(DateTime.Now, TimeSpan.FromMilliseconds(100));
        comment.UpdatedAt.Should().Be(comment.CreatedAt);
    }

    [Theory]
    [MemberData(nameof(PreviousCommentIdData))]
    public void WhenCreatingComment_ShouldSetTicketIdUserIdPreviousCommentIdAndContent(Guid? previousCommentIdValue)
    {
        var ticketId = Guid.NewGuid();
        var userId = Guid.NewGuid();
        var content = "content";

        var comment = new Comment(ticketId, userId, previousCommentIdValue, content);

        comment.TicketId.Should().Be(ticketId);
        comment.UserId.Should().Be(userId);
        comment.PreviousCommentId.Should().Be(previousCommentIdValue);
        comment.Content.Should().Be(content);
    }

    [Fact]
    public void WhenCreatingComment_WithNullContentShouldThrowArgumentNullException()
    {
        Action act = () => new Comment(Guid.NewGuid(), Guid.NewGuid(), null!, null!);

        act.Should().Throw<ArgumentNullException>()
            .WithMessage("Value cannot be null. (Parameter 'content')");
    }

    [Fact]
    public void WhenUpdatingComment_ShouldUpdateContent()
    {
        var comment = new Comment(Guid.NewGuid(), Guid.NewGuid(), null, "content");

        var newContent = "new content";

        comment.Update(newContent);

        comment.Content.Should().Be(newContent);
    }

    [Fact]
    public void WhenUpdatingComment_ShouldUpdateContentAndUpdatedAt()
    {
        var comment = new Comment(Guid.NewGuid(), Guid.NewGuid(), null, "content");

        var newContent = "new content";

        comment.Update(newContent);

        comment.UpdatedAt.Should().BeCloseTo(DateTime.Now, TimeSpan.FromMilliseconds(100));
        comment.Content.Should().Be(newContent);
    }

    [Fact]
    public void WhenUpdatingComment_WithNullContentShouldThrowArgumentNullException()
    {
        var comment = new Comment(Guid.NewGuid(), Guid.NewGuid(), null, "content");

        Action act = () => comment.Update(null!);

        act.Should().Throw<ArgumentNullException>()
            .WithMessage("Value cannot be null. (Parameter 'content')");
    }

    public static IEnumerable<object[]> PreviousCommentIdData =>
        new List<object[]>
        {
            new object[] { null! },
            new object[] { Guid.NewGuid() },
        };
}
