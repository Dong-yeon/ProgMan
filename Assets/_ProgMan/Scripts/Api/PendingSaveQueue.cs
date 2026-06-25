using System;
using System.Collections.Generic;
using ProgMan.Save;

namespace ProgMan.Api
{
    public static class PendingSaveOperationTypes
    {
        public const string Save = "save";
        public const string BattleResult = "battle_result";
        public const string RewardClaim = "reward_claim";
        public const string OfflineRewardClaim = "offline_reward_claim";
    }

    [Serializable]
    public sealed class PendingSaveOperation
    {
        public string operationId;
        public string operationType;
        public string idempotencyKey;
        public int expectedRevision;
        public int clientRevision;
        public long enqueuedAtMs;
        public long lastAttemptAtMs;
        public int attemptCount;
        public string reason;
        public string stageId;
        public ProgManSaveDto save;
        public ProgManSaveDto beforeSave;
        public ProgManSaveDto afterSave;
        public BattleResultSummaryDto battleSummary;
    }

    [Serializable]
    public sealed class PendingSaveQueueSnapshot
    {
        public int version = 1;
        public int clientRevision;
        public List<PendingSaveOperation> operations = new List<PendingSaveOperation>();
    }

    public interface IPendingSaveQueueStore
    {
        PendingSaveQueueSnapshot Load();
        void Save(PendingSaveQueueSnapshot snapshot);
        void Clear();
    }

    public sealed class InMemoryPendingSaveQueueStore : IPendingSaveQueueStore
    {
        private PendingSaveQueueSnapshot snapshot = new PendingSaveQueueSnapshot();

        public PendingSaveQueueSnapshot Load()
        {
            return PendingSaveQueue.CloneSnapshot(snapshot);
        }

        public void Save(PendingSaveQueueSnapshot nextSnapshot)
        {
            snapshot = PendingSaveQueue.CloneSnapshot(nextSnapshot);
        }

        public void Clear()
        {
            snapshot = new PendingSaveQueueSnapshot();
        }
    }

    public sealed class PendingSaveQueue
    {
        public const int SnapshotVersion = 1;

        private readonly IPendingSaveQueueStore store;
        private readonly List<PendingSaveOperation> operations;

        public int ClientRevision { get; private set; }
        public int Count { get { return operations.Count; } }
        public IReadOnlyList<PendingSaveOperation> Operations { get { return operations.AsReadOnly(); } }

        public PendingSaveQueue(IPendingSaveQueueStore store = null)
        {
            this.store = store ?? new InMemoryPendingSaveQueueStore();
            PendingSaveQueueSnapshot snapshot = this.store.Load() ?? new PendingSaveQueueSnapshot();
            ClientRevision = Math.Max(0, snapshot.clientRevision);
            operations = snapshot.operations != null
                ? CloneOperations(snapshot.operations)
                : new List<PendingSaveOperation>();
        }

        public int ReserveClientRevision()
        {
            ClientRevision += 1;
            Persist();
            return ClientRevision;
        }

        public void SyncClientRevisionFloor(int revision)
        {
            if (revision > ClientRevision)
            {
                ClientRevision = revision;
                Persist();
            }
        }

        public PendingSaveOperation EnqueueOrReplaceSave(
            int expectedRevision,
            int clientRevision,
            ProgManSaveData save,
            string reason,
            long nowMs)
        {
            operations.RemoveAll(operation => operation.operationType == PendingSaveOperationTypes.Save);
            PendingSaveOperation operation = CreateBase(
                PendingSaveOperationTypes.Save,
                expectedRevision,
                clientRevision,
                nowMs);
            operation.save = ApiWireMapper.ToDto(save);
            operation.reason = string.IsNullOrEmpty(reason) ? "manual_save" : reason;
            operations.Add(operation);
            Persist();
            return CloneOperation(operation);
        }

        public PendingSaveOperation EnqueueBattleResult(
            int expectedRevision,
            int clientRevision,
            ProgManSaveData beforeSave,
            ProgManSaveData afterSave,
            BattleResultSummary summary,
            long nowMs)
        {
            string key = CreateBattleSemanticKey(summary);
            PendingSaveOperation existing = FindBattleResult(key);
            if (existing != null)
            {
                return CloneOperation(existing);
            }

            PendingSaveOperation operation = CreateBase(
                PendingSaveOperationTypes.BattleResult,
                expectedRevision,
                clientRevision,
                nowMs);
            operation.reason = key;
            operation.beforeSave = ApiWireMapper.ToDto(beforeSave);
            operation.afterSave = ApiWireMapper.ToDto(afterSave);
            operation.battleSummary = ApiWireMapper.ToDto(summary);
            operations.Add(operation);
            Persist();
            return CloneOperation(operation);
        }

        public PendingSaveOperation EnqueueRewardClaim(
            int expectedRevision,
            int clientRevision,
            ProgManSaveData save,
            string stageId,
            long nowMs)
        {
            PendingSaveOperation existing = FindRewardClaim(stageId);
            if (existing != null)
            {
                return CloneOperation(existing);
            }

            PendingSaveOperation operation = CreateBase(
                PendingSaveOperationTypes.RewardClaim,
                expectedRevision,
                clientRevision,
                nowMs);
            operation.save = ApiWireMapper.ToDto(save);
            operation.stageId = stageId;
            operations.Add(operation);
            Persist();
            return CloneOperation(operation);
        }

        public PendingSaveOperation EnqueueOfflineRewardClaim(
            int expectedRevision,
            int clientRevision,
            ProgManSaveData save,
            long nowMs)
        {
            PendingSaveOperation existing = FindOfflineRewardClaim();
            if (existing != null)
            {
                return CloneOperation(existing);
            }

            PendingSaveOperation operation = CreateBase(
                PendingSaveOperationTypes.OfflineRewardClaim,
                expectedRevision,
                clientRevision,
                nowMs);
            operation.save = ApiWireMapper.ToDto(save);
            operations.Add(operation);
            Persist();
            return CloneOperation(operation);
        }

        public bool HasPendingRewardClaim(string stageId)
        {
            return FindRewardClaim(stageId) != null;
        }

        public bool HasPendingOfflineRewardClaim()
        {
            return FindOfflineRewardClaim() != null;
        }

        public bool HasPendingGrantOperation()
        {
            foreach (PendingSaveOperation operation in operations)
            {
                if (operation.operationType == PendingSaveOperationTypes.BattleResult ||
                    operation.operationType == PendingSaveOperationTypes.RewardClaim ||
                    operation.operationType == PendingSaveOperationTypes.OfflineRewardClaim)
                {
                    return true;
                }
            }

            return false;
        }

        public PendingSaveOperation Peek()
        {
            return operations.Count == 0 ? null : CloneOperation(operations[0]);
        }

        public void MarkAttempt(string operationId, long nowMs)
        {
            PendingSaveOperation operation = FindById(operationId);
            if (operation == null)
            {
                return;
            }

            operation.attemptCount += 1;
            operation.lastAttemptAtMs = nowMs;
            Persist();
        }

        public void Remove(string operationId)
        {
            operations.RemoveAll(operation => operation.operationId == operationId);
            Persist();
        }

        public void Clear()
        {
            operations.Clear();
            ClientRevision = 0;
            store.Clear();
        }

        public PendingSaveQueueSnapshot ExportSnapshot()
        {
            return new PendingSaveQueueSnapshot
            {
                version = SnapshotVersion,
                clientRevision = ClientRevision,
                operations = CloneOperations(operations)
            };
        }

        public static PendingSaveQueueSnapshot CloneSnapshot(PendingSaveQueueSnapshot snapshot)
        {
            if (snapshot == null)
            {
                return new PendingSaveQueueSnapshot();
            }

            return new PendingSaveQueueSnapshot
            {
                version = snapshot.version <= 0 ? SnapshotVersion : snapshot.version,
                clientRevision = Math.Max(0, snapshot.clientRevision),
                operations = snapshot.operations == null
                    ? new List<PendingSaveOperation>()
                    : CloneOperations(snapshot.operations)
            };
        }

        public static PendingSaveOperation CloneOperation(PendingSaveOperation operation)
        {
            if (operation == null)
            {
                return null;
            }

            return new PendingSaveOperation
            {
                operationId = operation.operationId,
                operationType = operation.operationType,
                idempotencyKey = operation.idempotencyKey,
                expectedRevision = operation.expectedRevision,
                clientRevision = operation.clientRevision,
                enqueuedAtMs = operation.enqueuedAtMs,
                lastAttemptAtMs = operation.lastAttemptAtMs,
                attemptCount = operation.attemptCount,
                reason = operation.reason,
                stageId = operation.stageId,
                save = CloneSaveDto(operation.save),
                beforeSave = CloneSaveDto(operation.beforeSave),
                afterSave = CloneSaveDto(operation.afterSave),
                battleSummary = ApiWireMapper.ToDto(ApiWireMapper.ToDomain(operation.battleSummary))
            };
        }

        private void Persist()
        {
            store.Save(ExportSnapshot());
        }

        private PendingSaveOperation FindById(string operationId)
        {
            if (string.IsNullOrEmpty(operationId))
            {
                return null;
            }

            return operations.Find(operation => operation.operationId == operationId);
        }

        private PendingSaveOperation FindRewardClaim(string stageId)
        {
            return operations.Find(operation =>
                operation.operationType == PendingSaveOperationTypes.RewardClaim &&
                operation.stageId == stageId);
        }

        private PendingSaveOperation FindOfflineRewardClaim()
        {
            return operations.Find(operation =>
                operation.operationType == PendingSaveOperationTypes.OfflineRewardClaim);
        }

        private PendingSaveOperation FindBattleResult(string semanticKey)
        {
            return operations.Find(operation =>
                operation.operationType == PendingSaveOperationTypes.BattleResult &&
                operation.reason == semanticKey);
        }

        private static PendingSaveOperation CreateBase(
            string operationType,
            int expectedRevision,
            int clientRevision,
            long nowMs)
        {
            return new PendingSaveOperation
            {
                operationId = Guid.NewGuid().ToString("N"),
                operationType = operationType,
                idempotencyKey = Guid.NewGuid().ToString("N"),
                expectedRevision = Math.Max(0, expectedRevision),
                clientRevision = Math.Max(0, clientRevision),
                enqueuedAtMs = nowMs,
                lastAttemptAtMs = 0L,
                attemptCount = 0
            };
        }

        private static string CreateBattleSemanticKey(BattleResultSummary summary)
        {
            if (summary == null)
            {
                return "battle:unknown";
            }

            return "battle:" + summary.Mode + ":" + summary.StartWave + ":" + summary.EndWave + ":" + summary.DurationMs;
        }

        private static List<PendingSaveOperation> CloneOperations(List<PendingSaveOperation> source)
        {
            List<PendingSaveOperation> clone = new List<PendingSaveOperation>();
            foreach (PendingSaveOperation operation in source)
            {
                clone.Add(CloneOperation(operation));
            }

            return clone;
        }

        private static ProgManSaveDto CloneSaveDto(ProgManSaveDto dto)
        {
            return ApiWireMapper.ToDto(ApiWireMapper.ToDomain(dto));
        }
    }
}
