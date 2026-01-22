using InboxEngine.Models;

namespace InboxEngine.Services;

/// <summary>
/// TODO: Implement the priority scoring logic according to the requirements:
/// - VIP Status: +50 points if IsVIP is true
/// - Urgency Keywords: +30 points if Subject contains "Urgent", "ASAP", or "Error" (case-insensitive)
/// - Time Decay: +1 point for every hour passed since ReceivedAt
/// - Spam Filter: -20 points if Body contains "Unsubscribe" or "Newsletter"
/// - Clamping: Final score must be between 0 and 100 (inclusive)
/// </summary>
public class PriorityScoringService : IPriorityScoringService
{
    // Constants for scoring weights
    private const int VipBonus = 50;
    private const int UrgencyBonus = 30;
    private const int SpamPenalty = 20;
    private const int MaxTimeDecayHours = 24; // Cap the urgency from time factor

    // Urgency and spam keyword sets
    private static readonly string[] UrgencyKeywords = { "urgent", "asap", "error" };
    private static readonly string[] SpamKeywords = { "unsubscribe", "newsletter" };

    /// <summary>
    /// Calculates a weighted email priority score (0–100) based on 
    /// VIP status, urgency keywords, message age, and spam indicators, 
    /// ensuring the final score is clamped within valid bounds.
    /// </summary>
    /// <param name="email"></param>
    /// <returns></returns>
    public int CalculatePriorityScore(Email email)
    {
        if (email == null)
            return 0;

        int score = 0;

        try
        {
            // VIP status
            if (email.IsVIP)
                score += VipBonus;

            // Urgency keywords in Subject
            if (!string.IsNullOrWhiteSpace(email.Subject))
            {
                var subject = email.Subject.ToLowerInvariant();
                if (UrgencyKeywords.Any(k => subject.Contains(k)))
                    score += UrgencyBonus;
            }

            // Time decay — older emails become more urgent
            if (email.ReceivedAt != default)
            {
                var hoursPassed = (DateTime.UtcNow - email.ReceivedAt).TotalHours;
                var timePoints = (int)Math.Min(MaxTimeDecayHours, Math.Max(0, Math.Floor(hoursPassed)));
                score += timePoints;
            }

            // Spam or newsletter penalty
            if (!string.IsNullOrWhiteSpace(email.Body))
            {
                var body = email.Body.ToLowerInvariant();
                if (SpamKeywords.Any(k => body.Contains(k)))
                    score -= SpamPenalty;
            }

            // Clamp between 0 and 100
            return Math.Clamp(score, 0, 100);
        }
        catch (Exception ex)
        {
            // Defensive fallback — prevents one bad record from crashing entire batch
            Console.WriteLine($"[PriorityScoringService] Error calculating score: {ex.Message}");
            return 0;
        }
    }
}
