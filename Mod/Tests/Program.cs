using System;
using System.Collections.Generic;
using System.Linq;
using ColonistWorkOptimizer;

internal static class Program {
    private static WorkerSnapshot Worker(string id, float score, bool clean = true, bool haul = true) {
        var worker = new WorkerSnapshot { Id = id };
        worker.Work.Add(new WorkSnapshot { Id = "Construction", Capable = true, HasSkills = true, Score = score, Priority = 4 });
        worker.Work.Add(new WorkSnapshot { Id = "Cleaning", Capable = clean, Priority = 3 });
        worker.Work.Add(new WorkSnapshot { Id = "Hauling", Capable = haul, Priority = 3 });
        return worker;
    }

    private static Recommendation Change(RecommendationResult result, string workId) {
        return result.Changes.Single(change => change.WorkId == workId);
    }

    private static void SetRoleScore(WorkerSnapshot worker, string workId, float score) {
        worker.Work.Single(work => work.Id == workId).RoleScore = score;
    }

    private static void Check(bool condition, string message) {
        if (!condition)
            throw new InvalidOperationException(message);
    }

    private static void Main() {
        var skilled = Worker("skilled", 18f);
        var helper = Worker("helper", 2f);
        var other = Worker("other", 5f);
        var result = Recommendations.Generate(new[] { skilled, helper, other });
        Check(Change(result, "Construction").WorkerId == "skilled", "Best worker should get skilled work.");
        Check(Change(result, "Cleaning").WorkerId == "helper", "Less specialized workers should do maintenance.");
        Check(Change(result, "Hauling").WorkerId == "other", "Maintenance should use separate workers when possible.");
        Check(Change(result, "Cleaning").Proposed == 1 && Change(result, "Hauling").Proposed == 1,
            "Maintenance should be recommended at high priority.");

        var dual = Worker("dual", 1f);
        var cleanOnly = Worker("clean-only", 5f, haul: false);
        result = Recommendations.Generate(new[] { dual, cleanOnly });
        Check(Change(result, "Cleaning").WorkerId == "clean-only" && Change(result, "Hauling").WorkerId == "dual",
            "Use a distinct cleaner when the least specialized worker is the only capable hauler.");

        var one = Worker("one", 4f);
        result = Recommendations.Generate(new[] { one });
        Check(Change(result, "Cleaning").WorkerId == "one" && Change(result, "Hauling").WorkerId == "one",
            "One capable colonist may cover both jobs.");

        result = Recommendations.Generate(new[] { Worker("incapable", 4f, clean: false, haul: false) });
        Check(result.MissingMaintenance && !result.Changes.Any(change => change.WorkId == "Cleaning" || change.WorkId == "Hauling"),
            "Report missing coverage without assigning incapable colonists.");

        one.Work.Single(work => work.Id == "Construction").Priority = 1;
        result = Recommendations.Generate(new[] { one });
        Check(!result.Changes.Any(change => change.WorkId == "Construction"),
            "Do not lower an existing higher priority.");

        var unavailable = Worker("unavailable", 20f);
        unavailable.Work.Single(work => work.Id == "Construction").Capable = false;
        var available = Worker("available", 6f);
        available.Work.Add(new WorkSnapshot { Id = "VCEF_Fishing", Capable = true, HasSkills = true, Score = 8f, Priority = 0 });
        available.Work.Add(new WorkSnapshot { Id = "Managing", Capable = true, HasSkills = true, Score = 7f, Priority = 0 });
        available.Work.Add(new WorkSnapshot { Id = "UnknownUnskilledWork", Capable = true, Priority = 0 });
        result = Recommendations.Generate(new[] { unavailable, available });
        Check(Change(result, "Construction").WorkerId == "available", "Skip incapable skilled workers.");
        Check(Change(result, "VCEF_Fishing").WorkerId == "available" && Change(result, "Managing").WorkerId == "available",
            "Recognize loaded modded work types without hard-coded mappings.");
        Check(!result.Changes.Any(change => change.WorkId == "UnknownUnskilledWork"),
            "Do not invent scores for unskilled modded work.");

        var oldSnapshot = new List<WorkerSnapshot> { Worker("pawn", 5f) };
        var newSnapshot = new List<WorkerSnapshot> { Worker("pawn", 5f) };
        Check(Recommendations.SnapshotsEqual(oldSnapshot, newSnapshot), "An unchanged preview should remain valid.");
        newSnapshot[0].Work[0].Priority = 1;
        Check(!Recommendations.SnapshotsEqual(oldSnapshot, newSnapshot), "Priority edits must invalidate the preview.");
        newSnapshot[0].Work[0].Priority = 4;
        newSnapshot[0].Work[0].Score = 6f;
        Check(!Recommendations.SnapshotsEqual(oldSnapshot, newSnapshot), "Skill changes must invalidate the preview.");
        newSnapshot[0].Work[0].Score = 5f;
        newSnapshot[0].Work[0].Capable = false;
        Check(!Recommendations.SnapshotsEqual(oldSnapshot, newSnapshot), "Capability changes must invalidate the preview.");

        var expert = Worker("expert", 18f);
        var trainee = Worker("trainee", 12f);
        var beginner = Worker("beginner", 9f);
        Check(Archetypes.PassionMultiplier(0) == 0.35f && Archetypes.PassionMultiplier(1) == 1f &&
            Archetypes.PassionMultiplier(2) == 1.5f,
            "Archetypes should use the original passion multipliers.");
        SetRoleScore(expert, "Construction", 18f);
        SetRoleScore(trainee, "Construction", 12f);
        SetRoleScore(beginner, "Construction", 9.9f);
        expert.Skills.Add(new SkillSnapshot { Id = "Shooting", Capable = true, RoleScore = 16f });
        trainee.Skills.Add(new SkillSnapshot { Id = "Shooting", Capable = true, RoleScore = 12f });
        beginner.Skills.Add(new SkillSnapshot { Id = "Melee", Capable = false, RoleScore = 18f });
        var colony = new[] { expert, trainee, beginner };
        var expertRoles = Archetypes.ForWorker(expert, colony);
        var traineeRoles = Archetypes.ForWorker(trainee, colony);
        Check(expertRoles.Any(role => role.Name == "Builder") && expertRoles.Any(role => role.Name == "Gunner"),
            "A colonist can qualify for both work and combat specialist archetypes.");
        Check(traineeRoles.Any(role => role.Name == "Worker") && traineeRoles.Any(role => role.Name == "Soldier"),
            "Qualified colonists below the specialist threshold retain general archetypes.");
        Check(Archetypes.ForWorker(beginner, colony).Count == 0,
            "Unqualified or incapable colonists must not receive archetypes.");

        SetRoleScore(trainee, "Construction", 16f);
        Check(Archetypes.ForWorker(trainee, colony).Any(role => role.Name == "Builder"),
            "A work score within two points of the colony best earns the specialist archetype.");
        trainee.Skills[0].RoleScore = 14.4f;
        Check(Archetypes.ForWorker(trainee, colony).Any(role => role.Name == "Gunner"),
            "A combat score at 90 percent of the colony best earns the specialist archetype.");

        trainee.Work.Add(new WorkSnapshot { Id = "VCEF_Fishing", Capable = true, HasSkills = true, RoleScore = 11f });
        trainee.Work.Add(new WorkSnapshot { Id = "Managing", Capable = true, HasSkills = true, RoleScore = 11f });
        traineeRoles = Archetypes.ForWorker(trainee, colony);
        Check(traineeRoles.Any(role => role.Name == "Fisher") && traineeRoles.Any(role => role.Name == "Manager"),
            "Loaded fishing and management work can grant their archetypes.");
        trainee.Work.RemoveAll(work => work.Id == "VCEF_Fishing" || work.Id == "Managing");
        traineeRoles = Archetypes.ForWorker(trainee, colony);
        Check(!traineeRoles.Any(role => role.Name == "Fisher" || role.Name == "Manager"),
            "Absent mod work must not grant mod-specific archetypes.");

        oldSnapshot[0].Skills.Add(new SkillSnapshot { Id = "Melee", Capable = true, RoleScore = 10f });
        newSnapshot = new List<WorkerSnapshot> { Worker("pawn", 5f) };
        newSnapshot[0].Skills.Add(new SkillSnapshot { Id = "Melee", Capable = true, RoleScore = 11f });
        Check(!Recommendations.SnapshotsEqual(oldSnapshot, newSnapshot),
            "Changes to archetype-only combat skills must invalidate the preview.");
        Console.WriteLine("All recommendation tests passed.");
    }
}
