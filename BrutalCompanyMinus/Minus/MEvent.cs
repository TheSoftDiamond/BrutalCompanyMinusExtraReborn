using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace BrutalCompanyMinus.Minus
{
    public class MEvent
    {
        /// <summary>
        /// This is the text displayed in the UI.
        /// </summary>
        public List<string> Descriptions = new List<string>() { "" };

        /// <summary>
        /// The color the event will be displayed in the UI in hex.
        /// </summary>
        public string ColorHex = "#FFFFFF";

        /// <summary>
        /// This can be ignored, this value is only used when Use_Custom_Weights in the config is set to true.
        /// </summary>
        public int Weight = 1;

        /// <summary>
        /// Set in what your opinion the severity of this event.
        /// </summary>
        public EventType Type = EventType.Neutral;

        /// <summary>
        /// Set in what event categories this event belongs to.
        /// </summary>
        public EventCategories Category = EventCategories.Neutral;

        /// <summary>
        /// If true event will appear, if false event will not appear.
        /// </summary>
        public bool Enabled = true;

        /// <summary>
        /// If the event is a special event, declare it true.
        /// </summary>
        public bool isSpecialEvent = false;

        /// <summary>
        /// If the event is a beta event, declare it true.
        /// </summary>
        public bool isBetaEvent = false;

        /// <summary>
        /// If true, a box ingame will come up with a random tip from TipMessages if the event pops up.
        /// </summary>
        public bool showTip = false;

        /// <summary>
        /// If showTip is true, these messages will be randomly chosen,
        /// </summary>
        public List<string> TipMessages = new List<string>() { "" };

        /// <summary>
        /// If show tip is true, this will be the title of the tip box.
        /// </summary>
        public List<string> TipTitle = new List<string>() { "" };

        /// <summary>
        /// If true, this will be an warning message (Red), otherwise appears yellow.
        /// </summary>
        public bool isWarning = true;

        /// <summary>
        /// Set scales in Initalize() and then use Getf(ScaleType) or Get(ScaleType) to compute scale in Execute(), this will also generate automatically generate in the config.
        /// </summary>
        public Dictionary<ScaleType, Scale> ScaleList = new Dictionary<ScaleType, Scale>();

        /// <summary>
        /// Set this in Initalize() to specify events to prevent from occuring.
        /// </summary>
        public List<string> EventsToRemove = new List<string>();

        /// <summary>
        /// Set this in Initalize() to specify events to use whitelist mode instead of blacklist mode.
        /// </summary>
        public bool MoonMode = false;

        /// <summary>
        /// Set this in Initalize() to specify moons to prevent this event from occuring.
        /// </summary>
        public List<string> Blacklist = new List<string>();

        /// <summary>
        /// Set this in Initalize() to specify moons to prevent this event from occuring. Whitelist takes priority over Blacklist
        /// </summary>
        public List<string> Whitelist = new List<string>();

        /// <summary>
        /// Set this in Initalize() to specify if this event should always occur. Will force its eventstospawnwith.
        /// </summary>
        public bool AlwaysForced = false;

        /// <summary>
        /// Set this in Initalize() to specify events to spawn with, these wont be shown in the UI.
        /// </summary>
        public List<string> EventsToSpawnWith = new List<string>();
        
        /// <summary>
        /// Used internally for logic functions for events.
        /// </summary>
        public bool Executed = false;

        /// <summary>
        /// This is used internally for events. Especially for events that require a Net Object registered for specific networked effects to occur.
        /// </summary>
        public bool Active = false;

        /// <summary>
        /// Internally used to prevent events from being included if speedrun mode is on.
        /// </summary>
        public bool SpeedRunSafe = true;

        /// <summary>
        /// Set this in Initalize() to specify aliases for the event. This is used for forcing events.
        /// </summary>
        public List<string> Aliases = new List<string>();

        /// <summary>
        /// Set this in Initalize() to make monster event(s).
        /// </summary>
        public List<MonsterEvent> monstersToSpawn = new List<MonsterEvent>();

        /// <summary>
        /// Set this in Initalize() to make a transmutation event.
        /// </summary>
        public ScrapTransmutationEvent scrapTransmutationEvent = new ScrapTransmutationEvent(new Scale(0.0f, 0.0f, 0.0f, 0.0f));

        /// <summary>
        /// This is the event type.
        /// </summary>
        public enum EventType
        {
            Insane, VeryBad, Bad, Neutral, Good, VeryGood, Rare, Remove
        }

        [Flags]
        public enum EventCategories
        { 
            Neutral = 0,
            Modded = 1 << 0,
            Vanilla = 1 << 1,
            External = 1 << 2,
            Custom = 1 << 3,
            Gimmick = 1 << 4,
            Economy = 1 << 5,
            Enemy = 1 << 6,
            Scrap = 1 << 7,
            Weather = 1 << 8,
            Hazard = 1 << 9,
            Misc = 1 << 10,
        }

        /// <summary>
        /// Use the right one to generate the right config name and description.
        /// </summary>
        public enum ScaleType
        {
            InsideEnemyRarity, OutsideEnemyRarity, DaytimeEnemyRarity, MinOutsideEnemy, MinInsideEnemy, MaxOutsideEnemy, MaxInsideEnemy,
            ScrapValue, ScrapAmount, FactorySize, MinDensity, MaxDensity, MinCash, MaxCash, MinItemAmount, MaxItemAmount, MinValue, MaxValue, Rarity, MinRarity, MaxRarity,
            MinCut, MaxCut, MinHp, MaxHp, SpawnMultiplier, MaxInsideEnemyCount, MaxOutsideEnemyCount, SpawnCapMultiplier, MinPercentageCut, MaxPercentageCut, MinAmount, MaxAmount, 
            Percentage, TimeSettings, TimeMin, TimeMax, MinPercentSelected, MaxPercentSelected, ObjectWidth, minMold, maxMold, Slipperyness, SpawnChance, DrunknessMin, DrunknessMax,
            MinIntervalTime, MaxIntervalTime, SpeedMin, SpeedMax, DistanceMin, DistanceMax, MaxSpawned, MinSpawned, TimeWaitMinDespawn, TimeWaitMaxDespawn, timeStart, timeEnd
        }

        /// <summary>
        /// This is used to describe the scale types and what they do.
        /// </summary>
        internal static Dictionary<ScaleType, string> ScaleInfoList = new Dictionary<ScaleType, string>() {
            { ScaleType.InsideEnemyRarity, "Enemy is added to Inside enemy list with rarity." }, 
            { ScaleType.OutsideEnemyRarity, "Enemy is added to Outside enemy list with rarity." }, 
            { ScaleType.DaytimeEnemyRarity, "Enemy is added to Daytime enemy list with rarity." }, 
            { ScaleType.MinOutsideEnemy, "Minimum amount of enemies guranteed to spawn outside." }, 
            { ScaleType.MaxOutsideEnemy, "Maximum amount of enemies guaranteed to spawn outside." }, 
            { ScaleType.MinInsideEnemy, "Minimum amount of enemies guaranteed to spawn inside." }, 
            { ScaleType.MaxInsideEnemy, "Maximum amount of enemies guaranteed to spawn inside." },
            { ScaleType.ScrapValue, "The amount that scrap value is multiplied by." }, 
            { ScaleType.ScrapAmount, "The amount that scrap amount is multiplied by." }, 
            { ScaleType.FactorySize, "The amount that factory size is multiplied by." },
            { ScaleType.MinDensity, "Minimum density value chosen." }, 
            { ScaleType.MaxDensity, "Maximum density value chosen." }, 
            { ScaleType.MinCash, "Minumum amount of cash given." }, 
            { ScaleType.MaxCash, "Maximum amount of cash given." },
            { ScaleType.MinItemAmount, "Minimum amount of items to spawn." }, 
            { ScaleType.MaxItemAmount, "Maximum amount of items to spawn." }, 
            { ScaleType.MinValue, "The minimum value of something." }, 
            { ScaleType.MaxValue, "The maximum value of something." },
            { ScaleType.Rarity, "The general chance of something." }, 
            { ScaleType.MinRarity, "Minimum chance of something." }, 
            { ScaleType.MaxRarity, "Maximum chance of something." }, 
            { ScaleType.MinCut, "Minimum cut taken." }, 
            { ScaleType.MaxCut, "Maximum cut taken." }, 
            { ScaleType.MinHp, "Minimum possible to be chosen." }, 
            { ScaleType.MaxHp, "Maxmimum possible hp to be chosen." }, 
            { ScaleType.SpawnMultiplier, "Will multiply the spawn chance." }, 
            { ScaleType.SpawnCapMultiplier, "Will multiply the spawn cap." }, 
            { ScaleType.MaxInsideEnemyCount, "Changes max amount of inside enemies spawnable. " }, 
            { ScaleType.MaxOutsideEnemyCount, "Changes max amount of outside enemies spawnable. " }, 
            { ScaleType.MinPercentageCut, "Minimum possible percentage cut." }, 
            { ScaleType.MaxPercentageCut, "Maximum possible percentage cut." }, 
            { ScaleType.MinAmount, "Minimum amount of something to be chosen." }, 
            { ScaleType.MaxAmount, "Maximum amount of something to be chosen." }, 
            { ScaleType.Percentage, "This value goes between 0.0 to 1.0." }, 
            { ScaleType.TimeSettings, "Time scaling factor." }, 
            { ScaleType.TimeMin, "The minimum time to be chosen." }, 
            { ScaleType.TimeMax, "The maximum time to be chosen." },
            { ScaleType.MinPercentSelected, "Minimum percentage of something to be selected." },
            { ScaleType.MaxPercentSelected, "Maximum percentage of something to be selected." },
            { ScaleType.ObjectWidth, "How close an object can spawn to the edges of the navmesh" },
            { ScaleType.minMold, "Minimum amount of mold to be chosen." },
            { ScaleType.maxMold, "Maximum amount of mold to be chosen." },
            { ScaleType.Slipperyness, "How slippery is the floor is" },
            { ScaleType.SpawnChance, "The chance of something spawning." },
            { ScaleType.DrunknessMin, "How drunk the player is at minimum." },
            { ScaleType.DrunknessMax, "How drunk the player is at maximum." },
            { ScaleType.MinIntervalTime, "The minimum time between an interval" },
            { ScaleType.MaxIntervalTime, "The maximum time between an interval" },
            { ScaleType.SpeedMin, "The minimum speed of something" },
            { ScaleType.SpeedMax, "The maximum speed of something" },
            { ScaleType.DistanceMin, "The minimum distance of something" },
            { ScaleType.DistanceMax, "The maximum distance of something" },
            { ScaleType.MinSpawned, "The minimum amount of something spawned" },
            { ScaleType.MaxSpawned, "The maximum amount of something spawned" },
            { ScaleType.TimeWaitMinDespawn, "The minimum time to wait for something to despawn." },
            { ScaleType.TimeWaitMaxDespawn, "The maximum time to wait for something to despawn." },
            { ScaleType.timeStart, "The time of day to start something (Normalized from 0 to 1)." },
            { ScaleType.timeEnd, "The time of day to end something (Normalized from 0 to 1)." }
        };

        /// <summary>
        /// This is used to scale events by difficulty.
        /// </summary>
        public struct Scale
        {
            public float Base, Increment, MinCap, MaxCap;

            /// <summary>
            /// This is used to scale events by difficulty.
            /// </summary>
            /// <param name="Base"></param>
            /// <param name="Increment"></param>
            /// <param name="MinCap"></param>
            /// <param name="MaxCap"></param>
            public Scale(float Base, float Increment, float MinCap, float MaxCap)
            {
                this.Base = Base;
                this.Increment = Increment;
                this.MinCap = MinCap;
                this.MaxCap = MaxCap;
            }

            /// <summary>
            /// This will compute the scale based on the given scale and difficulty.
            /// </summary>
            /// <param name="scale"></param>
            /// <param name="Type"></param>
            /// <returns></returns>
            public static float Compute(Scale scale, EventType Type = EventType.Neutral)
            {
                float increment = scale.Increment;

                return Mathf.Clamp(scale.Base + (increment * Manager.difficulty), scale.MinCap, Configuration.ignoreMaxCapOther.Value ? 2147483647.0f : scale.MaxCap);
            }

            /// <summary>
            /// This will compute the scale based on the given scale and difficulty.
            /// </summary>
            /// <param name="type"></param>
            /// <returns></returns>
            public float Computef(EventType type) => Compute(this, type);

            /// <summary>
            /// This will compute the scale based on the given scale and difficulty.
            /// </summary>
            /// <param name="type"></param>
            /// <returns></returns>
            public int Compute(EventType type) => (int)Compute(this, type);
        }

        /// <summary>
        /// This is used to identify said event, preferably use nameof(thisClass) for name.
        /// </summary>
        /// <returns>Returns the given name.</returns>
        public virtual string Name() => "";

        /// <summary>
        /// This is called just right before config is generated.
        /// </summary>
        public virtual void Initalize() { }

        /// <summary>
        /// Event algorithm will only pick this event if this returns true.
        /// </summary>
        /// <returns>Always true if not overriden.</returns>
        public virtual bool AddEventIfOnly() { return true; }

        /// <summary>
        /// This is called after lever is pulled. This is only called on the host.
        /// </summary>
        public virtual void Execute() { }

        /// <summary>
        /// This is called when ship leaves.
        /// </summary>
        public virtual void OnShipLeave() { }

        /// <summary>
        /// This will only be called once when the game starts.
        /// </summary>
        public virtual void OnGameStart() { }

        /// <summary>
        /// This is called when the local player is disconncted.
        /// </summary>
        public virtual void OnLocalDisconnect() { }

        /// <summary>
        /// This is used to compute scales, can be overriden.
        /// </summary>
        /// <param name="scaleType">A scale from Scale List, if dosen't exist it will return 0.0f.</param>
        /// <returns>Returns computed float value of given ScaleType if found.</returns>
        public virtual float Getf(ScaleType scaleType)
        {
            try
            {
                return Scale.Compute(ScaleList[scaleType], Type);
            } catch
            {
                Log.LogError(string.Format("Scalar '{0}' for '{1}' not found, returning 0.", scaleType.ToString(), Name()));
            }
            return 0.0f;
        }

        /// <summary>
        /// This computes Getf() and then converts to int.
        /// </summary>
        /// <param name="scaleType">A scale from Scale List, if dosen't exist it will return 0.</param>
        /// <returns>Returns computed int value of given ScaleType if found.</returns>
        public int Get(ScaleType scaleType)
        {
            return (int)Getf(scaleType);
        }

        /// <summary>
        /// Will execute every monster event inside of monstersToSpawn.
        /// </summary>
        public void ExecuteAllMonsterEvents()
        {
            foreach(MonsterEvent monsterEvent in monstersToSpawn)
            {
                monsterEvent.Execute();
            }
        }

        /// <summary>
        /// Compares two scales and returns the difference between them as an int.
        /// </summary>
        /// <param name="scaleMin"></param>
        /// <param name="scaleMax"></param>
        /// <returns></returns>
        public static int CompareScore(Scale scaleMin, Scale scaleMax, int calculated, bool higherBetter)
        {
            int lowerVal = (int)Scale.Compute(scaleMin);
            int upperVal = (int)Scale.Compute(scaleMax);

            if (lowerVal == upperVal) return 50;

            if (higherBetter)
            {
                return Math.Clamp((int)(100f * ((float)(calculated - lowerVal) / Math.Abs(upperVal - lowerVal))), 0, 100);
            }
            else
            {
                return Math.Clamp((int)(100f * ((float)(upperVal - calculated) / Math.Abs(upperVal - lowerVal))), 0, 100);
            }
        }

        /// <summary>
        /// Compares two scales and returns the difference between them as a float.
        /// </summary>
        /// <param name="scaleMin"></param>
        /// <param name="scaleMax"></param>
        /// <param name="calculated"></param>
        /// <param name="higherBetter"></param>
        /// <returns></returns>
        public static float CompareScoref(Scale scaleMin, Scale scaleMax, float calculated, bool higherBetter)
        {
            float lowerVal = Scale.Compute(scaleMin);
            float upperVal = Scale.Compute(scaleMax);

            if (lowerVal == upperVal) return 50;

            if (higherBetter)
            {
                return Math.Clamp((100 * ((calculated - lowerVal) / Math.Abs(upperVal - lowerVal))), 0, 100);
            }
            else
            {
                return Math.Clamp((100 * ((upperVal - calculated) / Math.Abs(upperVal - lowerVal))), 0, 100);
            }
        }

        /// <summary>
        /// This will return a score based on the given score and amount.
        /// This is used to average out scores.
        /// </summary>
        /// <param name="score"></param>
        /// <param name="Amount"></param>
        /// <returns></returns>
        public static float ReturnScore(float score, int Amount)
        {
            return (score / Amount);
        }

        /// <summary>
        /// This will calculate the score of all events in the game,
        /// </summary>
        /// <returns></returns>
        public static float CalculateEventsScore()
        {
            long insaneWeight = 0;
            long veryBadWeight = 0;
            long badWeight = 0;
            long neutralWeight = 0;
            long goodWeight = 0;
            long veryGoodWeight = 0;
            long rareWeight = 0;

            foreach (MEvent e in EventManager.events)
            {
                if (e.Type == MEvent.EventType.Insane) { insaneWeight += e.Weight; }
                if (e.Type == MEvent.EventType.VeryBad) { veryBadWeight += e.Weight; }
                if (e.Type == MEvent.EventType.Bad) { badWeight += e.Weight; }
                if (e.Type == MEvent.EventType.Neutral) { neutralWeight += e.Weight; }
                if (e.Type == MEvent.EventType.Good) { goodWeight += e.Weight; }
                if (e.Type == MEvent.EventType.VeryGood) { veryGoodWeight += e.Weight; }
                if (e.Type == MEvent.EventType.Rare) { rareWeight += e.Weight; }
            }

            long totalWeight = insaneWeight + veryBadWeight + badWeight + neutralWeight + goodWeight + veryGoodWeight + rareWeight;

            double totalCalculated = (rareWeight * 1.0) + (veryGoodWeight * 0.7) + (goodWeight * 0.58) + (neutralWeight * 0.5) + (badWeight * 0.42) + (veryBadWeight * 0.30);
            
            return (float)(totalCalculated/totalWeight) * 100;
        }

        /// <summary>
        /// This will return a name for the score given with respect to if higher is better or not.
        /// </summary>
        /// <param name="score"></param>
        /// <param name="higherBetter"></param>
        /// <returns></returns>
        public static string ReturnScoreName(float score, bool higherBetter)
        {
            if (higherBetter)
            {
                if (score <= 4f) return "Abysmal";
                if (score <= 19f) return "Brutal";
                if (score <= 39f) return "Poor";
                if (score <= 59f) return "Fair";
                if (score <= 79f) return "Good";
                if (score <= 94f) return "Great";
                return "Perfect";
            }
            else
            {
                if (score <= 5f) return "Perfect";
                if (score <= 20f) return "Great";
                if (score <= 40f) return "Good";
                if (score <= 60f) return "Fair";
                if (score <= 80f) return "Poor";
                if (score <= 95f) return "Brutal";
                return "Abysmal";
            }
        }

        /// <summary>
        /// Will return an event from name.
        /// </summary>
        /// <param name="name">Name of event to find.</param>
        /// <returns>Will return said event if found, otherwise it will return the Nothing event.</returns>
        public static MEvent GetEvent(string name)
        {
            int index = EventManager.events.FindIndex(x => x.Name().Equals(name, StringComparison.InvariantCultureIgnoreCase));
            if (index != -1) return EventManager.events[index];

            Log.LogError(string.Format("Event '{0}' dosen't exist, returning nothing event", name));
            return new Events.Nothing();
        }

        /// <summary>
        /// This is used to describe a basic monster event.
        /// </summary>
        public class MonsterEvent
        {
            public EnemyType enemy;

            public Scale insideSpawnRarity, outsideSpawnRarity, minInside, maxInside, minOutside, maxOutside;

            public EventType eventType;

            /// <summary>
            /// This is used to describe a basic monster event.
            /// </summary>
            /// <param name="enemy"></param>
            /// <param name="insideSpawnRarity"></param>
            /// <param name="outsideSpawnRarity"></param>
            /// <param name="minInside"></param>
            /// <param name="maxInside"></param>
            /// <param name="minOutside"></param>
            /// <param name="maxOutside"></param>
            public MonsterEvent(EnemyType enemy, Scale insideSpawnRarity, Scale outsideSpawnRarity, Scale minInside, Scale maxInside, Scale minOutside, Scale maxOutside)
            {
                this.enemy = enemy;
                assignRarities(insideSpawnRarity, outsideSpawnRarity, minInside, maxInside, minOutside, maxOutside);
            }

            /// <summary>
            /// This is used to describe a basic monster event.
            /// </summary>
            /// <param name="enemyName"></param>
            /// <param name="insideSpawnRarity"></param>
            /// <param name="outsideSpawnRarity"></param>
            /// <param name="minInside"></param>
            /// <param name="maxInside"></param>
            /// <param name="minOutside"></param>
            /// <param name="maxOutside"></param>
            public MonsterEvent(Assets.EnemyName enemyName, Scale insideSpawnRarity, Scale outsideSpawnRarity, Scale minInside, Scale maxInside, Scale minOutside, Scale maxOutside)
            {
                this.enemy = Assets.GetEnemy(enemyName);
                assignRarities(insideSpawnRarity, outsideSpawnRarity, minInside, maxInside, minOutside, maxOutside);
            }

            /// <summary>
            /// This is used to describe a basic monster event.
            /// </summary>
            /// <param name="enemyName"></param>
            /// <param name="insideSpawnRarity"></param>
            /// <param name="outsideSpawnRarity"></param>
            /// <param name="minInside"></param>
            /// <param name="maxInside"></param>
            /// <param name="minOutside"></param>
            /// <param name="maxOutside"></param>
            public MonsterEvent(string enemyName, Scale insideSpawnRarity, Scale outsideSpawnRarity, Scale minInside, Scale maxInside, Scale minOutside, Scale maxOutside)
            {
                this.enemy = Assets.GetEnemy(enemyName);
                assignRarities(insideSpawnRarity, outsideSpawnRarity, minInside, maxInside, minOutside, maxOutside);
            }

            /// <summary>
            /// This will assign rarities and amounts to the monster event.=
            /// </summary>
            /// <param name="insideSpawnRarity"></param>
            /// <param name="outsideSpawnRarity"></param>
            /// <param name="minInside"></param>
            /// <param name="maxInside"></param>
            /// <param name="minOutside"></param>
            /// <param name="maxOutside"></param>
            internal void assignRarities(Scale insideSpawnRarity, Scale outsideSpawnRarity, Scale minInside, Scale maxInside, Scale minOutside, Scale maxOutside)
            {
                this.insideSpawnRarity = insideSpawnRarity;
                this.outsideSpawnRarity = outsideSpawnRarity;
                this.minInside = minInside;
                this.maxInside = maxInside;
                this.minOutside = minOutside;
                this.maxOutside = maxOutside;
            }

            /// <summary>
            /// This will execute the monster event and spawn the given enemy with the given rarities and amounts.
            /// </summary>
            public void Execute()
            {
                Manager.AddEnemyToPoolWithRarity(ref RoundManager.Instance.currentLevel.Enemies, enemy, insideSpawnRarity.Compute(eventType));
                Manager.AddEnemyToPoolWithRarity(ref RoundManager.Instance.currentLevel.OutsideEnemies, enemy, outsideSpawnRarity.Compute(eventType));
                Manager.Spawn.InsideEnemies(enemy, UnityEngine.Random.Range(minInside.Compute(eventType), maxInside.Compute(eventType) + 1)); 
                Manager.Spawn.OutsideEnemies(enemy, UnityEngine.Random.Range(minOutside.Compute(eventType), maxOutside.Compute(eventType) + 1));
            }
        }

        /// <summary>
        /// This is used to describe a scrap transmutation event.
        /// </summary>
        public class ScrapTransmutationEvent
        {
            public Scale amount; // Between 0.0 to 1.0

            public SpawnableItemWithRarity[] items;

            /// <summary>
            /// Describes a scrap transmutation event, which will transmute scrap into the given items with the given amount.
            /// </summary>
            /// <param name="amount"></param>
            /// <param name="items"></param>
            public ScrapTransmutationEvent(Scale amount, params SpawnableItemWithRarity[] items)
            {
                this.items = items;
                this.amount = amount;
            }

            /// <summary>
            /// Execute the scrap transmutation event with the given amount and items.
            /// </summary>
            public void Execute()
            {
                Manager.TransmuteScrap(amount.Computef(EventType.Neutral), items);
            }
        }
    }
}
