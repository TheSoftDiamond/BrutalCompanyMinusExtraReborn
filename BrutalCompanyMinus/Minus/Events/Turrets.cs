using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HarmonyLib;
using Unity.Netcode;
using UnityEngine;

namespace BrutalCompanyMinus.Minus.Events
{
    internal class Turrets : MEvent
    {
        public override string Name() => nameof(Turrets);

        public static Turrets Instance;

        public override void Initalize()
        {
            Instance = this;

            Weight = 3;
            Descriptions = new List<string>() { "Turrets!!", "Home defense systems", "Panic and scream", "+Turrets" };
            ColorHex = "#FF0000";
            Type = EventType.Bad;
            Aliases = new List<string>() { "Turret" };
            Category = EventCategories.Hazard | EventCategories.Gimmick | EventCategories.Vanilla;

            ScaleList.Add(ScaleType.MinAmount, new Scale(3.0f, 0.12f, 3.0f, 15.0f));
            ScaleList.Add(ScaleType.MaxAmount, new Scale(4.0f, 0.16f, 4.0f, 20.0f));
        }

        public override bool AddEventIfOnly() => RoundManager.Instance.currentLevel.spawnableMapObjects.ToList().Exists(x => x.prefabToSpawn.name == Assets.ObjectNameList[Assets.ObjectName.Turret]);

        public override void Execute()
        {
            var turret = new IndoorMapHazard()
            {
                hazardType = new IndoorMapHazardType()
                {
                    prefabToSpawn = Assets.GetObject(Assets.ObjectName.Turret),
                    spawnFacingAwayFromWall = true,
                    spawnFacingWall = false,
                    spawnWithBackToWall = false,
                    spawnWithBackFlushAgainstWall = false,
                    requireDistanceBetweenSpawns = false,
                    disallowSpawningNearEntrances = false
                },
                numberToSpawn = new AnimationCurve(new Keyframe(0f, Get(ScaleType.MinAmount)), new Keyframe(1f, Get(ScaleType.MaxAmount)))
            };

            EventManager.hazards.Add(turret);

            RoundManager.Instance.currentLevel.indoorMapHazards = RoundManager.Instance.currentLevel.indoorMapHazards.AddToArray(turret);
        }
    }
}
