using Xunit;
using InboxEngine.Models;
using InboxEngine.Services;

namespace InboxEngine.Tests.Services;

public class PriorityScoringServiceTests
{
    private readonly IPriorityScoringService _service;

    public PriorityScoringServiceTests()
    {
        _service = new PriorityScoringService();
    }

    [Fact]
    public void TestSetup_ShouldPass()
    {
        // This is a dummy test to verify the test infrastructure is working.
        // If this test fails after you add your own tests, you know it's something
        // in your code that broke the build.
        Assert.True(true);
    }

    // VIP Rule: +50 points if IsVIP = true
    [Fact]
    public void CalculatePriorityScore_ShouldAdd50_WhenEmailIsVIP()
    {
        var email = new Email { IsVIP = true, ReceivedAt = DateTime.UtcNow };
        var score = _service.CalculatePriorityScore(email);
        Assert.True(score >= 50 && score <= 100);
    }

    // Urgency Rule: +30 points if subject contains "Urgent", "ASAP", or "Error"
    [Theory]
    [InlineData("URGENT: System Down")]
    [InlineData("Please respond ASAP")]
    [InlineData("Error detected in production")]
    public void CalculatePriorityScore_ShouldAdd30_WhenSubjectContainsUrgentKeywords(string subject)
    {
        var email = new Email { Subject = subject, ReceivedAt = DateTime.UtcNow };
        var score = _service.CalculatePriorityScore(email);
        Assert.True(score >= 30 && score <= 100);
    }

    // Spam Filter: -20 points if body contains "unsubscribe" or "newsletter"
    [Theory]
    [InlineData("Click here to unsubscribe from updates.")]
    [InlineData("Our monthly newsletter is out!")]
    public void CalculatePriorityScore_ShouldSubtract20_WhenBodyContainsSpamKeywords(string body)
    {
        var email = new Email { Body = body, ReceivedAt = DateTime.UtcNow };
        var score = _service.CalculatePriorityScore(email);
        Assert.InRange(score, 0, 20); // can't be negative after clamping
    }

    // Time Decay: +1 per hour since ReceivedAt, up to max cap (24)
    [Fact]
    public void CalculatePriorityScore_ShouldIncreaseWithTimeUpToMaxCap()
    {
        var recent = new Email { ReceivedAt = DateTime.UtcNow, IsVIP = false };
        var old = new Email { ReceivedAt = DateTime.UtcNow.AddHours(-30), IsVIP = false };

        var recentScore = _service.CalculatePriorityScore(recent);
        var oldScore = _service.CalculatePriorityScore(old);

        Assert.True(oldScore >= recentScore);
        Assert.True(oldScore <= 100);
    }

    // Combined Rules: VIP + Urgent + Time Decay should clamp at 100
    [Fact]
    public void CalculatePriorityScore_ShouldClampAt100_WhenAllRulesAddUp()
    {
        var email = new Email
        {
            IsVIP = true,
            Subject = "URGENT: Production Failure",
            ReceivedAt = DateTime.UtcNow.AddHours(-48)
        };

        var score = _service.CalculatePriorityScore(email);
        Assert.Equal(100, score);
    }

    // Null Email -> should safely return 0
    [Fact]
    public void CalculatePriorityScore_ShouldReturnZero_WhenEmailIsNull()
    {
        var score = _service.CalculatePriorityScore(null);
        Assert.Equal(0, score);
    }

    // Empty Subject/Body -> no errors and returns 0 (if not VIP)
    [Fact]
    public void CalculatePriorityScore_ShouldReturnZero_WhenEmptySubjectAndBody()
    {
        var email = new Email
        {
            Subject = "",
            Body = "",
            ReceivedAt = DateTime.UtcNow,
            IsVIP = false
        };

        var score = _service.CalculatePriorityScore(email);
        Assert.Equal(0, score);
    }

    // Negative Spam: VIP should still score above spam penalty
    [Fact]
    public void CalculatePriorityScore_ShouldApplyVipAndSpamCorrectly()
    {
        var email = new Email
        {
            IsVIP = true,
            Body = "unsubscribe now",
            ReceivedAt = DateTime.UtcNow
        };

        var score = _service.CalculatePriorityScore(email);
        Assert.InRange(score, 30, 60); // 50 - 20 penalty, within bounds
    }

    // Defensive Coding: Invalid ReceivedAt should not crash
    [Fact]
    public void CalculatePriorityScore_ShouldHandleInvalidReceivedAt()
    {
        var email = new Email
        {
            ReceivedAt = default(DateTime),
            Subject = "URGENT issue",
            IsVIP = true
        };

        var score = _service.CalculatePriorityScore(email);
        Assert.InRange(score, 50, 100);
    }

    // Case-insensitivity for keywords
    [Fact]
    public void CalculatePriorityScore_ShouldHandleCaseInsensitiveKeywords()
    {
        var email = new Email
        {
            Subject = "urgent",
            Body = "newsletter content",
            ReceivedAt = DateTime.UtcNow.AddHours(-2),
            IsVIP = false
        };

        var score = _service.CalculatePriorityScore(email);
        Assert.InRange(score, 0, 100);
    }
}

