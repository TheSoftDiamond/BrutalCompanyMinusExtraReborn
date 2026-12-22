using BrutalCompanyMinus.Minus.Handlers.Modded;
using System.Collections.Generic;

namespace BrutalCompanyMinus.Minus.Events
{
    internal class HotBarMania : MEvent
    {
        public override string Name() => nameof(HotBarMania);

        public static HotBarMania Instance;

        public override void Initalize()
        {
            Instance = this;

            Weight = 2;
            Descriptions = new List<string>() { "You should be able to leave earlier than expected", "Imagine less trips", "I can work with this!" };
            ColorHex = "#008000";
            Type = EventType.Good;
            EventsToRemove = new List<string>() { nameof(HotBarHassle) };
            Category = EventCategories.Modded | EventCategories.Gimmick;
        }

        public override bool AddEventIfOnly() => Compatibility.HotBarPlusPresent;

        public override void Execute()
        {
            if (Compatibility.HotBarPlusPresent)
            {
                Net.Instance.ResizeHotbarRandomlyServerRpc();
            }
        }

        public override void OnShipLeave()
        {
            if (Compatibility.HotBarPlusPresent)
            {
                Net.Instance.ResetHotbarServerRpc();
            }
        }
    }
}