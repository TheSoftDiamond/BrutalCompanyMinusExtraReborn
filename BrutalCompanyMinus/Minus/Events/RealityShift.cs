using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Unity.Netcode;
using UnityEngine;

namespace BrutalCompanyMinus.Minus.Events
{
    internal class RealityShift : MEvent
    {
        public override string Name() => nameof(RealityShift);

        public static RealityShift Instance;

        public override void Initalize()
        {
            Instance = this;

            Weight = 3;
            Descriptions = new List<string>() { "Reality is not what it seems", "The scrap might turn into a landmine", "I hope you are ready to cry", "You might be lucky" };
            ColorHex = "#FF0000";
            Type = EventType.Bad;

            Category = EventCategories.Scrap | EventCategories.Gimmick | EventCategories.Vanilla;
        }

        public override void Execute() => Net.Instance.SetEventActiveServerRPC(Name(), true);

        public override void OnShipLeave() => Active = false;

        public override void OnGameStart() => Active = false;
    }
}
