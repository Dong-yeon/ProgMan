namespace ProgMan.Api
{
    public enum ApiErrorCategory
    {
        None,
        Network,
        Auth,
        Conflict,
        Duplicate,
        Server,
        Validation,
        Unknown
    }

    public sealed class ApiErrorDisplayModel
    {
        public ApiErrorCategory Category { get; set; }
        public string Title { get; set; }
        public string Message { get; set; }
        public string ActionLabel { get; set; }
        public bool Retryable { get; set; }
        public bool BlocksRewardClaim { get; set; }
    }

    public static class ApiErrorClassifier
    {
        public static ApiErrorDisplayModel ToDisplayModel(ApiError error)
        {
            string code = error != null && !string.IsNullOrEmpty(error.Code)
                ? error.Code
                : "unknown";
            string message = error != null && !string.IsNullOrEmpty(error.Message)
                ? error.Message
                : "Unexpected API error.";

            if (IsNetworkError(code))
            {
                return Create(
                    ApiErrorCategory.Network,
                    "Network issue",
                    "The request could not reach the server. It will be retried when the connection recovers.",
                    "Retry",
                    true,
                    false);
            }

            if (code == "save_conflict" || code == "revision_conflict")
            {
                return Create(
                    ApiErrorCategory.Conflict,
                    "Save conflict",
                    "This device has an older save revision. Reload the server save before claiming rewards.",
                    "Reload",
                    false,
                    true);
            }

            if (code == "duplicate_reward_claim" ||
                code == "duplicate_offline_reward_claim" ||
                code == "duplicate_battle_result" ||
                code == "pending_reward_claim" ||
                code == "pending_offline_reward_claim")
            {
                return Create(
                    ApiErrorCategory.Duplicate,
                    "Reward already pending",
                    "This reward claim is already being processed.",
                    "OK",
                    false,
                    true);
            }

            if (code == "auth_required" || code == "not_logged_in" || code == "token_expired")
            {
                return Create(
                    ApiErrorCategory.Auth,
                    "Login required",
                    "The session is no longer valid. Log in again before saving.",
                    "Login",
                    false,
                    true);
            }

            if (code == "invalid_save" || code == "validation_failed")
            {
                return Create(
                    ApiErrorCategory.Validation,
                    "Invalid save",
                    message,
                    "OK",
                    false,
                    true);
            }

            if (code == "server_unavailable" || code == "server_error" || code == "rate_limited")
            {
                return Create(
                    ApiErrorCategory.Server,
                    "Server busy",
                    "The server could not process the request right now. It will be retried.",
                    "Retry",
                    true,
                    false);
            }

            return Create(
                ApiErrorCategory.Unknown,
                "Sync issue",
                message,
                "OK",
                false,
                false);
        }

        public static bool IsRetryable(ApiError error)
        {
            return ToDisplayModel(error).Retryable;
        }

        private static bool IsNetworkError(string code)
        {
            return code == "network_unreachable" ||
                code == "request_timeout" ||
                code == "http_error" ||
                code == "empty_response" ||
                code == "parse_error";
        }

        private static ApiErrorDisplayModel Create(
            ApiErrorCategory category,
            string title,
            string message,
            string actionLabel,
            bool retryable,
            bool blocksRewardClaim)
        {
            return new ApiErrorDisplayModel
            {
                Category = category,
                Title = title,
                Message = message,
                ActionLabel = actionLabel,
                Retryable = retryable,
                BlocksRewardClaim = blocksRewardClaim
            };
        }
    }
}
