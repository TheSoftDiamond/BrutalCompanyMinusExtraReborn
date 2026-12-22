using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Unity.Netcode;
using UnityEngine;

namespace BrutalCompanyMinus.Minus.Events
{
    internal class OldBirds : MEvent
    {
        public override string Name() => nameof(OldBirds);

        public static OldBirds Instance;

        public override void Initalize()
        {
            Instance = this;

            Weight = 1;
            Descriptions = new List<string>() { "Who put that thing in there??", "Mentally deranged toddlers", "Does the lighnting kill them?" };
            ColorHex = "#800000";
            Type = EventType.VeryBad;
            Aliases = new List<string>() { "OldBird" };
            Category = EventCategories.Enemy | EventCategories.Vanilla;

            EventsToSpawnWith = new List<string>() { nameof(Landmines), nameof(OutsideLandmines) };

            monstersToSpawn = new List<MonsterEvent>() { new MonsterEvent(
                Assets.EnemyName.OldBird,
                new Scale(1.0f, 0.4f, 1.0f, 5.0f),
                new Scale(33.0f, 0.66f, 33.0f, 100.0f),
                new Scale(1.0f, 0.02f, 1.0f, 3.0f),
                new Scale(1.0f, 0.02f, 1.0f, 3.0f),
                new Scale(1.0f, 0.02f, 1.0f, 3.0f),
                new Scale(2.0f, 0.04f, 2.0f, 6.0f))
            };
        }

        public override void Execute()
        {
            if (Configuration.enforceEscapeModChecks.Value && !Compatibility.StarLancereNemyEscapePresent)
            {
                Instance.monstersToSpawn[0].minInside = new Scale(0f, 0f, 0f, 0f);
                Instance.monstersToSpawn[0].maxInside = new Scale(0f, 0f, 0f, 0f);
                Instance.monstersToSpawn[0].insideSpawnRarity = new Scale(0f, 0f, 0f, 0f);
            }

            ExecuteAllMonsterEvents();
        }
    }
}