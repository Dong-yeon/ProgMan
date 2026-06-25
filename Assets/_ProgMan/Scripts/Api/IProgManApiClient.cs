using System.Threading.Tasks;
using ProgMan.Save;

namespace ProgMan.Api
{
    public interface IProgManApiClient
    {
        AuthSession Session { get; }

        Task<ApiResult<AuthSession>> LoginAsync(string deviceId, string platform);
        Task<ApiResult<AuthSession>> RefreshAsync(string refreshToken);
        Task<ApiResult<BootstrapResult>> BootstrapAsync();
        Task<ApiResult<SaveLoadResult>> LoadSaveAsync();
        Task<ApiResult<SaveWriteResult>> SaveAsync(
            int expectedRevision,
            ProgManSaveData save,
            string reason,
            string idempotencyKey = null);
        Task<ApiResult<BattleResultResponse>> SubmitBattleResultAsync(
            int expectedRevision,
            ProgManSaveData beforeSave,
            ProgManSaveData afterSave,
            BattleResultSummary summary,
            string idempotencyKey = null);
        Task<ApiResult<RewardClaimResult>> ClaimRewardAsync(
            int expectedRevision,
            ProgManSaveData save,
            string stageId,
            string idempotencyKey = null);
        Task<ApiResult<OfflineRewardPreviewResult>> PreviewOfflineRewardAsync(ProgManSaveData save);
        Task<ApiResult<OfflineRewardClaimResult>> ClaimOfflineRewardAsync(
            int expectedRevision,
            ProgManSaveData save,
            string idempotencyKey = null);
    }
}
