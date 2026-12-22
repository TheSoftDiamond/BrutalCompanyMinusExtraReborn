using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Unity.Netcode;
using UnityEngine;

namespace BrutalCompanyMinus.Minus.Events
{
    internal class WelcomeToTheFactory : MEvent
    {
        public override string Name() => nameof(WelcomeToTheFactory);

        public static WelcomeToTheFactory Instance;

        public override void Initalize()
        {
            Instance = this;

            Weight = 3; //2
            Descriptions = new List<string>() { "Welcome To The Factory!", "Its all metallic??" };
            ColorHex = "#FF0000";
            Type = EventType.Bad;
            Aliases = new List<string>() { "Factory" };

            Category = EventCategories.Scrap | EventCategories.Vanilla;

            EventsToSpawnWith = new List<string>() { nameof(HeavyRain) };

            EventsToRemove = new List<string>() { nameof(SID), nameof(RealityShift) };

            scrapTransmutationEvent = new ScrapTransmutationEvent(
                new Scale(0.5f, 0.008f, 0.5f, 0.9f),
                new SpawnableItemWithRarity(Assets.GetItem(Assets.ItemName.BigBolt), 10),
                new SpawnableItemWithRarity(Assets.GetItem(Assets.ItemName.CashRegister), 10),
                new SpawnableItemWithRarity(Assets.GetItem(Assets.ItemName.MetalSheet), 10),
                new SpawnableItemWithRarity(Assets.GetItem(Assets.ItemName.TeaKettle), 10),
                new SpawnableItemWithRarity(Assets.GetItem(Assets.ItemName.CookieMoldPan), 10),
                new SpawnableItemWithRarity(Assets.GetItem(Assets.ItemName.StopSign), 10),
                new SpawnableItemWithRarity(Assets.GetItem(Assets.ItemName.EggBeater), 10),
                new SpawnableItemWithRarity(Assets.GetItem(Assets.ItemName.V_TypeEngine), 10),
                new SpawnableItemWithRarity(Assets.GetItem(Assets.ItemName.LargeAxle), 10),
                new SpawnableItemWithRarity(Assets.GetItem(Assets.ItemName.SteeringWheel), 10)
            );

            ScaleList.Add(ScaleType.ScrapAmount, new Scale(1.0f, 0.005f, 1.0f, 1.5f));
        }

        public override bool AddEventIfOnly()
        {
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
           // Manager.SetAtmosphere(Assets.AtmosphereName.Stormy, true);
        }
    }
}
