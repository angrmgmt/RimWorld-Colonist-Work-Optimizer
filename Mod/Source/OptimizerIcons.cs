using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace ColonistWorkOptimizer {
    internal static class OptimizerIcons {
        private const string Fallback = "UI/Icons/QuestionMark";
        private static readonly Dictionary<string, string> Paths = new Dictionary<string, string> {
            { "Construction", "UI/Commands/PlaceBlueprints" },
            { "Mining", "UI/Designators/Mine" },
            { "Smithing", "UI/Icons/ThingCategories/Manufactured" },
            { "Tailoring", "UI/Icons/ThingCategories/Textiles" },
            { "Crafting", "UI/Icons/ThingCategories/Manufactured" },
            { "Growing", "UI/Designators/ZoneCreate_Growing" },
            { "PlantCutting", "UI/Designators/CutPlants" },
            { "Handling", "UI/Designators/Tame" },
            { "Hunting", "UI/Designators/Hunt" },
            { "Cooking", "UI/Icons/ThingCategories/FoodMeals" },
            { "Doctor", "UI/Icons/ThingCategories/Medicine" },
            { "Research", "UI/Commands/Inspect" },
            { "Art", "UI/Commands/ChangeColor" },
            { "Managing", "UI/Commands/AssignOwner" },
            { "Warden", "UI/Icons/Prisoner" },
            { "VCEF_Fishing", "UI/Icons/ThingCategories/FoodRaw" },
            { "Fishing", "UI/Icons/ThingCategories/FoodRaw" },
            { "Hauling", "UI/Designators/Haul" },
            { "Cleaning", "UI/Designators/HomeAreaOn" },
            { "Firefighter", "UI/Icons/ColonistBar/Burning" },
            { "Patient", "UI/Commands/AsMedical" },
            { "PatientBedRest", "UI/Icons/ColonistBar/MedicalRest" },
            { "BasicWorker", "UI/Commands/Install" },
            { "Shooting", "UI/Commands/Attack" },
            { "Melee", "UI/Commands/AttackMelee" },
            { "Social", "UI/Commands/Trade" },
            { "Soldier", "UI/Commands/Draft" },
            { "Socialite", "UI/Commands/CallAid" },
            { "Animals", "UI/Designators/Tame" },
            { "Plants", "UI/Designators/ZoneCreate_Growing" },
            { "Medicine", "UI/Icons/ThingCategories/Medicine" },
            { "Intellectual", "UI/Commands/Inspect" },
            { "Artistic", "UI/Commands/ChangeColor" }
        };
        private static readonly Dictionary<string, string> RoleSources = new Dictionary<string, string> {
            { "Worker", "BasicWorker" },
            { "Builder", "Construction" },
            { "Miner", "Mining" },
            { "Crafter", "Crafting" },
            { "Farmer", "Growing" },
            { "Logger", "PlantCutting" },
            { "Tamer", "Handling" },
            { "Hunter", "Hunting" },
            { "Chef", "Cooking" },
            { "Doctor", "Doctor" },
            { "Researcher", "Research" },
            { "Artist", "Art" },
            { "Manager", "Managing" },
            { "Warden", "Warden" },
            { "Fisher", "Fishing" },
            { "Soldier", "Soldier" },
            { "Gunner", "Shooting" },
            { "Bruiser", "Melee" },
            { "Socialite", "Socialite" },
            { "Trader", "Social" }
        };
        private static readonly Dictionary<string, Texture2D> Cache = new Dictionary<string, Texture2D>();

        public static Texture2D ForRole(Archetype role) {
            string source;
            return For(RoleSources.TryGetValue(role.Name, out source) ? source : role.SourceId);
        }

        public static Texture2D For(string id, WorkTypeDef work = null) {
            string path;
            if (!Paths.TryGetValue(id, out path) && work != null && work.relevantSkills != null) {
                foreach (SkillDef skill in work.relevantSkills) {
                    if (Paths.TryGetValue(skill.defName, out path))
                        break;
                }
            }
            if (path == null)
                path = Fallback;
            Texture2D icon;
            if (!Cache.TryGetValue(path, out icon)) {
                icon = ContentFinder<Texture2D>.Get(path, false)
                    ?? ContentFinder<Texture2D>.Get(Fallback, true);
                Cache.Add(path, icon);
            }
            return icon;
        }
    }
}
