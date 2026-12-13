using Tark.Domain.Entities.WorkItems;
using Tark.Domain.Enums;

namespace Tark.Domain.Tests;

public class IssueTests
{
    private readonly Issue _issue = new(Guid.NewGuid(), 1, "Issue");

    [Fact]
    public void CompletionTracksTransitionsBetweenStateGroups()
    {
        var now = DateTimeOffset.UnixEpoch;
        _issue.ChangeState(Guid.NewGuid(), StateGroup.Completed, now);
        _issue.ChangeState(Guid.NewGuid(), StateGroup.Completed, now.AddMinutes(1));
        Assert.Equal(now, _issue.CompletedAt);
        _issue.ChangeState(Guid.NewGuid(), StateGroup.Unstarted, now);
        Assert.False(_issue.IsCompleted);
        _issue.ChangeState(Guid.NewGuid(), StateGroup.Completed, now.AddMinutes(2));
        Assert.Equal(now.AddMinutes(2), _issue.CompletedAt);
        _issue.ChangeState(null, null, now);
        Assert.Null(_issue.CompletedAt);
    }

    [Fact]
    public void MissingGroupCannotPartiallyChangeState()
    {
        Assert.Throws<ArgumentException>(() =>
            _issue.ChangeState(Guid.NewGuid(), null, DateTimeOffset.UnixEpoch));
        Assert.Null(_issue.StateId);
    }

    [Fact]
    public void InvalidDateRangePreservesPreviousDates()
    {
        var day = new DateOnly(2026, 12, 13);
        _issue.SetDates(day, day);
        Assert.Throws<ArgumentException>(() => _issue.SetDates(day.AddDays(1), day));
        Assert.Equal(day, _issue.StartDate);
        Assert.Equal(day, _issue.TargetDate);
    }
}
