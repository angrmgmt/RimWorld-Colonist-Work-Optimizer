using System;
using System.Collections.Generic;
using System.Linq;

namespace ColonistWorkOptimizer {
    internal sealed class WorkerSnapshot {
        public string Id;
        public readonly List<WorkSnapshot> Work = new List<WorkSnapshot>();
        public readonly List<SkillSnapshot> Skills = new List<SkillSnapshot>();
    }

    internal sealed class WorkSnapshot {
        public string Id;
        public bool Capable;
        public bool HasSkills;
        public float Score;
        public float RoleScore;
        public int Priority;
    }

    internal sealed class SkillSnapshot {
        public string Id;
        public bool Capable;
        public float RoleScore;
    }

    internal sealed class Recommendation {
        public string WorkerId;
        public string WorkId;
        public int Original;
        public int Proposed;
        public string Reason;
    }

    internal sealed class RecommendationResult {
        public readonly List<Recommendation> Changes = new List<Recommendation>();
        public bool MissingMaintenance;
    }

    internal static class Recommendations {
        public static RecommendationResult Generate(IReadOnlyList<WorkerSnapshot> workers) {
            var result = new RecommendationResult();
            var workIds = workers.SelectMany(worker => worker.Work)
                .Where(work => work.HasSkills && work.Id != "Cleaning" && work.Id != "Hauling")
                .Select(work => work.Id).Distinct().OrderBy(id => id, StringComparer.Ordinal);

            foreach (var id in workIds) {
                var candidate = workers
                    .Select(worker => new { Worker = worker, Work = worker.Work.FirstOrDefault(work => work.Id == id) })
                    .Where(item => item.Work != null && item.Work.Capable)
                    .OrderByDescending(item => item.Work.Score)
                    .ThenBy(item => item.Worker.Id, StringComparer.Ordinal)
                    .FirstOrDefault();
                if (candidate != null && (candidate.Work.Priority == 0 || candidate.Work.Priority > 2))
                    Add(result, candidate.Worker, candidate.Work, 2, "CWO_Skill");
            }

            var cleaners = MaintenanceCandidates(workers, "Cleaning").ToList();
            var haulers = MaintenanceCandidates(workers, "Hauling").ToList();
            var pair = (from cleanerCandidate in cleaners
                        from haulerCandidate in haulers
                        where cleanerCandidate != haulerCandidate
                        select new { Cleaner = cleanerCandidate, Hauler = haulerCandidate })
                .OrderBy(item => Specialization(item.Cleaner) + Specialization(item.Hauler))
                .ThenBy(item => item.Cleaner.Id, StringComparer.Ordinal)
                .ThenBy(item => item.Hauler.Id, StringComparer.Ordinal)
                .FirstOrDefault();
            var cleaner = pair == null ? cleaners.FirstOrDefault() : pair.Cleaner;
            var hauler = pair == null ? haulers.FirstOrDefault() : pair.Hauler;
            result.MissingMaintenance = cleaner == null || hauler == null;
            if (cleaner != null)
                AddMaintenance(result, cleaner, "Cleaning", "CWO_Clean");
            if (hauler != null)
                AddMaintenance(result, hauler, "Hauling", "CWO_Haul");
            return result;
        }

        private static IEnumerable<WorkerSnapshot> MaintenanceCandidates(IReadOnlyList<WorkerSnapshot> workers, string workId) {
            return workers
                .Where(worker => worker.Work.Any(work => work.Id == workId && work.Capable))
                .OrderBy(Specialization)
                .ThenBy(worker => worker.Id, StringComparer.Ordinal);
        }

        private static float Specialization(WorkerSnapshot worker) {
            return worker.Work.Where(work => work.Capable && work.HasSkills)
                .Select(work => work.Score).DefaultIfEmpty(0f).Max();
        }

        private static void AddMaintenance(RecommendationResult result, WorkerSnapshot worker, string id, string reason) {
            var work = worker.Work.First(item => item.Id == id);
            if (work.Priority != 1)
                Add(result, worker, work, 1, reason);
        }

        private static void Add(RecommendationResult result, WorkerSnapshot worker, WorkSnapshot work, int priority, string reason) {
            result.Changes.Add(new Recommendation {
                WorkerId = worker.Id,
                WorkId = work.Id,
                Original = work.Priority,
                Proposed = priority,
                Reason = reason
            });
        }

        public static bool SnapshotsEqual(List<WorkerSnapshot> left, List<WorkerSnapshot> right) {
            if (left == null || left.Count != right.Count)
                return false;
            for (int i = 0; i < left.Count; i++) {
                if (left[i].Id != right[i].Id || left[i].Work.Count != right[i].Work.Count ||
                    left[i].Skills.Count != right[i].Skills.Count)
                    return false;
                for (int j = 0; j < left[i].Work.Count; j++) {
                    var a = left[i].Work[j];
                    var b = right[i].Work[j];
                    if (a.Id != b.Id || a.Capable != b.Capable || a.HasSkills != b.HasSkills ||
                        a.Score != b.Score || a.RoleScore != b.RoleScore || a.Priority != b.Priority)
                        return false;
                }
                for (int j = 0; j < left[i].Skills.Count; j++) {
                    var a = left[i].Skills[j];
                    var b = right[i].Skills[j];
                    if (a.Id != b.Id || a.Capable != b.Capable || a.RoleScore != b.RoleScore)
                        return false;
                }
            }
            return true;
        }
    }
}
