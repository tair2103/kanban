using System;
using Xunit;
using IntroSE.Kanban.Backend.ServiceLayer;

namespace BackendTests.Utilities
{
    /// <summary>
    /// Static helper methods for responses and test data generation.
    /// </summary>
    public static class Utilities
    {
        // Response helpers
        public static bool IsSuccess(string json) =>
            string.IsNullOrEmpty(Response.FromJson(json).ErrorMessage);

        public static void AssertSuccess(string json)
        {
            var resp = Response.FromJson(json);
            Assert.True(string.IsNullOrEmpty(resp.ErrorMessage), $"Expected success, got error: {resp.ErrorMessage}");
        }

        public static void AssertError(string json)
        {
            var resp = Response.FromJson(json);
            Assert.False(string.IsNullOrEmpty(resp.ErrorMessage), "Expected error but got success");
        }

        // Test data generator
        private static int _userCounter;
        private static int _boardCounter;
        private static int _taskCounter;

        public static string NewEmail(string? prefix = null)
            => $"{prefix ?? "user"}{++_userCounter}@test.com".ToLowerInvariant();

        public static string StrongPassword()
            => $"Passw0rd{_userCounter}";

        public static string NewBoardName(string? prefix = null)
            => $"{prefix ?? "Board"}{++_boardCounter}";

        public static string NextTitle(string? prefix = null)
            => $"{prefix ?? "Task"}-{++_taskCounter}";

        public static string NextDescription(string? prefix = null)
            => $"{prefix ?? "Desc"} #{_taskCounter}";

        public static DateTime FutureDue(int days = 7) => DateTime.UtcNow.AddDays(days);
    }
}
