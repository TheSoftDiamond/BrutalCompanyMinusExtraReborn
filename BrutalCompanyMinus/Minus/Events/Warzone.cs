using BrutalCompanyMinus;
using BrutalCompanyMinus.Minus.MonoBehaviours;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Unity.Netcode;
using UnityEngine;

namespace BrutalCompanyMinus.Minus.Events
{
    internal class Warzone : MEvent
    {

        public override string Name() => nameof(Warzone);

        public static Warzone Instance;

        public override void Initalize()
        {
            Instance = this;

            Weight = 1;
            Descriptions = new List<string>() { "Landmines? Turrets? all of it", "DDay is here", "Enjoy getting bombarded" };
            ColorHex = "#800000";
            Type = EventType.VeryBad;
            Category = EventCategories.Gimmick | EventCategories.Hazard | EventCategories.Vanilla;

            EventsToRemove = new List<string>() { nameof(LeaflessBrownTrees), nameof(LeaflessTrees) };
            EventsToSpawnWith = new List<string>() { nameof(Turrets), nameof(Landmines), nameof(OutsideTurrets), nameof(OutsideLandmines), nameof(Trees) };
        }

        public override bool AddEventIfOnly() => RoundManager.Instance.currentLevel.spawnableMapObjects.ToList().Exists(x => x.prefabToSpawn.name == Assets.ObjectNameList[Assets.ObjectName.Turret]) || RoundManager.Instance.currentLevel.spawnableMapObjects.ToList().Exists(x => x.prefabToSpawn.name == Assets.ObjectNameList[Assets.ObjectName.Landmine]);

        public override void Execute() => Net.Instance.SetEventActiveServerRPC(Name(), true);

        public override void OnShipLeave()
        {
            Active = false;
            DDay.DestroyInstance();
        }

        public override void OnGameStart() => Active = false;
    }
}
