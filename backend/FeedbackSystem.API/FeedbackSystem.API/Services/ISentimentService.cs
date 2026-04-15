using FeedbackSystem.API.DTOs;

namespace FeedbackSystem.API.Services
{
    public interface ISentimentService
    {
        // Get sentiment statistics for all feedback
        Task<SentimentStatsDto> GetSentimentStatsAsync(DateTime? from = null, DateTime? to = null, string? departmentId = null, CancellationToken ct = default);

        // Get feedback with sentiment analysis
        Task<PagedResult<FeedbackWithSentimentDto>> GetFeedbackWithSentimentAsync(
            DateTime? from, DateTime? to, string? categoryId, string? departmentId, 
            string? sentimentFilter, int page, int pageSize, CancellationToken ct = default);

        // Analyze sentiment of a single text

        string AnalyzeSentiment(string text);
    }
}
