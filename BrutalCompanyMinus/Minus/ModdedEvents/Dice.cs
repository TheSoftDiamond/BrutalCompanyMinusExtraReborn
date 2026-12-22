using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Unity.Netcode;
using UnityEngine;

namespace BrutalCompanyMinus.Minus.Events
{
    internal class Dice : MEvent
    {
        public override string Name() => nameof(Dice);

        public static Dice Instance;

        public override void Initalize()
        {
            Instance = this;

            Weight = 2;
            Descriptions = new List<string>() { "Dice!!!!", "Did you know that 90% of gamblers quit just before they hit big?", "50/50", "Questionable luck" };
            ColorHex = "#008000";
            Type = EventType.Good;
            Aliases = new List<string>() { "Dices" };
            Category = EventCategories.Scrap | EventCategories.Modded;

            scrapTransmutationEvent = new ScrapTransmutationEvent(
                new Scale(0.5f, 0.008f, 0.5f, 0.9f),
                new SpawnableItemWithRarity(Assets.GetItem("Saint"), 4),
                new SpawnableItemWithRarity(Assets.GetItem("Chronos"), 10),
                new SpawnableItemWithRarity(Assets.GetItem("RustyItem"), 45),
                new SpawnableItemWithRarity(Assets.GetItem("GamblerItem"), 25),
                new SpawnableItemWithRarity(Assets.GetItem("SacrificerItem"), 16)
            );

            EventsToRemove = new List<string>() { nameof(SID), nameof(RealityShift) };

            ScaleList.Add(ScaleType.ScrapAmount, new Scale(1.0f, 0.005f, 1.0f, 1.5f));
        }

        public override bool AddEventIfOnly()
        {
            if (!Compatibility.emergencyDicePresent) return false;
            if (!Manager.transmuteScrap)
            {
                Manager.transmuteScrap = true;
                return true;
            }
            return false;
        }

        public override void Execute()
        {
            Manager.scrapAmountMultiplier *= Getf(ScaleType.ScrapAmount);
            scrapTransmutationEvent.Execute();
        }
    }
}
