using System;
using System.Collections.Generic;
using System.Linq;

namespace ColonistWorkOptimizer {
    internal sealed class Archetype {
        public string Name;
        public string SourceId;
        public float Score;
        public bool Specialist;
        public bool SkillBased;
    }

    internal static class Archetypes {
        public static float PassionMultiplier(int passion) {
            return passion > 1 ? 1.5f : passion > 0 ? 1f : 0.35f;
        }

        private sealed class WorkRole {
            public string WorkId;
            public string Basic;
            public string Specialist;
        }

        private static readonly WorkRole[] WorkRoles = {
            new WorkRole { WorkId = "Construction", Basic = "Worker", Specialist = "Builder" },
            new WorkRole { WorkId = "Mining", Basic = "Worker", Specialist = "Miner" },
            new WorkRole { WorkId = "Smithing", Basic = "Worker", Specialist = "Crafter" },
            new WorkRole { WorkId = "Tailoring", Basic = "Worker", Specialist = "Crafter" },
            new WorkRole { WorkId = "Crafting", Basic = "Worker", Specialist = "Crafter" },
            new WorkRole { WorkId = "Growing", Basic = "Worker", Specialist = "Farmer" },
            new WorkRole { WorkId = "PlantCutting", Basic = "Worker", Specialist = "Logger" },
            new WorkRole { WorkId = "Handling", Basic = "Worker", Specialist = "Tamer" },
            new WorkRole { WorkId = "Hunting", Basic = "Worker", Specialist = "Hunter" },
            new WorkRole { WorkId = "Cooking", Basic = "Worker", Specialist = "Chef" },
            new WorkRole { WorkId = "Doctor", Basic = "Doctor", Specialist = "Doctor" },
            new WorkRole { WorkId = "Research", Basic = "Researcher", Specialist = "Researcher" },
            new WorkRole { WorkId = "Art", Basic = "Artist", Specialist = "Artist" },
            new WorkRole { WorkId = "Managing", Specialist = "Manager" },
            new WorkRole { WorkId = "Warden", Specialist = "Warden" },
            new WorkRole { WorkId = "VCEF_Fishing", Specialist = "Fisher" },
            new WorkRole { WorkId = "Fishing", Specialist = "Fisher" }
        };

        public static List<Archetype> ForWorker(WorkerSnapshot worker, IReadOnlyList<WorkerSnapshot> colony) {
            var roles = new Dictionary<string, Archetype>(StringComparer.Ordinal);
            foreach (var definition in WorkRoles) {
                var work = worker.Work.FirstOrDefault(item => item.Id == definition.WorkId);
                if (work == null || !work.Capable || work.RoleScore < 10f)
                    continue;
                float best = colony.SelectMany(item => item.Work)
                    .Where(item => item.Id == work.Id && item.Capable)
                    .Select(item => item.RoleScore).DefaultIfEmpty(0f).Max();
                bool specialist = work.RoleScore >= best - 2f;
                var name = specialist ? definition.Specialist : definition.Basic;
                if (name != null)
                    Add(roles, name, work.Id, work.RoleScore, specialist, false);
            }

            AddSkillRole(roles, worker, colony, "Shooting", "Soldier", "Gunner");
            AddSkillRole(roles, worker, colony, "Melee", "Soldier", "Bruiser");
            AddSkillRole(roles, worker, colony, "Social", "Socialite", "Trader");
            return roles.Values.OrderByDescending(role => role.Score)
                .ThenBy(role => role.Name, StringComparer.Ordinal).ToList();
        }

        private static void AddSkillRole(Dictionary<string, Archetype> roles, WorkerSnapshot worker,
            IReadOnlyList<WorkerSnapshot> colony, string skillId, string basic, string specialistName) {
            var skill = worker.Skills.FirstOrDefault(item => item.Id == skillId);
            if (skill == null || !skill.Capable || skill.RoleScore < 10f)
                return;
            float best = colony.SelectMany(item => item.Skills)
                .Where(item => item.Id == skillId && item.Capable)
                .Select(item => item.RoleScore).DefaultIfEmpty(0f).Max();
            bool specialist = skill.RoleScore >= best * 0.9f;
            Add(roles, specialist ? specialistName : basic, skill.Id, skill.RoleScore, specialist, true);
        }

        private static void Add(Dictionary<string, Archetype> roles, string name, string sourceId,
            float score, bool specialist, bool skillBased) {
            Archetype current;
            if (!roles.TryGetValue(name, out current) || score > current.Score)
                roles[name] = new Archetype {
                    Name = name, SourceId = sourceId, Score = score,
                    Specialist = specialist, SkillBased = skillBased
                };
        }
    }
}
