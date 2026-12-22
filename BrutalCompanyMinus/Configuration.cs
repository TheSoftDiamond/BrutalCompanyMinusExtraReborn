using BepInEx;
using BepInEx.Configuration;
using BrutalCompanyMinus.Minus;
using System.Collections.Generic;
using static BrutalCompanyMinus.Minus.MEvent;
using HarmonyLib;
using UnityEngine;
using System.Globalization;
using BrutalCompanyMinus.Minus.CustomEvents;
using BrutalCompanyMinus.Minus.Events;
using static BrutalCompanyMinus.Minus.MonoBehaviours.EnemySpawnCycle;
using static BrutalCompanyMinus.Assets;
using static BrutalCompanyMinus.Helper;
using BrutalCompanyMinus.Minus.MonoBehaviours;
using System;
using EventType = BrutalCompanyMinus.Minus.MEvent.EventType;
using System.Linq;
using System.IO;
using System.Text.RegularExpressions;

#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member
namespace BrutalCompanyMinus
{
    [HarmonyPatch]
    public class Configuration
    {
        // Config files
        public static ConfigFile? uiConfig, eventConfig, weatherConfig, customAssetsConfig, difficultyConfig, moddedEventConfig, customEventConfig, allEnemiesConfig, levelPropertiesConfig, CorePropertiesConfig, LanguageConfig /*, extensiveSettingsConfig*/;

        // Event settings
        public static List<ConfigEntry<int>> eventWeights = new List<ConfigEntry<int>>();
        public static List<List<string>> eventDescriptions = new List<List<string>>();
        public static List<ConfigEntry<string>> eventColorHexes = new List<ConfigEntry<string>>();
        public static List<ConfigEntry<MEvent.EventType>> eventTypes = new List<ConfigEntry<MEvent.EventType>>();
        public static List<ConfigEntry<MEvent.EventCategories>> eventCategories = new List<ConfigEntry<MEvent.EventCategories>>();
        public static List<Dictionary<ScaleType, Scale>> eventScales = new List<Dictionary<ScaleType, Scale>>();
        
        public static List<ConfigEntry<bool>> showTip = new List<ConfigEntry<bool>>();
        public static List<List<string>> TipsList = new List<List<string>>();
        public static List<List<string>> TipsTitles = new List<List<string>>();
        public static List<ConfigEntry<bool>> TipIsWarning = new List<ConfigEntry<bool>>();

        public static List<ConfigEntry<bool>> eventEnables = new List<ConfigEntry<bool>>();
        public static List<List<string>> eventsToRemove = new List<List<string>>(), eventsToSpawnWith = new List<List<string>>();
        public static List<List<string>> eventAliases = new List<List<string>>();
        public static List<List<string>> moonBlacklist = new List<List<string>>();
        public static List<List<string>> moonWhitelist = new List<List<string>>();
        public static List<ConfigEntry<bool>> moonMode = new List<ConfigEntry<bool>>();
        public static List<ConfigEntry<bool>> alwaysForced = new List<ConfigEntry<bool>>();
        public static List<ConfigEntry<bool>> eventSpecial = new List<ConfigEntry<bool>>();
        public static List<ConfigEntry<bool>> eventBeta = new List<ConfigEntry<bool>>();
        public static List<List<MonsterEvent>> monsterEvents = new List<List<MonsterEvent>>();
        public static List<ScrapTransmutationEvent> transmutationEvents = new List<ScrapTransmutationEvent>();

        // Difficulty Settings
        public static ConfigEntry<bool>? useCustomWeights, showEventsInChat;
        public static Scale eventsToSpawn;
        public static float[]? weightsForExtraEvents;
        public static Scale[] eventTypeScales = new Scale[8];
        public static Dictionary<EventType, Scale> scrapValueByEventTypeScale = new Dictionary<EventType, Scale>();
        public static Dictionary<EventType, Scale> scrapAmountByEventTypeScale = new Dictionary<EventType, Scale>();
        public static ConfigEntry<string>? MoonsToIgnore;
        public static Scale factorySizeMultiplier = new Scale();

        public static EventManager.DifficultyTransition[]? difficultyTransitions;
        public static ConfigEntry<bool>? enableQuotaChanges;
        public static ConfigEntry<int>? deadLineDaysAmount, startingCredits, startingQuota, baseIncrease, increaseSteepness;
        public static Scale
            spawnChanceMultiplierScaling = new Scale(),
            insideEnemyMaxPowerCountScaling = new Scale(),
            outsideEnemyPowerCountScaling = new Scale(),
            enemyBonusHpScaling = new Scale(),
            spawnCapMultiplier = new Scale(),
            scrapAmountMultiplier = new Scale(),
            scrapValueMultiplier = new Scale(),
            insideSpawnChanceAdditive = new Scale(),
            outsideSpawnChanceAdditive = new Scale();
        public static ConfigEntry<float>? difficultyMaxCap, scrapValueMax, scrapAmountMax, FactorySizeMax, FactorySizeMin;
        public static ConfigEntry<bool>? ignoreMaxCap, ignoreMaxCapOther, scaleByDaysPassed, scaleByScrapInShip, scaleByMoonGrade, scaleByWeather, scaleByQuota, scaleHeat;
        public static ConfigEntry<float>? daysPassedDifficultyMultiplier, daysPassedDifficultyCap, scrapInShipDifficultyMultiplier, scrapInShipDifficultyCap, quotaDifficultyMultiplier, quotaDifficultyCap;
        public static Dictionary<string, float> gradeAdditives = new Dictionary<string, float>();
        public static Dictionary<LevelWeatherType, Weather> weatherAdditives = new Dictionary<LevelWeatherType, Weather>();
        public static ConfigEntry<bool>? enableCustomTimeAdjustments;
        public static Scale timeScaling = new Scale();
        public static Scale startingTime = new Scale();

        public static ConfigEntry<float>? heatIncrementAmount, heatDecrementAmount, heatMaxCap, heatDampening, heatMultiplierDifficulty, heatMultiplierOtherCalculations, startingHeat;
        public static ConfigEntry<bool>? heatForceEventAtMax;
        public static ConfigEntry<string>? heatEventsToForce;
   
        [Flags]
        public enum HeatSettingsFlags
        {
            None = 0,
            Difficulty = 1 << 0,
            InsidePower = 1 << 1,
            OutsidePower = 1 << 2,
            All = ~0
        }

        public static ConfigEntry<HeatSettingsFlags>? heatSettingsToAffect;



        // Player Scaling Settings
        public static ConfigEntry<bool>? enablePlayerScaling;
        //public static ConfigEntry<string>? playerScalingType;
        public static ConfigEntry<float>? playerScalingMultiplier;
        public static ConfigEntry<int>? basePlayerAmount;

        //[Flags]
        //Linear, Exponential, Logarithmic, Cubic
        public enum PlayerScalingFlags
        {
            Linear,
            Exponential,
            Logarithmic,
            Cubic
        }

        public static ConfigEntry<PlayerScalingFlags>? playerScalingType;

        // Weather settings
        public static ConfigEntry<bool>? useWeatherMultipliers, randomizeWeatherMultipliers, enableTerminalText;
        public static ConfigEntry<float>? weatherRandomRandomMinInclusive, weatherRandomRandomMaxInclusive;
        public static Weather noneMultiplier, dustCloudMultiplier, rainyMultiplier, stormyMultiplier, foggyMultiplier, floodedMultiplier, eclipsedMultiplier;

        // UI settings
        public static ConfigEntry<string>? UIKey, color, colorArrows, colorText;
        public static ConfigEntry<bool>? NormaliseScrapValueDisplay, EnableUI, ShowUILetterBox, ShowExtraProperties, PopUpUI, DisplayUIAfterShipLeaves, DisplayExtraPropertiesAfterShipLeaves, displayEvents;
        public static ConfigEntry<float>? UITime, scrollSpeed, uiColorReduction, colorArrowsIncrease, uiScaleX, uiScaleY, uiScaleZ, uiPosX, uiPosY, uiPosZ, uiRotX, uiRotY, uiRotZ;

        public static ConfigEntry<string>? colorInsane, colorVeryBad, colorBad, colorNeutral, colorGood, colorVeryGood, colorRare, colorRemove;

        //public static ConfigEntry<string> menuColor;
        //public static ConfigEntry<float> menuTransparency;

        // Custom assets settings
        public static ConfigEntry<int>? nutSlayerLives, nutSlayerHp, slayerShotgunMinValue, slayerShotgunMaxValue;
        public static ConfigEntry<float>? nutSlayerMovementSpeed;
        public static ConfigEntry<bool>? nutSlayerImmortal, onlyPlayersAttackSlayer;

        // All enemies settings
        public static ConfigEntry<bool>? enableAllEnemies, enableAllAllEnemies;

        // Level properties settings
        public static Dictionary<int, LevelProperties> levelProperties = new Dictionary<int, LevelProperties>();

        // Other
        public static CultureInfo en = new CultureInfo("en-US"); // This is important, no touchy
        public static string scaleDescription = "Format: BaseScale, IncrementScale, MinCap, MaxCap,   Forumla: BaseScale + (IncrementScale * Difficulty),   By default difficulty goes between 0 to 100 depending on certain factors";

        public static string LanguageDescription = @"This is used for localization of text elements on the UI. Use \s to represent a space. For event descriptions, you can find them in their respective config sections.";

        // Custom Events and Settings
        public static string customEventsFolder = Paths.ConfigPath + "\\BrutalCompanyMinusExtraReborn\\CustomEvents";

        //Profile
        public static string profileFolder = Paths.ConfigPath + "\\BrutalCompanyMinusExtraReborn\\Profiles";
        public static ConfigEntry<bool>? enableProfiles;
        public static ConfigEntry<string> profileListsToCheck;

        // Localization settings
        public static ConfigEntry<string>? MsgEventTitle, MsgScrapValue, MsgScrapAmount, MsgFactorySize, MsgSpawnChance, MsgSpawnCap, MsgBonusEnemyhp, MsgOther, MsgInsane, MsgVeryBad, MsgBad, MsgNeutral, MsgGood, MsgVeryGood, MsgRare, MsgRemove, MsgEventType, MsgDIfficultyTitle, MsgDifficultyAmount, MsgDay, MsgQuota, MsgShipScrap, MsgMoonRisk, MsgWeather, MsgHeat;

        public static string LocalizationEventTitle => GetString(MsgEventTitle, "Events:");

        public static string LocalizationScrapValue => GetString(MsgScrapValue, "Scrap Value");
        public static string LocalizationScrapAmount => GetString(MsgScrapAmount, "Scrap Amount");
        public static string LocalizationFactorySize => GetString(MsgFactorySize, "Factory Size");
        public static string LocalizationSpawnChance => GetString(MsgSpawnChance, "Spawn Chance");
        public static string LocalizationSpawnCap => GetString(MsgSpawnCap, "Spawn Cap");
        public static string LocalizationBonusEnemyHp => GetString(MsgBonusEnemyhp, "Bonus enemy hp");
        public static string LocalizationOther => GetString(MsgOther, "Other");

        public static string LocalizationEventType => GetString(MsgEventType, "EventType Chances");
        public static string LocalizationInsane => GetString(MsgInsane, "Insane");
        public static string LocalizationVeryBad => GetString(MsgVeryBad, "VeryBad");
        public static string LocalizationBad => GetString(MsgBad, "Bad");
        public static string LocalizationNeutral => GetString(MsgNeutral, "Neutral");
        public static string LocalizationGood => GetString(MsgGood, "Good");
        public static string LocalizationVeryGood => GetString(MsgVeryGood, "VeryGood");
        public static string LocalizationRare => GetString(MsgRare, "Rare");
        public static string LocalizationRemove => GetString(MsgRemove, "Remove");

        public static string LocalizationDifficultyTitle => GetString(MsgDIfficultyTitle, "Difficulty");
        public static string LocalizationDifficultyAmount => GetString(MsgDifficultyAmount, @"Difficulty:");
        public static string LocalizationDay => GetString(MsgDay, @"Day:\s\s\s\s\s\s\s\s");
        public static string LocalizationQuota => GetString(MsgQuota, @"Quota:\s\s\s\s\s\s");
        public static string LocalizationShipScrap => GetString(MsgShipScrap, @"Ship Scrap:\s");
        public static string LocalizationMoonRisk => GetString(MsgMoonRisk, @"Moon Risk:\s\s");
        public static string LocalizationWeather => GetString(MsgWeather, @"Weather:\s\s\s");
        public static string LocalizationHeat => GetString(MsgHeat, @"Heat:\s\s\s\s\s\s");


        public static string GetString(ConfigEntry<string>? entry, string fallback)
        {
            if (entry == null || string.IsNullOrEmpty(entry.Value))
            {
                return fallback;
            }
            return entry.Value;
        }



        // Core Properties
        public static ConfigEntry<bool>? enableCustomEvents;
        public static ConfigEntry<bool>? ExtraLogging;
        public static ConfigEntry<bool>? SilenceEnum;
        public static ConfigEntry<bool>? SilencePrefab;
        public static ConfigEntry<bool>? GetMethods;
        public static ConfigEntry<bool>? DisableAllEvents;
        public static ConfigEntry<bool>? dontHandlePower;
        public static ConfigEntry<bool>? dontHandleSpawnCurves;
        public static ConfigEntry<bool>? AffectPropertiesOutOfEvents;
        public static ConfigEntry<bool>? deferWeatherToMods;
        public static ConfigEntry<bool>? enforceEscapeModChecks;
        public static ConfigEntry<bool>? enableSpecialEvents;
        public static ConfigEntry<bool>? enableBetaEvents;
        public static Scale timeChaosScale = new Scale();
        public static ConfigEntry<string>? transmutationBlacklist;

        [Flags]
        public enum EventFilterTypes
        {
            None = 0,
            Modded = 1 << 0,
            Vanilla = 1 << 1,
            External = 1 << 2,
            Custom = 1 << 3,
            Neutral = 1 << 4,
            Gimmick = 1 << 5,
            Economy = 1 << 6,
            Enemy = 1 << 7,
            Scrap = 1 << 8,
            Weather = 1 << 9,
            Hazard = 1 << 10,
            Misc = 1 << 11,
            All = ~0
        }

        public static ConfigEntry<EventFilterTypes>? GlobalEventFilter;

        public static ConfigEntry<bool>? handleScanCommand;
        public static ConfigEntry<bool>? speedrunMode;
        public static Scale EventChanceGlobal = new Scale();
        public static ConfigEntry<float>? timeBetweenTips, InitTimePopUp;

        [Flags]
        public enum RandomizeFlags
        {
            None = 0,
            QuotaFulfill = 1 << 0,
            LeverPull = 1 << 1,
            Start = 1 << 2,
            All = ~0
        }

        public static ConfigEntry<bool>? EnableRandomizer;
        public static ConfigEntry<int>? RandomSeed;

        public static ConfigEntry<bool>? RandomizeWeight;
        public static Scale RandomizeWeightMin = new Scale();
        public static Scale RandomizeWeightMax = new Scale();

        public static ConfigEntry<bool>? RandomizeFactory;
        public static Scale RandomizeFactoryMin = new Scale();
        public static Scale RandomizeFactoryMax = new Scale();

        public static ConfigEntry<bool>? RandomizeScrapAmount;
        public static Scale RandomizeScrapAmountMin = new Scale();
        public static Scale RandomizeScrapAmountMax = new Scale();

        public static ConfigEntry<bool>? RandomizeScrapValue;
        public static Scale RandomizeScrapValueMin = new Scale();
        public static Scale RandomizeScrapValueMax = new Scale();

        public static ConfigEntry<bool>? RandomizeEnemyHP;
        public static Scale RandomizeEnemyHPMin = new Scale();
        public static Scale RandomizeEnemyHPMax = new Scale();

        public static ConfigEntry<bool>? RandomizeSpawnChanceInside;
        public static Scale RandomizeSpawnChanceInsideMin = new Scale();
        public static Scale RandomizeSpawnChanceInsideMax = new Scale();

        public static ConfigEntry<bool>? RandomizeSpawnChanceOutside;
        public static Scale RandomizeSpawnChanceOutsideMin = new Scale();
        public static Scale RandomizeSpawnChanceOutsideMax = new Scale();

        public static ConfigEntry<bool>? RandomizeSpawnChance;
        public static Scale RandomizeSpawnChanceMin = new Scale();
        public static Scale RandomizeSpawnChanceMax = new Scale();

        public static ConfigEntry<bool>? RandomizeSpawnCap;
        public static Scale RandomizeSpawnCapMin = new Scale();
        public static Scale RandomizeSpawnCapMax = new Scale();

        public static ConfigEntry<bool>? RandomizeInsidePower;
        public static Scale RandomizeInsidePowerMin = new Scale();
        public static Scale RandomizeInsidePowerMax = new Scale();

        public static ConfigEntry<bool>? RandomizeOutsidePower;
        public static Scale RandomizeOutsidePowerMin = new Scale();
        public static Scale RandomizeOutsidePowerMax = new Scale();

        public static ConfigEntry<RandomizeFlags>? WhenRandomize;


        /*   public static ConfigEntry<bool> EnableStreamerEvents;*/

        private static void Initalize()
        {
            // Difficulty Settings
            useCustomWeights = difficultyConfig.Bind("_Event Settings", "Use custom weights?", false, "'false'= Use eventType weights to set all the weights     'true'= Use custom set weights");
            eventsToSpawn = getScale(difficultyConfig.Bind("_Event Settings", "Event scale amount", "2, 0.03, 2.0, 5.0", "The base amount of events   Format: BaseScale, IncrementScale, MinCap, MaxCap,   " + scaleDescription).Value);
            weightsForExtraEvents = ParseValuesFromString(difficultyConfig.Bind("_Event Settings", "Weights for bonus events", "40, 39, 15, 5, 1", "Weights for bonus events, can be expanded. (40, 39, 15, 5, 1) is equivalent to (+0, +1, +2, +3, +4) events").Value);

            eventTypeScales = new Scale[8]
            {
                getScale(difficultyConfig.Bind("_EventType Weights", "Insane event scale", "3, 0.05, 3, 20", scaleDescription).Value),
                getScale(difficultyConfig.Bind("_EventType Weights", "VeryBad event scale", "5, 0.25, 5, 30", scaleDescription).Value),
                getScale(difficultyConfig.Bind("_EventType Weights", "Bad event scale", "40, -0.15, 25, 40", scaleDescription).Value),
                getScale(difficultyConfig.Bind("_EventType Weights", "Neutral event scale", "10, -0.05, 5, 10", scaleDescription).Value),
                getScale(difficultyConfig.Bind("_EventType Weights", "Good event scale", "23, -0.1, 13, 23", scaleDescription).Value),
                getScale(difficultyConfig.Bind("_EventType Weights", "VeryGood event scale", "3, 0.14, 3, 17", scaleDescription).Value),
                getScale(difficultyConfig.Bind("_EventType Weights", "Rare event scale", "1, 0.02, 1, 10", scaleDescription).Value),
                getScale(difficultyConfig.Bind("_EventType Weights", "Remove event scale", "15, -0.05, 10, 15", "These events remove something   " + scaleDescription).Value)
            };

            MsgEventTitle = LanguageConfig.Bind("UI Text (General)", "Event Title Text", @"Events:", LanguageDescription);

            MsgOther = LanguageConfig.Bind("UI Text (Other)", "Other Text", @"Other", LanguageDescription);
            MsgScrapValue = LanguageConfig.Bind("UI Text (Other)", "Scrap Value Text", @"Scrap Value", LanguageDescription);
            MsgScrapAmount = LanguageConfig.Bind("UI Text (Other)", "Scrap Amount Text", @"Scrap Amount", LanguageDescription);
            MsgFactorySize = LanguageConfig.Bind("UI Text (Other)", "Factory Size Text", @"Factory Size", LanguageDescription);
            MsgSpawnChance = LanguageConfig.Bind("UI Text (Other)", "Spawn Chance Text", @"Spawn Chance", LanguageDescription);
            MsgSpawnCap = LanguageConfig.Bind("UI Text (Other)", "Spawn Cap Text", @"Spawn Cap", LanguageDescription);
            MsgBonusEnemyhp = LanguageConfig.Bind("UI Text (Other)", "Bonus Enemy Hp Text", @"Bonus enemy hp", LanguageDescription);

            MsgEventType = LanguageConfig.Bind("UI Text (Event Type)", @"Event Type Chances Text", "EventType Chances", LanguageDescription);
            MsgInsane = LanguageConfig.Bind("UI Text (Event Type)", "Insane Text", @"Insane", LanguageDescription);
            MsgVeryBad = LanguageConfig.Bind("UI Text (Event Type)", "Very Bad Text", @"VeryBad", LanguageDescription);
            MsgBad = LanguageConfig.Bind("UI Text (Event Type)", "Bad Text", @"Bad", LanguageDescription);
            MsgNeutral = LanguageConfig.Bind("UI Text (Event Type)", "Neutral Text", @"Neutral", LanguageDescription);
            MsgGood = LanguageConfig.Bind("UI Text (Event Type)", "Good Text", @"Good", LanguageDescription);
            MsgVeryGood = LanguageConfig.Bind("UI Text (Event Type)", "Very Good Text", @"VeryGood", LanguageDescription);
            MsgRare = LanguageConfig.Bind("UI Text (Event Type)", "Rare Text", @"Rare", LanguageDescription);
            MsgRemove = LanguageConfig.Bind("UI Text (Event Type)", "Remove Text", @"Remove", LanguageDescription);

            MsgDIfficultyTitle = LanguageConfig.Bind("UI Text (Difficulty)", @"Difficulty Title Text", "Difficulty", LanguageDescription);
            MsgDifficultyAmount = LanguageConfig.Bind("UI Text (Difficulty)", @"Difficulty Amount Text", @"Difficulty:", LanguageDescription);
            MsgDay = LanguageConfig.Bind("UI Text (Difficulty)", "Day Text", @"Day:\s\s\s\s\s\s\s\s", LanguageDescription);
            MsgQuota = LanguageConfig.Bind("UI Text (Difficulty)", "Quota Text", @"Quota:\s\s\s\s\s\s", LanguageDescription);
            MsgShipScrap = LanguageConfig.Bind("UI Text (Difficulty)", "Ship Scrap Text", @"Ship Scrap:\s", LanguageDescription);
            MsgMoonRisk = LanguageConfig.Bind("UI Text (Difficulty)", "Moon Risk Text", @"Moon Risk:\s\s", LanguageDescription);
            MsgWeather = LanguageConfig.Bind("UI Text (Difficulty)", "Weather Text", @"Weather:\s\s\s\s", LanguageDescription);
            MsgHeat = LanguageConfig.Bind("UI Text (Difficulty)", "Heat Text", @"Heat:\s\s\s\s\s\s\s", LanguageDescription);


            difficultyTransitions = GetDifficultyTransitionsFromString(difficultyConfig.Bind("Difficulty Scaling", "Difficulty Transitions", "Easy,00FF00,0|Medium,008000,15|Hard,FF0000,30|Very Hard,800000,50|Insane,140000,75", "Format: NAME,HEX,ABOVE, above is the value the name will be shown at.").Value);
            ignoreMaxCap = difficultyConfig.Bind("Difficulty Scaling", "Ignore max cap?", false, "Will ignore max cap if true, upperlimit is dictated by difficulty max cap setting as well.");
            ignoreMaxCapOther = difficultyConfig.Bind("Difficulty Scaling", "Ignore max cap (Other)?", false, "Will ignore max cap if true, upperlimit is dictated by difficulty max cap setting as well.");
            difficultyMaxCap = difficultyConfig.Bind("Difficulty Scaling", "Difficulty max cap", 100.0f, "The difficulty value wont go beyond this.");
            scaleByDaysPassed = difficultyConfig.Bind("Difficulty Scaling", "Scale by days passed?", true, "Will add to difficulty depending on how many days have passed.");
            daysPassedDifficultyMultiplier = difficultyConfig.Bind("Difficulty Scaling", "Difficulty per days passed?", 1.0f, "");
            daysPassedDifficultyCap = difficultyConfig.Bind("Difficulty Scaling", "Days passed difficulty cap", 60.0f, "Days passed difficulty scaling wont add beyond this.");
            scaleByScrapInShip = difficultyConfig.Bind("Difficulty Scaling", "Scale by scrap in ship?", true, "Will add to difficulty depending on how much scrap is inside the ship.");
            scrapInShipDifficultyMultiplier = difficultyConfig.Bind("Difficulty Scaling", "Difficulty per scrap value in ship?", 0.0025f, "By default +1.0 per 400 scrap in ship");
            scrapInShipDifficultyCap = difficultyConfig.Bind("Difficulty Scaling", "Scrap in ship difficulty cap", 30.0f, "Scrap in ship difficulty scaling wont add beyond this.");
            scaleByQuota = difficultyConfig.Bind("Difficulty Scaling", "Scale by quota?", false, "Will add to difficulty depending on how high the quota is.");
            quotaDifficultyMultiplier = difficultyConfig.Bind("Difficulty Scaling", "Difficulty per quota value?", 0.005f, "By default +1.0 per 200 quota");
            quotaDifficultyCap = difficultyConfig.Bind("Difficulty Scaling", "Quota difficulty cap", 100.0f, "Quota scaling wont add difficulty beyond this");
            scaleByMoonGrade = difficultyConfig.Bind("Difficulty Scaling", "Scale by moon grade?", true, "Will add to difficulty depending on grade of moon you land on.");
            gradeAdditives = GetMoonRiskFromString(difficultyConfig.Bind("Difficulty Scaling", "Grade difficulty scaling", "D,-8|C,-8|B,-4|A,5|S,10|S+,15|S++,20|S+++,30|Other,10", "Format: GRADE,DIFFICULTY, Do not remove 'Other'").Value);
            scaleByWeather = difficultyConfig.Bind("Difficulty Scaling", "Scale by weather type?", false, "Will add to difficulty depending on weather of moon you land on.");
            scaleHeat = difficultyConfig.Bind("Difficulty Scaling", "Scale by Heat?", false, "Scales the difficulty by the current heat of the planet Heat values will never go below 0.");
            heatIncrementAmount = difficultyConfig.Bind("Difficulty Scaling", "Heat difficulty additive", 1f, "After visiting a moon, the next visit will incur this amount of heat.");
            heatDecrementAmount = difficultyConfig.Bind("Difficulty Scaling", "Heat difficulty decrement", 1f, "If visiting a moon different from the previous day, decrement by this value.");
            heatDampening = difficultyConfig.Bind("Difficulty Scaling", "Heat dampening factor", 0.15f, "The effective heat factor. Numbers closer to 0 will cause the calculated difficulty numbers to go higher. Higher numbers retain a value closer to the original value.");
            heatMultiplierDifficulty = difficultyConfig.Bind("Difficulty Scaling", "Heat multiplier (Difficulty)", 0.0015f, "This is used for calculating the difficulty of the current difficulty. Higher numbers will mulitply the value faster.");
            heatMultiplierOtherCalculations = difficultyConfig.Bind("Difficulty Scaling", "Heat multiplier (Non-Difficulty)", 0.004f, "This is used for calculations other than difficulty, affecting other properties like power values. Higher numbers will mulitply the value faster.");
            startingHeat = difficultyConfig.Bind("Difficulty Scaling", "Starting Heat", 0f, "The starting heat of every planet on its first run. Keep at 0 for default behavior.");
            heatMaxCap = difficultyConfig.Bind("Difficulty Scaling", "Heat Max Cap", 10f, "Heat values will never go beyond this value");
            heatForceEventAtMax = difficultyConfig.Bind("Difficulty Scaling", "Force event at max heat?", false, "If true, when the heat reaches the max value, spawn the events you wrote below in the list.");
            heatEventsToForce = difficultyConfig.Bind("Difficulty Scaling", "Events to force at max heat", "", "When heat reaches max value, these events will be forced to spawn. Seperate by comma for each event name. Event names are case sensitive and must be exact to their entry name. Trailing white spaces are stripped from every name.");
            heatSettingsToAffect = difficultyConfig.Bind("Difficulty Scaling", "Heat Affects What Properties", HeatSettingsFlags.Difficulty, "Cchoose what additional properties you wish it to affect.");
            scrapValueMax = difficultyConfig.Bind("Difficulty Scaling", "Scrap value max cap", float.MaxValue, "The scrap value multipliers when added together wont go beyond this.");
            scrapAmountMax = difficultyConfig.Bind("Difficulty Scaling", "Scrap amount max cap", float.MaxValue, "The scrap amount multipliers when added together wont go beyond this.");
            FactorySizeMax = difficultyConfig.Bind("Difficulty Scaling", "Factory size max cap", float.MaxValue, "The factory size multipliers when added together wont go beyond this. Use at own risk");
            FactorySizeMin = difficultyConfig.Bind("Difficulty Scaling", "Factory size min cap", 0.01f, "The factory size multipliers when added together wont go below this. Use at own risk.");
            enableCustomTimeAdjustments = difficultyConfig.Bind("Difficulty Scaling", "Enable Time Adjustments?", false, "Enable custom time adjustments globally for difficulty scaling.");
            timeScaling = getScale(difficultyConfig.Bind("Difficulty Scaling", "Time Scaling", "1, 0.0, 1, 1", "Time scaling multiplier with respect to difficulty scaling" + scaleDescription).Value);
            startingTime = getScale(difficultyConfig.Bind("Difficulty Scaling", "Starting Time", "100, 0.0, 100, 100", "Starting time with respect to difficulty" + scaleDescription).Value);

            spawnChanceMultiplierScaling = getScale(difficultyConfig.Bind("Difficulty", "Spawn chance multiplier scale", "1.0, 0.017, 1.0, 2.0", "This will multiply the spawn chance by this,   " + scaleDescription).Value);
            insideSpawnChanceAdditive = getScale(difficultyConfig.Bind("Difficulty", "Inside spawn chance additive", "0.0, 0.0, 0.0, 0.0", "This will add to all keyframes for insideSpawns on the animationCurve,   " + scaleDescription).Value);
            outsideSpawnChanceAdditive = getScale(difficultyConfig.Bind("Difficulty", "Outside spawn chance additive", "0.0, 0.0, 0.0, 0.0", "This will add to all keyframes for outsideSpawns on the animationCurve,   " + scaleDescription).Value);
            spawnCapMultiplier = getScale(difficultyConfig.Bind("Difficulty", "Spawn cap multipler scale", "1.0, 0.017, 1.0, 2.0", "This will multiply outside and inside power counts by this,   " + scaleDescription).Value);
            insideEnemyMaxPowerCountScaling = getScale(difficultyConfig.Bind("Difficulty", "Additional Inside Max Enemy Power Count", "0, 0, 0, 0", "Added max enemy power count for inside enemies.,   " + scaleDescription).Value);
            outsideEnemyPowerCountScaling = getScale(difficultyConfig.Bind("Difficulty", "Additional Outside Max Enemy Power Count", "0, 0, 0, 0", "Added max enemy power count for outside enemies.,   " + scaleDescription).Value);
            enemyBonusHpScaling = getScale(difficultyConfig.Bind("Difficulty", "Additional hp scale", "0, 0, 0, 0", "Added hp to all enemies,   " + scaleDescription).Value);
            scrapValueMultiplier = getScale(difficultyConfig.Bind("Difficulty", "Scrap value multiplier scale", "1.0, 0.003, 1.0, 1.3", "Global scrap value multiplier,   " + scaleDescription).Value);
            scrapAmountMultiplier = getScale(difficultyConfig.Bind("Difficulty", "Scrap amount multiplier scale", "1.0, 0.003, 1.0, 1.3", "Global scrap amount multiplier,   " + scaleDescription).Value);
            factorySizeMultiplier = getScale(difficultyConfig.Bind("Difficulty", "Factory Size multiplier scale", "1.0, 0, 1.0, 1.0", "Factory size multiplier. Use at your own risk. May not load at all or will take a very long time to generate." + scaleDescription).Value);

            enablePlayerScaling = difficultyConfig.Bind("Player Scaling", "Enable player scaling?", false, "Enable player scaling");
            playerScalingType = difficultyConfig.Bind("Player Scaling", "Player scaling type", PlayerScalingFlags.Linear, "Type of scaling for player amount. Options: Linear, Exponential, Logarithmic, Cubic");
            playerScalingMultiplier = difficultyConfig.Bind("Player Scaling", "Player scaling multiplier", 1.0f, "Multiplier for player scaling");
            basePlayerAmount = difficultyConfig.Bind("Player Scaling", "Base player amount", 4, "Base player amount");

            Scale bindEventTypeScrapAmountMultiplier(EventType difficulty)
                => getScale(difficultyConfig.Bind("_EventType Scrap Multipliers", difficulty + " scrap amount scale", "1, 0.0, 1, 1", scaleDescription).Value);
            Scale bindEventTypeScrapValueMultiplier(EventType difficulty)
                => getScale(difficultyConfig.Bind("_EventType Scrap Multipliers", difficulty + " scrap value scale", "1, 0.0, 1, 1", scaleDescription).Value);
            foreach (EventType difficulty in (EventType[])Enum.GetValues(typeof(EventType)))
            {
                scrapAmountByEventTypeScale.Add(difficulty, bindEventTypeScrapAmountMultiplier(difficulty));
                scrapValueByEventTypeScale.Add(difficulty, bindEventTypeScrapValueMultiplier(difficulty));
            }

            MoonsToIgnore = difficultyConfig.Bind("Moons Settings", "Moons to Not Spawn Events On", "", "Events will not spawn on these moons. Seperate by comma for each moon name.");



            // Custom scrap settings
            nutSlayerLives = customAssetsConfig.Bind("NutSlayer", "Lives", 5, "If hp reaches zero or below, decrement lives and reset hp until 0 lives.");
            nutSlayerHp = customAssetsConfig.Bind("NutSlayer", "Hp", 6);
            nutSlayerMovementSpeed = customAssetsConfig.Bind("NutSlayer", "Speed?", 9.5f);
            nutSlayerImmortal = customAssetsConfig.Bind("NutSlayer", "Immortal?", true);
            onlyPlayersAttackSlayer = customAssetsConfig.Bind("NutSlayer", "Only players can attack NutSlayer?", false, "Does nothing if Nutslayer is immortal.");
            grabbableTurret.minValue = customAssetsConfig.Bind("Grabbable Landmine", "Min value", 50).Value;
            grabbableTurret.maxValue = customAssetsConfig.Bind("Grabbable Landmine", "Max value", 75).Value;
            grabbableLandmine.minValue = customAssetsConfig.Bind("Grabbable Turret", "Min value", 100).Value;
            grabbableLandmine.maxValue = customAssetsConfig.Bind("Grabbable Turret", "Max value", 150).Value;
            slayerShotgunMinValue = customAssetsConfig.Bind("Slayer Shotgun", "Min value", 200);
            slayerShotgunMaxValue = customAssetsConfig.Bind("Slayer Shotgun", "Max value", 300);

            // Weather settings
            useWeatherMultipliers = weatherConfig.Bind("_Weather Settings", "Enable weather multipliers?", true, "'false'= Disable all weather multipliers     'true'= Enable weather multipliers");
            randomizeWeatherMultipliers = weatherConfig.Bind("_Weather Settings", "Weather multiplier randomness?", false, "'false'= disable     'true'= enable");
            enableTerminalText = weatherConfig.Bind("_Weather Settings", "Enable terminal text?", true);

            weatherRandomRandomMinInclusive = weatherConfig.Bind("_Weather Random Multipliers", "Min Inclusive", 0.9f, "Lower bound of random value");
            weatherRandomRandomMaxInclusive = weatherConfig.Bind("_Weather Random Multipliers", "Max Inclusive", 1.2f, "Upper bound of random value");

            Weather createWeatherSettings(Weather weather)
            {
                string configHeader = "(" + weather.weatherType.ToString() + ") Weather multipliers";

                float valueMultiplierSetting = weatherConfig.Bind(configHeader, "Scrap Value Multiplier", weather.scrapValueMultiplier, "Multiply Scrap value for " + weather.weatherType.ToString()).Value;
                float amountMultiplierSetting = weatherConfig.Bind(configHeader, "Scrap Amount Multiplier", weather.scrapAmountMultiplier, "Multiply Scrap amount for " + weather.weatherType.ToString()).Value;
                float weatherAdditives = weatherConfig.Bind(configHeader, "Difficulty Additive", weather.weatherAdditive, "Difficulty additive for " + weather.weatherType.ToString()).Value;

                return new Weather(weather.weatherType, valueMultiplierSetting, amountMultiplierSetting, weatherAdditives);
            }

            noneMultiplier = createWeatherSettings(new Weather(LevelWeatherType.None, 1.00f, 1.00f, 0.0f));
            dustCloudMultiplier = createWeatherSettings(new Weather(LevelWeatherType.DustClouds, 1.05f, 1.00f, 2.0f));
            rainyMultiplier = createWeatherSettings(new Weather(LevelWeatherType.Rainy, 1.05f, 1.00f, 2.0f));
            stormyMultiplier = createWeatherSettings(new Weather(LevelWeatherType.Stormy, 1.35f, 1.20f, 4.0f));
            foggyMultiplier = createWeatherSettings(new Weather(LevelWeatherType.Foggy, 1.15f, 1.10f, 4.0f));
            floodedMultiplier = createWeatherSettings(new Weather(LevelWeatherType.Flooded, 1.25f, 1.15f, 7.0f));
            eclipsedMultiplier = createWeatherSettings(new Weather(LevelWeatherType.Eclipsed, 1.35f, 1.20f, 7.0f));
            weatherAdditives = new Dictionary<LevelWeatherType, Weather>
            {
                { LevelWeatherType.None, noneMultiplier },
                { LevelWeatherType.Rainy, rainyMultiplier },
                { LevelWeatherType.DustClouds, dustCloudMultiplier },
                { LevelWeatherType.Flooded, floodedMultiplier },
                { LevelWeatherType.Foggy, foggyMultiplier },
                { LevelWeatherType.Stormy, stormyMultiplier },
                { LevelWeatherType.Eclipsed, eclipsedMultiplier }
            };

            /*
            weatherAdditives = new Dictionary<LevelWeatherType, float>()
            {
                { LevelWeatherType.None, difficultyConfig.Bind("Difficulty Scaling", "None weather difficulty", 0.0f, "Difficulty added for playing on None weather").Value },
                { LevelWeatherType.Rainy, difficultyConfig.Bind("Difficulty Scaling", "Rainy weather difficulty", 2.0f, "Difficulty added for playing on Rainy weather").Value },
                { LevelWeatherType.DustClouds, difficultyConfig.Bind("Difficulty Scaling", "DustClouds weather difficulty", 2.0f, "Difficulty added for playing on DustClouds weather").Value },
                { LevelWeatherType.Flooded, difficultyConfig.Bind("Difficulty Scaling", "Flooded weather difficulty", 4.0f, "Difficulty added for playing on Flooded weather").Value },
                { LevelWeatherType.Foggy, difficultyConfig.Bind("Difficulty Scaling", "Foggy weather difficulty", 4.0f, "Difficulty added for playing on Foggy weather").Value },
                { LevelWeatherType.Stormy, difficultyConfig.Bind("Difficulty Scaling", "Stormy weather difficulty", 7.0f, "Difficulty added for playing on Stormy weather").Value },
                { LevelWeatherType.Eclipsed, difficultyConfig.Bind("Difficulty Scaling", "Eclipsed weather difficulty", 7.0f, "Difficulty added for playing on Eclipsed weather").Value },
            };*/

            // UI Settings
            UIKey = uiConfig.Bind("UI Options (Color)", "Toggle UI Key", "K");
            color = uiConfig.Bind("UI Options (Color)", "UI Color Hex", "00A000", "Color hex for UI elements.");
            uiColorReduction = uiConfig.Bind("UI Options (Color)", "UI Color Reduction Factor", 0.6275f, "Changes the color of the UI element when not active (0-1).");
            colorArrows = uiConfig.Bind("UI Options (Color)", "UI Arrow Color Hex", "00A000", "Color hex for UI arrows.");
            colorArrowsIncrease = uiConfig.Bind("UI Options (Color)", "UI Arrow Color Amplification", 255f / 160f, "Mutliplies the color by this number when UI arrows are active.");
            colorText = uiConfig.Bind("UI Options (Color)", "UI Text Color Hex", "00FF00", "Color hex for UI text.");
            
            colorInsane = uiConfig.Bind("UI Options (Color)", "Insane Event UI Color Hex", "8B008B", "Color hex for insane event type. This only affects the category name color, not events itself.");
            colorVeryBad = uiConfig.Bind("UI Options (Color)", "Very Bad Event UI Color Hex", "800000", "Color hex for very bad event type. This only affects the category name color, not events itself.");
            colorBad = uiConfig.Bind("UI Options (Color)", "Bad Event UI Color Hex", "FF0000", "Color hex for bad event type. This only affects the category name color, not events itself.");
            colorNeutral = uiConfig.Bind("UI Options (Color)", "Neutral Event UI Color Hex", "FFFFFF", "Color hex for neutral event type. This only affects the category name color, not events itself.");
            colorGood = uiConfig.Bind("UI Options (Color)", "Good Event UI Color Hex", "008000", "Color hex for good event type. This only affects the category name color, not events itself.");
            colorVeryGood = uiConfig.Bind("UI Options (Color)", "Very Good Event UI Color Hex", "00FF00", "Color hex for very good event type. This only affects the category name color, not events itself.");
            colorRare = uiConfig.Bind("UI Options (Color)", "Rare Event UI Color Hex", "00FFFF", "Color hex for rare event type. This only affects the category name color, not events itself.");
            colorRemove = uiConfig.Bind("UI Options (Color)", "Remove Event UI Color Hex", "008000", "Color hex for remove event type. This only affects the category name color, not events itself.");

            //menuColor = uiConfig.Bind("UI Options", "UI Menu Color Hex", "000000", "Color hex for UI menu background.");
            //menuTransparency = uiConfig.Bind("UI Options", "UI Menu Transparency", 0.498f, "Transparency for UI menu background. (0-1)");

            NormaliseScrapValueDisplay = uiConfig.Bind("UI Options", "Normalize scrap value display number?", true, "In game default value is 0.4, having this set to true will multiply the 'displayed value' by 2.5 so it looks normal.");
            EnableUI = uiConfig.Bind("UI Options", "Enable UI?", true);
            ShowUILetterBox = uiConfig.Bind("UI Options", "Display UI Letter Box?", true);
            ShowExtraProperties = uiConfig.Bind("UI Options", "Display extra properties", true, "Display extra properties on UI such as scrap value and amount multipliers.");
            PopUpUI = uiConfig.Bind("UI Options", "PopUp UI?", true, "Will the UI popup whenever you start the day?");
            UITime = uiConfig.Bind("UI Options", "PopUp UI time.", 45.0f, "UI popup time");
            scrollSpeed = uiConfig.Bind("UI Options", "Scroll speed", 1.0f, "Multiplier speed on scrolling with arrows.");
            DisplayUIAfterShipLeaves = uiConfig.Bind("UI Options", "Display UI after ship leaves?", false, "Will only display event's after ship has left.");
            DisplayExtraPropertiesAfterShipLeaves = uiConfig.Bind("UI Options", "Display extra properties on UI after ship leaves?", true, "This will show Event Type raritys for next day and difficulty info.");
            displayEvents = uiConfig.Bind("UI Options", "Display events?", true, "Having this set to false wont show events in the UI.");
            showEventsInChat = uiConfig.Bind("UI Options", "Will Minus display events in chat?", false);
            uiScaleX = uiConfig.Bind("UI Options", "UI Scale X", 1.0f, "Scale for UI on the X axis. Do not modify this unless you know what you are doing.");
            uiScaleY = uiConfig.Bind("UI Options", "UI Scale Y", 1.0f, "Scale for UI on the Y axis. Do not modify this unless you know what you are doing.");
            uiScaleZ = uiConfig.Bind("UI Options", "UI Scale Z", 1.0f, "Scale for UI on the Z axis. Do not modify this unless you know what you are doing.");
            uiPosX = uiConfig.Bind("UI Options", "UI Position X Offset", 0.0f, "Offset of UI on the X axis. Do not modify this unless you know what you are doing.");
            uiPosY = uiConfig.Bind("UI Options", "UI Position Y Offset", 0.0f, "Offset of UI on the Y axis. Do not modify this unless you know what you are doing.");
            uiPosZ = uiConfig.Bind("UI Options", "UI Position Z Offset", 0.0f, "Offset of UI on the Z axis. Do not modify this unless you know what you are doing.");
            uiRotX = uiConfig.Bind("UI Options", "UI Rotation X", 0.0f, "Rotation of UI on the X axis. Do not modify this unless you know what you are doing.");
            uiRotY = uiConfig.Bind("UI Options", "UI Rotation Y", 0.0f, "Rotation of UI on the Y axis. Do not modify this unless you know what you are doing.");
            uiRotZ = uiConfig.Bind("UI Options", "UI Rotation Z", 0.0f, "Rotation of UI on the Z axis. Do not modify this unless you know what you are doing.");

            //Core Properties
            enableCustomEvents = CorePropertiesConfig.Bind("Custom Events", "Enable Custom Events?", true, "Enables custom events to be loaded from the custom events folder.");
            ExtraLogging = CorePropertiesConfig.Bind("Debugging", "Enable Extra Logging?", false, "Enables extra logging for debugging purposes.");
            SilenceEnum = CorePropertiesConfig.Bind("Debugging", "Silence Enum Warnings?", true, "Silences warnings about potentially mismatched enums");
            SilencePrefab = CorePropertiesConfig.Bind("Debugging", "Silence Prefab Warnings?", true, "Silences warnings about potentially missing prefabs");
            GetMethods = CorePropertiesConfig.Bind("Debugging", "Silence Get Method Warnings?", true, "Silences warnings about missing enemies and items from mods not installed.");
            DisableAllEvents = CorePropertiesConfig.Bind("Events Features", "Disable all events?", false, "Setting this to true will disable all events from spawning. This forces zero events.");
            GlobalEventFilter = CorePropertiesConfig.Bind("Events Features", "What categories of events should be allowed to roll?", EventFilterTypes.All, "This selects what category of events should spawn. The none value is a placeholder and used for programming purposes and will not do anything. Modded Events: All events that depend on external mods for their content.\n\nVanilla Events: Events that run as-is without the need of external content.\n\nExternal Events: Category for developers for external mods.\n\nCustom Events: Category for Custom Events system.\n\nNeutral Events: Events that don't necessarily help or not help. They just kinda are neutral.\n\nGimmick Events: Events that center around a gimmick.\n\nEconomy Events: Economy focused events.\n\nEnemy Events: Events that focus on spawning enemies.\n\nScrap Events: Scrap focused events.\n\nWeather Events: Weather focused events.\n\nHazard Events Hazard-focused events.\n\nMisc Events: Events that do misc functions.\n\nKeep in mind, events can have multiple filters and even if one gets filtered out, it will remove that event.");
            enableProfiles = CorePropertiesConfig.Bind("Profiles", "Enable Profiles?", false, "Enable Profiles? If this is enabled, you will be able to specify your own profiles for events.");
            profileListsToCheck = CorePropertiesConfig.Bind("Profiles", "Profile List(s) To Check", "", "Enter the names of each profile you wish to check against. These can be found in the Profiles Folder. Each profile folder file should have event names or alias on its own line.");

            dontHandlePower = CorePropertiesConfig.Bind("Mod Compatibility", "Experimental Dont Handle Power?", false, "If you wish to let other mods handle power levels, enable this. Some settings may affect this.");
            dontHandleSpawnCurves = CorePropertiesConfig.Bind("Mod Compatibility", "Experimental Dont Handle Spawn Chance?", false, "If you wish to let other mods handle spawn curves, enable this. Some settings may affect this.");
            AffectPropertiesOutOfEvents = CorePropertiesConfig.Bind("Mod Compatibility", "Let Brutal handle properties outside of events?", true, "Disable this if you wish to let Brutal not handle any propeties outside of events.");
            deferWeatherToMods = CorePropertiesConfig.Bind("Mod Compatibility", "Defer Weather To Weather ToolKit Mod?", false, "If you wish to let other mods handle Brutal's weather setting effects, enable this. This has no effect on custom events as those use weather toolkit by default.");
            enforceEscapeModChecks = CorePropertiesConfig.Bind("Mod Compatibility", "Enforce Escape Mod Checks?", true, "If you don't have any enemy escape mods (Starlancer AI, for example) installed, should Brutal modify spawning of certain events to prevent improper enemy AI behaviour? Disable this if you wish to run events without the safety check.");
            
            enableSpecialEvents = CorePropertiesConfig.Bind("Events Features", "Enable Special Events?", false, "Enables special events to be loaded.");
            enableBetaEvents = CorePropertiesConfig.Bind("Events Features", "Enable Beta Events?", false, "Enables beta events to be loaded. These events are untested and may be very buggy, use at your own risk.");
            transmutationBlacklist = CorePropertiesConfig.Bind("Events Features", "Transmutation Blacklist", "", "Blacklist items here to prevent them from being used in scrap transmutation. Uses itemProperties.itemName Component Name.");
            handleScanCommand = CorePropertiesConfig.Bind("Mod Compatibility", "Let Brutal handle the SCAN command?", true, "If enabled, Brutal will handle the scan command with accurate scrap values to its modifiers. If you have other mods that handle this feature, disable it. Please note, if disabled, the scan command will not show the proper values for scrap value.");
            speedrunMode = CorePropertiesConfig.Bind("Events Features", "Enable Speedrun Mode?", false, "If enabled, Brutal will adjust certain events and features to be suited for speedrunning. I recommend keeping this off unless you are actively speedrunning the game.");
            EventChanceGlobal = getScale(CorePropertiesConfig.Bind("Events Features", "Chance of Events Occurring", "100, 0.0, 100, 100", "Chance of events occurring per day. " + scaleDescription).Value);
            InitTimePopUp = CorePropertiesConfig.Bind("Events Features", "Initial Time PopUp", 5.0f, "Time of initial popup of tips.");
            timeBetweenTips = CorePropertiesConfig.Bind("Events Features", "Time between tips", 5.0f, "Time in between tips messages in seconds.");
            
            //Randomizer
            
            EnableRandomizer = CorePropertiesConfig.Bind("Randomizer", "Enable Randomizer?", false, "Should the randomizer be enabled?");
            RandomSeed = CorePropertiesConfig.Bind("Randomizer", "Random Seed", 0, "Seed for the randomizer. If the value is set to 0, it will always randomize. Otherwise, will use any seed you choose.");

            WhenRandomize = CorePropertiesConfig.Bind("Randomizer", "When to Randomize?", RandomizeFlags.QuotaFulfill, "When should the randomizer be triggered?");
            
            RandomizeWeight = CorePropertiesConfig.Bind("Randomizer", "Randomize Event Weights?", false, "If enabled, event weights will be randomized every time depending on the settings of the randomizer.");
            RandomizeWeightMin = getScale(CorePropertiesConfig.Bind("Randomizer", "Randomize Event Weights Min", "1, 0.0, 1, 1", "Minimum weight for randomization." + scaleDescription).Value);
            RandomizeWeightMax = getScale(CorePropertiesConfig.Bind("Randomizer", "Randomize Event Weights Max", "100, 0.0, 100, 100", "Maximum weight for randomization." + scaleDescription).Value);
            
            RandomizeFactory = CorePropertiesConfig.Bind("Randomizer", "Randomize Factory Size?", false, "If enabled, factory size will be randomized every time depending on the settings of the randomizer.");
            RandomizeFactoryMin = getScale(CorePropertiesConfig.Bind("Randomizer", "Randomize Factory Size Min", "1, 0.0, 1, 1", "Minimum factory size for randomization." + scaleDescription).Value);
            RandomizeFactoryMax = getScale(CorePropertiesConfig.Bind("Randomizer", "Randomize Factory Size Max", "3, 0.0, 3, 3", "Maximum factory size for randomization." + scaleDescription).Value);
            
            RandomizeScrapValue = CorePropertiesConfig.Bind("Randomizer", "Randomize Scrap Value?", false, "If enabled, scrap value will be randomized every time depending on the settings of the randomizer.");
            RandomizeScrapValueMin = getScale(CorePropertiesConfig.Bind("Randomizer", "Randomize Scrap Value Min", "0.5, 0.5, 0.5, 0.5", "Minimum scrap value for randomization." + scaleDescription).Value);
            RandomizeScrapValueMax = getScale(CorePropertiesConfig.Bind("Randomizer", "Randomize Scrap Value Max", "3, 0.0, 3, 3", "Maximum scrap value for randomization." + scaleDescription).Value);
            
            RandomizeScrapAmount = CorePropertiesConfig.Bind("Randomizer", "Randomize Scrap Amount?", false, "If enabled, scrap amount will be randomized every time depending on the settings of the randomizer.");
            RandomizeScrapAmountMin = getScale(CorePropertiesConfig.Bind("Randomizer", "Randomize Scrap Amount Min", "0.5, 0.5, 0.5, 0.5", "Minimum scrap amount for randomization." + scaleDescription).Value);
            RandomizeScrapAmountMax = getScale(CorePropertiesConfig.Bind("Randomizer", "Randomize Scrap Amount Max", "3, 0.0, 3, 3", "Maximum scrap amount for randomization." + scaleDescription).Value);

            RandomizeEnemyHP = CorePropertiesConfig.Bind("Randomizer", "Randomize Enemy HP?", false, "If enabled, enemy HP will be randomized every time depending on the settings of the randomizer.");
            RandomizeEnemyHPMin = getScale(CorePropertiesConfig.Bind("Randomizer", "Randomize Enemy HP Min", "0, 0.0, 0, 0", "Minimum enemy HP added for randomization." + scaleDescription).Value);
            RandomizeEnemyHPMax = getScale(CorePropertiesConfig.Bind("Randomizer", "Randomize Enemy HP Max", "3, 0.0, 3, 3", "Maximum enemy HP added for randomization." + scaleDescription).Value);

            RandomizeSpawnChanceInside = CorePropertiesConfig.Bind("Randomizer", "Randomize Inside Spawn Chance?", false, "If enabled, inside spawn chance will be randomized every time depending on the settings of the randomizer.");
            RandomizeSpawnChanceInsideMin = getScale(CorePropertiesConfig.Bind("Randomizer", "Randomize Inside Spawn Chance Min", "0.0, 0.0, 0.0, 0.0", "Minimum inside spawn chance added for randomization." + scaleDescription).Value);
            RandomizeSpawnChanceInsideMax = getScale(CorePropertiesConfig.Bind("Randomizer", "Randomize Inside Spawn Chance Max", "3, 0.0, 3, 3", "Maximum inside spawn chance added for randomization." + scaleDescription).Value);

            RandomizeSpawnChanceOutside = CorePropertiesConfig.Bind("Randomizer", "Randomize Outside Spawn Chance?", false, "If enabled, outside spawn chance will be randomized every time depending on the settings of the randomizer.");
            RandomizeSpawnChanceOutsideMin = getScale(CorePropertiesConfig.Bind("Randomizer", "Randomize Outside Spawn Chance Min", "0.0, 0.0, 0.0, 0.0", "Minimum outside spawn chance added for randomization." + scaleDescription).Value);
            RandomizeSpawnChanceOutsideMax = getScale(CorePropertiesConfig.Bind("Randomizer", "Randomize Outside Spawn Chance Max", "3, 0.0, 3, 3", "Maximum outside spawn chance added for randomization." + scaleDescription).Value);

            RandomizeSpawnChance = CorePropertiesConfig.Bind("Randomizer", "Randomize Spawn Chance?", false, "If enabled, spawn chance will be randomized every time depending on the settings of the randomizer.");
            RandomizeSpawnChanceMin = getScale(CorePropertiesConfig.Bind("Randomizer", "Randomize Spawn Chance Min", "0, 0.0, 0, 0", "Minimum spawn chance for randomization." + scaleDescription).Value);
            RandomizeSpawnChanceMax = getScale(CorePropertiesConfig.Bind("Randomizer", "Randomize Spawn Chance Max", "3, 0.0, 3, 3", "Maximum spawn chance for randomization." + scaleDescription).Value);

            RandomizeSpawnCap = CorePropertiesConfig.Bind("Randomizer", "Randomize Spawn Cap?", false, "If enabled, spawn Cap will be randomized every time depending on the settings of the randomizer.");
            RandomizeSpawnCapMin = getScale(CorePropertiesConfig.Bind("Randomizer", "Randomize Spawn Cap Min", "0, 0.0, 0, 0", "Minimum spawn Cap for randomization." + scaleDescription).Value);
            RandomizeSpawnCapMax = getScale(CorePropertiesConfig.Bind("Randomizer", "Randomize Spawn Cap Max", "3, 0.0, 3, 3", "Maximum spawn Cap for randomization." + scaleDescription).Value);

            RandomizeInsidePower = CorePropertiesConfig.Bind("Randomizer", "Randomize Inside Power?", false, "If enabled, inside power will be randomized every time depending on the settings of the randomizer.");
            RandomizeInsidePowerMin = getScale(CorePropertiesConfig.Bind("Randomizer", "Randomize Inside Power Min", "0, 0.0, 0, 0", "Minimum inside power added for randomization." + scaleDescription).Value);
            RandomizeInsidePowerMax = getScale(CorePropertiesConfig.Bind("Randomizer", "Randomize Inside Power Max", "3, 0.0, 3, 3", "Maximum inside power added for randomization." + scaleDescription).Value);

            RandomizeOutsidePower = CorePropertiesConfig.Bind("Randomizer", "Randomize Outside Power?", false, "If enabled, outside power will be randomized every time depending on the settings of the randomizer.");
            RandomizeOutsidePowerMin = getScale(CorePropertiesConfig.Bind("Randomizer", "Randomize Outside Power Min", "0, 0.0, 0, 0", "Minimum outside power added for randomization." + scaleDescription).Value);
            RandomizeOutsidePowerMax = getScale(CorePropertiesConfig.Bind("Randomizer", "Randomize Outside Power Max", "3, 0.0, 3, 3", "Maximum outside power added for randomization." + scaleDescription).Value);


            //Custom Events Folder
            try
            {
                if (!System.IO.Directory.Exists(customEventsFolder))
                {
                    System.IO.Directory.CreateDirectory(customEventsFolder);
                }
            }
            catch (Exception e)
            {
                Log.LogWarning("Failed to create custom events folder: " + e.Message);
            }

            //Profile Folder
            //Custom Events Folder
            try
            {
                if (!System.IO.Directory.Exists(profileFolder))
                {
                    System.IO.Directory.CreateDirectory(profileFolder);

                    File.WriteAllText(Path.Combine(profileFolder, "BCM_Classic.txt"), "AllWeather\nAntiCoilhead\nArachnophobia\nBaboonHorde\nBadProduce\nBees\nBigBonus\nBigDelivery\nBirds\nBlackFriday\nBonus\nBounty\nBracken\nBugHorde\nButlers\nCoilhead\nDentures\nDogs\nEarlyShip\nFacilityGhost\nFlowerSnake\nForestGiant\nFragileEnemies\nFullAccess\nGloomy\nGoldenBars\nGoldenFacility\nGrabbableLandmines\nGrabbableTurrets\nHeavyRain\nHell\nHigherScrapValue\nHoardingBugs\nHolidaySeason\nHonk\nInsideBees\nJester\nKamikazieBugs\nLandmines\nLateShip\nLeaflessBrownTrees\nLeaflessTrees\nLittleGirl\nLizard\nLocusts\nMasked\nMoreExits\nMoreScrap\nNoBaboons\nNoBracken\nNoButlers\nNoCoilhead\nNoDogs\nNoGhosts\nNoGiants\nNoHoardingBugs\nNoJester\nNoLandmines\nNoLizards\nNoMasks\nNoNutcracker\nNoOldBird\nNoSlimes\nNoSnareFleas\nNoSpiders\nNoSpikeTraps\nNoThumpers\nNoTurrets\nNoWorm\nNothing\nNutSlayer\nNutcracker\nOldBirds\nOutsideLandmines\nOutsideTurrets\nPickles\nPlentyOutsideScrap\nRaining\nRealityShift\nSafeOutside\nScarceOutsideScrap\nScrapGalore\nShipmentFees\nSlimes\nSmallDelivery\nSmallerMap\nSnareFleas\nSpiders\nSpikeTraps\nStrongEnemies\nThumpers\nTransmuteScrapBig\nTransmuteScrapSmall\nTrees\nTurrets\nWarzone\nWorms");

                    File.WriteAllText(Path.Combine(profileFolder, "BCME.txt"), "AllSlayers\nAllWeather\nAntiCoilhead\nArachnophobia\nBaboonHorde\nBadDice\nBadProduce\nBarbers\nBees\nBigBonus\nBigDelivery\nBirds\nBlackFriday\nBonus\nBounty\nBracken\nBugHorde\nButlers\nCityOfGold\nCleaners\nClock\nCoilhead\nControlPad\nDentures\nDice\nDogs\nDoorCircuitFailure\nDoorFailure\nDoorOverdriveEv\nDustpans\nDweller\nEarlyShip\nFacilityGhost\nFlashLightsFailure\nFlowerSnake\nFootball\nFootballScrap\nForestGiant\nFragileEnemies\nFullAccess\nGarbageLid\nGiantShowdown\nGloomy\nGoldenBars\nGoldenFacility\nGrabbableLandmines\nGrabbableTurrets\nHeavyRain\nHell\nHerobrine\nHigherScrapValue\nHoardingBugs\nHolidaySeason\nHonk\nImmortalSnail\nInsideBees\nItemChargerFailure\nJester\nJetpackFailure\nKamikazieBugs\nLandmines\nLateShip\nLeaflessBrownTrees\nLeaflessTrees\nLeverFailure\nLittleGirl\nLizard\nLockers\nLocusts\nMantiToilSlayer\nMantitoil\nManualCameraFailure\nMasked\nMeteors\nMobileTurrets\nMoreExits\nMoreScrap\nNoBaboons\nNoBracken\nNoButlers\nNoCoilhead\nNoDogs\nNoFiend\nNoGhosts\nNoGiants\nNoHoardingBugs\nNoImmortalSnails\nNoJester\nNoLandmines\nNoLizards\nNoLockers\nNoMantiToilSlayer\nNoMantitoil\nNoMasks\nNoNutcracker\nNoOldBird\nNoPeepers\nNoShyGuy\nNoSlayers\nNoSlimes\nNoSnareFleas\nNoSpiders\nNoThumpers\nNoToilSlayer\nNoTurrets\nNoWorm\nNothing\nNutSlayer\nNutSlayersMore\nNutcracker\nOldBirds\nOutsideLandmines\nOutsideTurrets\nPeepers\nPickles\nPlasticCup\nPlentyOutsideScrap\nRaining\nRealityShift\nRollingGiants\nRoomba\nSafeOutside\nScarceOutsideScrap\nScrapGalore\nShipCoreFailure\nShipLightsFailure\nShipmentFees\nShockwaveDrones\nShrimp\nShyGuy\nSirenHead\nSlenderMan\nSlimes\nSmallDelivery\nSmallerMap\nSnareFleas\nSpiders\nSpikeTraps\nStrongEnemies\nSussyPaintings\nTakeyGokuBracken\nTargetingFailureEvent\nTeleporterFailure\nTerminalFailure\nTheFiend\nThumpers\nToilHead\nToilSlayer\nToiletPaper\nTrain\nTransmuteScrapBig\nTransmuteScrapSmall\nTrees\nTurrets\nTurretsEverywhere\nWalkers\nWalkieFailure\nWarzone\nWelcomeToTheFactory\nWorms\nZedDog");
                }
            }
            catch (Exception e)
            {
                Log.LogWarning("Failed to create profile folder: " + e.Message);
            }

            //Leftover from "Streamer Events" feature, non-functional
            /*   EnableStreamerEvents = extensiveSettingsConfig.Bind("Extra Options", "Enable Streamer events?", true, "Enables streamer specific events");*/


            // Event settings
            void RegisterEvents(ConfigFile toConfig, List<MEvent> events)
            {

                // Event settings
                foreach (MEvent e in events)
                {
                    eventWeights.Add(toConfig.Bind(e.Name(), "Custom Weight", e.Weight, "If you want to use custom weights change 'Use custom weights'? setting in '__Event Settings' to true."));
                    eventDescriptions.Add(ListToDescriptions(toConfig.Bind(e.Name(), "Descriptions", StringsToList(e.Descriptions, "|"), "Seperated by |").Value));
                    eventColorHexes.Add(toConfig.Bind(e.Name(), "Color Hex", e.ColorHex));
                    eventTypes.Add(toConfig.Bind(e.Name(), "Event Type", e.Type));
                    eventCategories.Add(toConfig.Bind(e.Name(), "Event Categories", e.Category, "Setting this chooses the categories the event belongs to."));

                    showTip.Add(toConfig.Bind(e.Name(), "Show Tip?", e.showTip, "Setting this to true will show tips."));
                    TipsTitles.Add(ListToDescriptions(toConfig.Bind(e.Name(), "Tip Titles", StringsToList(e.TipTitle, "|"), "Seperated by |").Value));
                    TipsList.Add(ListToDescriptions(toConfig.Bind(e.Name(), "Tip Messages", StringsToList(e.TipMessages, "|"), "Seperated by |").Value));
                    TipIsWarning.Add(toConfig.Bind(e.Name(), "Is Tip A Warning?", e.isWarning, "Setting this to true will make it appear as an red warning. If false, will appear yellow."));
                    eventEnables.Add(toConfig.Bind(e.Name(), "Event Enabled?", e.Enabled, "Setting this to false will stop the event from occuring.")); // Normal event

                    // Make scale list
                    Dictionary<ScaleType, Scale> scales = new Dictionary<ScaleType, Scale>();
                    foreach (KeyValuePair<ScaleType, Scale> obj in e.ScaleList)
                    {
                        scales.Add(obj.Key, getScale(toConfig.Bind(e.Name(), obj.Key.ToString(), GetStringFromScale(obj.Value), ScaleInfoList[obj.Key] + "   " + scaleDescription).Value));
                    }
                    eventScales.Add(scales);

                    // EventsToRemove and EventsToSpawnWith and Moon Blacklist
                    eventsToRemove.Add(ListToStrings(toConfig.Bind(e.Name(), "Events To Remove", StringsToList(e.EventsToRemove, ", "), "Will prevent said event(s) from occuring.").Value));
                    eventsToSpawnWith.Add(ListToStrings(toConfig.Bind(e.Name(), "Events To Spawn With", StringsToList(e.EventsToSpawnWith, ", "), "Will spawn said events(s).").Value));
                    eventAliases.Add(ListToStrings(toConfig.Bind(e.Name(), "Event Aliases", StringsToList(e.Aliases, ", "), "Seperate by comma for each alias. Aliases are another name that can be used when forcing events. Aliases are case-insensitive. To prevent potential errors, do not use the same alias on multiple events.").Value));
                    moonMode.Add(toConfig.Bind(e.Name(), "Whitelist Mode?", e.MoonMode, "Which list should be used? Please note that if you are using the Whitelist mode, it must have at least one entry."));
                    alwaysForced.Add(toConfig.Bind(e.Name(), "Always Force?", e.AlwaysForced, "Forces the moon on every moon that its blacklist or whitelist allows it to spawn on."));
                    eventSpecial.Add(toConfig.Bind(e.Name(), "Special Event?", e.isSpecialEvent, "Special events require Enable Special Events to be enabled."));
                    eventBeta.Add(toConfig.Bind(e.Name(), "Beta Event?", e.isBetaEvent, "Beta events require Enable Beta Events to be enabled."));

                    moonBlacklist.Add(ListToStrings(toConfig.Bind(e.Name(), "Moons To Not Spawn On", StringsToList(e.Blacklist, ", "), "Event will not spawn on these moons. Seperate by comma for each moon name. List must be populated").Value));
                    moonWhitelist.Add(ListToStrings(toConfig.Bind(e.Name(), "Moons To Spawn Only On", StringsToList(e.Whitelist, ", "), "Event will only spawn on these moons. Seperate by comma for each moon name. List must be populated.").Value));

                    // Monster events
                    List<MonsterEvent> newMonsterEvents = new List<MonsterEvent>();
                    for (int i = 0; i < e.monstersToSpawn.Count; i++)
                    {
                        newMonsterEvents.Add(new MonsterEvent(
                            toConfig.Bind(e.Name(), $"Enemy {i} Name", e.monstersToSpawn[i].enemy.name, "Inputting an invalid enemy name will cause it to return an empty enemyType").Value,
                            getScale(toConfig.Bind(e.Name(), $"{e.monstersToSpawn[i].enemy.name} {ScaleType.InsideEnemyRarity}", GetStringFromScale(e.monstersToSpawn[i].insideSpawnRarity), $"{ScaleInfoList[ScaleType.InsideEnemyRarity]}   {scaleDescription}").Value),
                            getScale(toConfig.Bind(e.Name(), $"{e.monstersToSpawn[i].enemy.name} {ScaleType.OutsideEnemyRarity}", GetStringFromScale(e.monstersToSpawn[i].outsideSpawnRarity), $"{ScaleInfoList[ScaleType.OutsideEnemyRarity]}   {scaleDescription}").Value),
                            getScale(toConfig.Bind(e.Name(), $"{e.monstersToSpawn[i].enemy.name} {ScaleType.MinInsideEnemy}", GetStringFromScale(e.monstersToSpawn[i].minInside), $"{ScaleInfoList[ScaleType.MinInsideEnemy]}   {scaleDescription}").Value),
                            getScale(toConfig.Bind(e.Name(), $"{e.monstersToSpawn[i].enemy.name} {ScaleType.MaxInsideEnemy}", GetStringFromScale(e.monstersToSpawn[i].maxInside), $"{ScaleInfoList[ScaleType.MaxInsideEnemy]}   {scaleDescription}").Value),
                            getScale(toConfig.Bind(e.Name(), $"{e.monstersToSpawn[i].enemy.name} {ScaleType.MinOutsideEnemy}", GetStringFromScale(e.monstersToSpawn[i].minOutside), $"{ScaleInfoList[ScaleType.MinOutsideEnemy]}   {scaleDescription}").Value),
                            getScale(toConfig.Bind(e.Name(), $"{e.monstersToSpawn[i].enemy.name} {ScaleType.MaxOutsideEnemy}", GetStringFromScale(e.monstersToSpawn[i].maxOutside), $"{ScaleInfoList[ScaleType.MaxOutsideEnemy]}   {scaleDescription}").Value)
                        ));
                    }
                    monsterEvents.Add(newMonsterEvents);

                    // Scrap transmutation events
                    Scale amount = new Scale(0.0f, 0.0f, 0.0f, 0.0f);
                    if (e.scrapTransmutationEvent.items.Length > 0) amount = getScale(toConfig.Bind(e.Name(), "Percentage", GetStringFromScale(e.scrapTransmutationEvent.amount), $"{ScaleInfoList[ScaleType.Percentage]}   {scaleDescription}").Value);
                    SpawnableItemWithRarity[] newScrapTransmuations = new SpawnableItemWithRarity[e.scrapTransmutationEvent.items.Length];
                    for (int i = 0; i < e.scrapTransmutationEvent.items.Length; i++)
                    {
                        newScrapTransmuations[i] = new SpawnableItemWithRarity(
                            GetItem(toConfig.Bind(e.Name(), $"Scrap {i} name", e.scrapTransmutationEvent.items[i].spawnableItem.name, "Inputting an invalid scrap name will cause it to return an empty item").Value),
                            toConfig.Bind(e.Name(), $"{e.scrapTransmutationEvent.items[i].spawnableItem.name} Rarity", e.scrapTransmutationEvent.items[i].rarity).Value
                        );
                    }
                    transmutationEvents.Add(new ScrapTransmutationEvent(amount, newScrapTransmuations));
                }

            }

            RegisterEvents(eventConfig, EventManager.vanillaEvents);
            RegisterEvents(moddedEventConfig, EventManager.moddedEvents);

            if (enableCustomEvents.Value)
            {
                foreach (string eventFile in System.IO.Directory.GetFiles(customEventsFolder))
                {
                    if (eventFile.EndsWith(".json"))
                    {
                        MEvent cEvent = new GeneralCustomEvent(eventFile);
                        cEvent.Initalize();

                        if (cEvent.Enabled) EventManager.customEvents.Add(cEvent);
                    }
                }
                RegisterEvents(customEventConfig, EventManager.customEvents);
            }

            /*foreach (EventManager.CustomEvents customevent in EventManager.customEventsList)
            {
                foreach (MEvent e in customevent.events)
                {
                    e.Initalize();
                }

                RegisterEvents(customevent.configFile, customevent.events);
                EventManager.customEvents.AddRange(customevent.events);
            }
            EventManager.customEventsList.Clear();*/

            EventManager.events.AddRange(EventManager.vanillaEvents);
            EventManager.events.AddRange(EventManager.moddedEvents);
            EventManager.events.AddRange(EventManager.customEvents);
            //EventManager.events.AddRange(EventManager.ExternalEvents);

            // Specific event settings
            Minus.Handlers.FacilityGhost.actionTimeCooldown = eventConfig.Bind(nameof(FacilityGhost), "Normal Action Time Interval", 15.0f, "How often does it take for the ghost to make a decision?").Value;
            Minus.Handlers.FacilityGhost.ghostCrazyActionInterval = eventConfig.Bind(nameof(FacilityGhost), "Crazy Action Time Interval", 0.1f, "How often does it take for the ghost to make a decision while going crazy?").Value;
            Minus.Handlers.FacilityGhost.ghostCrazyPeriod = eventConfig.Bind(nameof(FacilityGhost), "Crazy Period", 5.0f, "How long will the ghost go crazy for?").Value;
            Minus.Handlers.FacilityGhost.crazyGhostChance = eventConfig.Bind(nameof(FacilityGhost), "Crazy Chance", 0.1f, "Whenever the ghost makes a decision, what is the chance that it will go crazy?").Value;
            Minus.Handlers.FacilityGhost.DoNothingWeight = eventConfig.Bind(nameof(FacilityGhost), "Do Nothing Weight?", 25, "Whenever the ghost makes a decision, what is the weight to do nothing?").Value;
            Minus.Handlers.FacilityGhost.OpenCloseBigDoorsWeight = eventConfig.Bind(nameof(FacilityGhost), "Open and close big doors weight", 20, "Whenever the ghost makes a decision, what is the weight for ghost to open and close big doors?").Value;
            Minus.Handlers.FacilityGhost.MessWithLightsWeight = eventConfig.Bind(nameof(FacilityGhost), "Mess with lights weight", 16, "Whenever the ghost makes a decision, what is the weight to mess with lights?").Value;
            Minus.Handlers.FacilityGhost.MessWithBreakerWeight = eventConfig.Bind(nameof(FacilityGhost), "Mess with breaker weight", 4, "Whenever the ghost makes a decision, what is the weight to mess with the breaker?").Value;
            Minus.Handlers.FacilityGhost.disableTurretsWeight = eventConfig.Bind(nameof(FacilityGhost), "Disable turrets weight?", 5, "Whenever the ghost makes a decision, what is the weight to attempt to disable the turrets?").Value;
            Minus.Handlers.FacilityGhost.disableLandminesWeight = eventConfig.Bind(nameof(FacilityGhost), "Disable landmines weight?", 5, "Whenever the ghost makes a decision, what is the weight to attempt to disable the landmines?").Value;
            Minus.Handlers.FacilityGhost.turretRageWeight = eventConfig.Bind(nameof(FacilityGhost), "Turret rage weight?", 5, "Whenever the ghost makes a decision, what is the weight to attempt to make turrets rage?").Value;
            Minus.Handlers.FacilityGhost.OpenCloseDoorsWeight = eventConfig.Bind(nameof(FacilityGhost), "Open and close normal doors weight", 9, "Whenever the ghost makes a decision, what is the weight to attempt to open and close normal doors.").Value;
            Minus.Handlers.FacilityGhost.lockUnlockDoorsWeight = eventConfig.Bind(nameof(FacilityGhost), "Lock and unlock normal doors weight", 3, "Whenever the ghost makes a decision, what is the weight to attempt to lock and unlock normal doors.").Value;
            Minus.Handlers.FacilityGhost.chanceToOpenCloseDoor = eventConfig.Bind(nameof(FacilityGhost), "Chance to open and close normal doors", 0.3f, "Whenever the ghosts decides to open and close doors, what is the chance for each individual door that it will do that.").Value;
            Minus.Handlers.FacilityGhost.rageTurretsChance = eventConfig.Bind(nameof(FacilityGhost), "Chance to rage a turret", 0.3f, "Whenever the ghosts decides to rage a turret, what is the chance for each individual turret that it will do that.").Value;

            Minus.Handlers.RealityShift.normalScrapWeight = eventConfig.Bind(nameof(RealityShift), "Normal shift weight", 85, "Weight for transforming scrap into some other scrap?").Value;
            Minus.Handlers.RealityShift.grabbableLandmineWeight = eventConfig.Bind(nameof(RealityShift), "Grabbable landmine shift weight", 15, "Weight for transforming scrap into a grabbable landmine?").Value;
            Minus.Handlers.RealityShift.transmuteChance = eventConfig.Bind(nameof(RealityShift), "Chance to transmute", 0.5f, "Chance for transmutation to occur.").Value;
            Minus.Handlers.RealityShift.enemyTeleportChance = eventConfig.Bind(nameof(RealityShift), "Enemy teleport chance", 0.1f, "Chance enemy teleportation to occur when hit.").Value;

            //To Do: MaskDrop event settings here sometime

            DDay.bombardmentInterval = eventConfig.Bind(nameof(Warzone), "Bombardment interval", 100, "The time it takes before each bombardment event.").Value;
            DDay.bombardmentTime = eventConfig.Bind(nameof(Warzone), "Bombardment time", 15, "When a bombardment event occurs, how long will it last?").Value;
            DDay.fireInterval = eventConfig.Bind(nameof(Warzone), "Fire interval", 1, "During a bombardment event how often will it fire?").Value;
            DDay.fireAmount = eventConfig.Bind(nameof(Warzone), "Fire amount", 8, "For every fire interval, how many shot's will it take? This will get scaled higher on bigger maps.").Value;
            DDay.displayWarning = eventConfig.Bind(nameof(Warzone), "Display warning?", true, "Display warning message before bombardment?").Value;
            DDay.volume = eventConfig.Bind(nameof(Warzone), "Siren Volume?", 0.3f, "Volume of the siren? between 0.0 and 1.0").Value;
            ArtilleryShell.speed = eventConfig.Bind(nameof(Warzone), "Artillery shell speed", 100.0f, "How fast does the artillery shell travel?").Value;

            //Minus.Handlers.Mimics.spawnRateScales[0] = getScale(moddedEventConfig.Bind(nameof(Mimics), "Zero Mimics Scale", "0, 0, 0, 0", "Weight Scale of zero mimics spawning   " + scaleDescription).Value);
            //Minus.Handlers.Mimics.spawnRateScales[1] = getScale(moddedEventConfig.Bind(nameof(Mimics), "One Mimic Scale", "0, 0, 0, 0", "Weight Scale of one mimic spawning   " + scaleDescription).Value);
            //Minus.Handlers.Mimics.spawnRateScales[2] = getScale(moddedEventConfig.Bind(nameof(Mimics), "Two Mimics Scale", "0, 0, 0, 0", "Weight Scale of two mimics spawning   " + scaleDescription).Value);
            //Minus.Handlers.Mimics.spawnRateScales[3] = getScale(moddedEventConfig.Bind(nameof(Mimics), "Three Mimics Scale", "80.0, -1.25, 5.0, 80.0", "Weight Scale of three mimics spawning   " + scaleDescription).Value);
            //Minus.Handlers.Mimics.spawnRateScales[4] = getScale(moddedEventConfig.Bind(nameof(Mimics), "Four Mimics Scale", "40.0, -0.5, 10.0, 40.0", "Weight Scale of four mimics spawning   " + scaleDescription).Value);
            //Minus.Handlers.Mimics.spawnRateScales[5] = getScale(moddedEventConfig.Bind(nameof(Mimics), "Maximum Mimics Scale", "10.0, 0.84, 10.0, 60.0", "Weight Scale of maximum mimics spawning   " + scaleDescription).Value);

            // Level properties config
            foreach (SelectableLevel level in StartOfRound.Instance.levels)
            {
                if (level == null) continue;

                Scale minScrapAmount = getScale(levelPropertiesConfig.Bind($"{level.levelID}:{level.name}", "Min scrap amount scale", "1.0, 0.0, 1.0, 1.0", scaleDescription).Value);
                Scale maxScrapAmount = getScale(levelPropertiesConfig.Bind($"{level.levelID}:{level.name}", "Max scrap amount scale", "1.0, 0.0, 1.0, 1.0", scaleDescription).Value);
                Scale minScrapValue = getScale(levelPropertiesConfig.Bind($"{level.levelID}:{level.name}", "Min scrap value scale", "1.0, 0.0, 1.0, 1.0", scaleDescription).Value);
                Scale maxScrapValue = getScale(levelPropertiesConfig.Bind($"{level.levelID}:{level.name}", "Max scrap value scale", "1.0, 0.0, 1.0, 1.0", scaleDescription).Value);

                levelProperties.TryAdd(level.levelID, new LevelProperties(level.levelID, minScrapAmount, maxScrapAmount, minScrapValue, maxScrapValue));
            }

        }

        internal static bool Initalized = false;
        public static void CreateConfig()
        {
            if (Initalized) return;

            // Initalize Events
            foreach (MEvent e in EventManager.vanillaEvents) e.Initalize();
            foreach (MEvent e in EventManager.moddedEvents) e.Initalize();

            // Config
            Initalize();

            // Use config settings
            for (int i = 0; i != EventManager.events.Count; i++)
            {
                EventManager.events[i].Weight = eventWeights[i].Value;
                EventManager.events[i].Descriptions = eventDescriptions[i];
                EventManager.events[i].ColorHex = eventColorHexes[i].Value;
                EventManager.events[i].Type = eventTypes[i].Value;
                EventManager.events[i].Category = eventCategories[i].Value;
                EventManager.events[i].ScaleList = eventScales[i];
                EventManager.events[i].showTip = showTip[i].Value;
                EventManager.events[i].isWarning = TipIsWarning[i].Value;
                EventManager.events[i].TipTitle = TipsTitles[i];
                EventManager.events[i].TipMessages = TipsList[i];
                EventManager.events[i].Enabled = eventEnables[i].Value;
                EventManager.events[i].EventsToRemove = eventsToRemove[i];
                EventManager.events[i].EventsToSpawnWith = eventsToSpawnWith[i];
                EventManager.events[i].Aliases = eventAliases[i];
                EventManager.events[i].MoonMode = moonMode[i].Value;
                EventManager.events[i].Blacklist = moonBlacklist[i];
                EventManager.events[i].Whitelist = moonWhitelist[i];
                EventManager.events[i].AlwaysForced = alwaysForced[i].Value;
                EventManager.events[i].isSpecialEvent = eventSpecial[i].Value;
                EventManager.events[i].isBetaEvent = eventBeta[i].Value;
                EventManager.events[i].monstersToSpawn = monsterEvents[i];
                EventManager.events[i].scrapTransmutationEvent = transmutationEvents[i];
            }

            // Create disabled events list and update
            List<MEvent> newEvents = new List<MEvent>();
            foreach (MEvent e in EventManager.events)
            {
                if (!e.Enabled || isFiltered(e) || !isOnProfile(e))
                {
                    EventManager.disabledEvents.Add(e);
                }
                else
                {
                    newEvents.Add(e);
                    switch (e.Type)
                    {
                        case EventType.Insane:
                            EventManager.allInsane.Add(e);
                            break;
                        case EventType.VeryBad:
                            EventManager.allVeryBad.Add(e);
                            break;
                        case EventType.Bad:
                            EventManager.allBad.Add(e);
                            break;
                        case EventType.Neutral:
                            EventManager.allNeutral.Add(e);
                            break;
                        case EventType.Good:
                            EventManager.allGood.Add(e);
                            break;
                        case EventType.VeryGood:
                            EventManager.allVeryGood.Add(e);
                            break;
                        case EventType.Rare:
                            EventManager.allRare.Add(e);
                            break;
                        case EventType.Remove:
                            EventManager.allRemove.Add(e);
                            break;
                    }

                    switch (e.Category)
                    {
                        case EventCategories.Modded:
                            EventManager.categoryModded.Add(e);
                            break;
                        case EventCategories.Vanilla:
                            EventManager.categoryVanilla.Add(e);
                            break;
                        case EventCategories.Custom:
                            EventManager.categoryCustom.Add(e);
                            break;
                        case EventCategories.External:
                            EventManager.categoryExternal.Add(e);
                            break;
                        case EventCategories.Neutral:
                            EventManager.categoryNeutral.Add(e);
                            break;
                        case EventCategories.Gimmick:
                            EventManager.categoryGimmick.Add(e);
                            break;
                        case EventCategories.Economy:
                            EventManager.categoryEconomy.Add(e);
                            break;
                        case EventCategories.Enemy:
                            EventManager.categoryEnemy.Add(e);
                            break;
                        case EventCategories.Scrap:
                            EventManager.categoryScrap.Add(e);
                            break;
                        case EventCategories.Weather:
                            EventManager.categoryWeather.Add(e);
                            break;
                        case EventCategories.Hazard:
                            EventManager.categoryHazard.Add(e);
                            break;
                        case EventCategories.Misc:
                            EventManager.categoryMisc.Add(e);
                            break;
                    }
                 }
            }
            EventManager.events = newEvents;

            EventManager.UpdateEventTypeCounts();
            EventManager.UpdateAllEventWeights();

            Log.LogInfo(
                $"\n\nTotal Events:{EventManager.events.Count},   Disabled Events:{EventManager.disabledEvents.Count},   Total Events - Remove Count:{EventManager.events.Count - EventManager.eventTypeCount[5]}\n" +
                $"Very Bad:{EventManager.eventTypeCount[0]}\n" +
                $"Bad:{EventManager.eventTypeCount[1]}\n" +
                $"Neutral:{EventManager.eventTypeCount[2]}\n" +
                $"Good:{EventManager.eventTypeCount[3]}\n" +
                $"Very Good:{EventManager.eventTypeCount[4]}\n" +
                $"Remove:{EventManager.eventTypeCount[5]}\n");

            CreateAllEnemiesConfig();

            uiConfig.Save();
            difficultyConfig.Save();
            eventConfig.Save();
            weatherConfig.Save();
            customAssetsConfig.Save();
            moddedEventConfig.Save();
            //customEventConfig.Save();
            allEnemiesConfig.Save();
            levelPropertiesConfig.Save();
            CorePropertiesConfig.Save();
            LanguageConfig.Save();
            //extensiveSettingsConfig.Save();

            Initalized = true;
        }

        /// <summary>
        /// Checks if the event is on any profile list. If profiles are disabled, it will return false.
        /// If the event is on any profile list, it will return true, otherwise it will return false.
        /// </summary>
        /// <param name="e"></param>
        /// <returns></returns>
        private static bool isOnProfile(MEvent e)
        {
            if (!Configuration.enableProfiles.Value) return true;

            List<string> profileList = profileListsToCheck.Value.Trim().ToLower().Split(',').ToList();

            foreach (string profileFile in System.IO.Directory.GetFiles(profileFolder))
            {

                if (profileFile.EndsWith(".txt") && profileList.Contains(Regex.Replace(profileFile, @"^.*[\\/]|\.txt$", "").ToLower().Trim()))
                {
                    List<string> profileContents = File.ReadAllLines(profileFile).Select(x => x.Trim().ToLower()).ToList();

                    if (profileContents.Contains(e.Name().Trim().ToLower()) || e.Aliases.Any(x => profileContents.Equals(x.Trim().ToLower())))
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        /// <summary>
        /// Checks if the event is filtered out by the global event filter. 
        /// If the global event filter is disabled, it will return false.
        /// </summary>
        /// <param name="e"></param>
        /// <returns></returns>
        private static bool isFiltered(MEvent e)
        {
            if (GlobalEventFilter == null) return false;

            bool isAllOn = Configuration.GlobalEventFilter.Value.HasFlag(EventFilterTypes.All);
            if (isAllOn) return false;

            bool isFilteredByModded = !Configuration.GlobalEventFilter.Value.HasFlag(EventFilterTypes.Modded);
            bool isFilteredByVanilla = !Configuration.GlobalEventFilter.Value.HasFlag(EventFilterTypes.Vanilla);
            bool isFilteredByCustom = !Configuration.GlobalEventFilter.Value.HasFlag(EventFilterTypes.Custom);
            bool isFilteredByExternal = !Configuration.GlobalEventFilter.Value.HasFlag(EventFilterTypes.External);
            bool isFilteredByNeutral = !Configuration.GlobalEventFilter.Value.HasFlag(EventFilterTypes.Neutral);
            bool isFilteredByGimmick = !Configuration.GlobalEventFilter.Value.HasFlag(EventFilterTypes.Gimmick);
            bool isFilteredByEconomy = !Configuration.GlobalEventFilter.Value.HasFlag(EventFilterTypes.Economy);
            bool isFilteredByEnemy = !Configuration.GlobalEventFilter.Value.HasFlag(EventFilterTypes.Enemy);
            bool isFilteredByScrap = !Configuration.GlobalEventFilter.Value.HasFlag(EventFilterTypes.Scrap);
            bool isFilteredByWeather = !Configuration.GlobalEventFilter.Value.HasFlag(EventFilterTypes.Weather);
            bool isFilteredByHazard = !Configuration.GlobalEventFilter.Value.HasFlag(EventFilterTypes.Hazard);
            bool isFilteredByMisc = !Configuration.GlobalEventFilter.Value.HasFlag(EventFilterTypes.Misc);

            if (ExtraLogging.Value)
            { 
                Log.LogInfo($"Event: {e.Name()}, Category: {e.Category}, Filtered By Modded: {isFilteredByModded}, Filtered By Vanilla: {isFilteredByVanilla}, Filtered By Custom: {isFilteredByCustom}, Filtered By External: {isFilteredByExternal}, Filtered By Neutral: {isFilteredByNeutral}, Filtered By Gimmick: {isFilteredByGimmick}, Filtered By Economy: {isFilteredByEconomy}, Filtered By Enemy: {isFilteredByEnemy}, Filtered By Scrap: {isFilteredByScrap}, Filtered By Weather: {isFilteredByWeather}, Filtered By Hazard: {isFilteredByHazard}, Filtered By Misc: {isFilteredByMisc}");
            }

            if (e.Category.HasFlag(EventCategories.Modded) && isFilteredByModded) return true;
            if (e.Category.HasFlag(EventCategories.Vanilla) && isFilteredByVanilla) return true;
            if (e.Category.HasFlag(EventCategories.Custom) && isFilteredByCustom) return true;
            if (e.Category.HasFlag(EventCategories.External) && isFilteredByExternal) return true;
            if (e.Category.HasFlag(EventCategories.Neutral) && isFilteredByNeutral) return true;
            if (e.Category.HasFlag(EventCategories.Gimmick) && isFilteredByGimmick) return true;
            if (e.Category.HasFlag(EventCategories.Economy) && isFilteredByEconomy) return true;
            if (e.Category.HasFlag(EventCategories.Enemy) && isFilteredByEnemy) return true;
            if (e.Category.HasFlag(EventCategories.Scrap) && isFilteredByScrap) return true;
            if (e.Category.HasFlag(EventCategories.Weather) && isFilteredByWeather) return true;
            if (e.Category.HasFlag(EventCategories.Hazard) && isFilteredByHazard) return true;
            if (e.Category.HasFlag(EventCategories.Misc) && isFilteredByMisc) return true;

            return false;
        }

        private static void CreateAllEnemiesConfig()
        {
            enableAllEnemies = allEnemiesConfig.Bind("_All Enemies", "Enable?", false, "This will make all enemies capable of spawning on all moons, this will make the game harder.");
            enableAllAllEnemies = allEnemiesConfig.Bind("_All All Enemies", "Enable?", false, "This will make all inside enemies spawn inside and outside and all outside enemies spawn inside and outside, so giants and worms can spawn inside, enable both 'All' and 'All All' if you are a sadist. This will make the game harder.");

            List<EnemySpawnInfo> allSpawnInfos = new List<EnemySpawnInfo>()
            {
                // Inside
                CreateEnemyEntry(EnemyName.Bracken, 8, 1, SpawnLocation.Inside),
                CreateEnemyEntry(EnemyName.HoardingBug, 60, 10, SpawnLocation.Inside),
                CreateEnemyEntry(EnemyName.CoilHead, 20, 5, SpawnLocation.Inside),
                CreateEnemyEntry(EnemyName.Thumper, 25, 5, SpawnLocation.Inside),
                CreateEnemyEntry(EnemyName.BunkerSpider, 35, 5, SpawnLocation.Inside),
                CreateEnemyEntry(EnemyName.Jester, 7, 1, SpawnLocation.Inside),
                CreateEnemyEntry(EnemyName.SnareFlea, 45, 5, SpawnLocation.Inside),
                CreateEnemyEntry(EnemyName.Hygrodere, 10, 3, SpawnLocation.Inside),
                CreateEnemyEntry(EnemyName.GhostGirl, 5, 1, SpawnLocation.Inside),
                CreateEnemyEntry(EnemyName.SporeLizard, 15, 3, SpawnLocation.Inside),
                CreateEnemyEntry(EnemyName.NutCracker, 15, 3, SpawnLocation.Inside),
                CreateEnemyEntry(EnemyName.Masked, 10, 3, SpawnLocation.Inside),
                CreateEnemyEntry(EnemyName.Butler, 20, 3, SpawnLocation.Inside),
                CreateEnemyEntry(EnemyName.Lasso, 5, 1, SpawnLocation.Inside),
                CreateEnemyEntry(kamikazieBug.name, 30, 5, SpawnLocation.Inside),
                CreateEnemyEntry(antiCoilHead.name, 10, 2, SpawnLocation.Inside),
                CreateEnemyEntry(nutSlayer.name, 3, 1, SpawnLocation.Inside),
                // Outside
                CreateEnemyEntry(EnemyName.EyelessDog, 25, 5, SpawnLocation.Outside),
                CreateEnemyEntry(EnemyName.ForestKeeper, 10, 3, SpawnLocation.Outside),
                CreateEnemyEntry(EnemyName.EarthLeviathan, 8, 3, SpawnLocation.Outside),
                CreateEnemyEntry(EnemyName.BaboonHawk, 35, 10, SpawnLocation.Outside),
                CreateEnemyEntry(EnemyName.OldBird, 6, 3, SpawnLocation.Outside)
            };

            foreach (EnemyType enemy in EnemyList.Values)
            {
                if (enemy == null || enemy.enemyPrefab == null || enemy.isDaytimeEnemy || allSpawnInfos.Exists(x => x.enemy.name == enemy.name)) continue;

                if (enemy.isOutsideEnemy)
                {
                    CreateEnemyEntry(enemy.name, 5, 1, SpawnLocation.Outside);
                }
                else
                {
                    CreateEnemyEntry(enemy.name, 5, 1, SpawnLocation.Inside);
                }
            }

            allEnemiesCycle = new SpawnCycle()
            {
                enemies = allSpawnInfos,
                nothingWeight = allEnemiesConfig.Bind("_All Enemies", "All enemies nothing weight", 400.0f, "This is the weight chance for a spawn to not occur.").Value,
                spawnAttemptInterval = allEnemiesConfig.Bind("_All Enemies", "Spawn interval", 86.0f, "How often will this cycle attempt to spawn an enemy? in seconds").Value,
                spawnCycleDuration = 0.0f
            };

            header = "All All Enemies";
            List<EnemySpawnInfo> allAllSpawnInfos = new List<EnemySpawnInfo>()
            {
                // Inside
                CreateEnemyEntry(EnemyName.Bracken, 8, 1, SpawnLocation.Inside),
                CreateEnemyEntry(EnemyName.HoardingBug, 60, 10, SpawnLocation.Inside),
                CreateEnemyEntry(EnemyName.CoilHead, 20, 5, SpawnLocation.Inside),
                CreateEnemyEntry(EnemyName.Thumper, 25, 5, SpawnLocation.Inside),
                CreateEnemyEntry(EnemyName.BunkerSpider, 35, 5, SpawnLocation.Inside),
                CreateEnemyEntry(EnemyName.Jester, 7, 1, SpawnLocation.Inside),
                CreateEnemyEntry(EnemyName.SnareFlea, 45, 5, SpawnLocation.Inside),
                CreateEnemyEntry(EnemyName.Hygrodere, 10, 3, SpawnLocation.Inside),
                CreateEnemyEntry(EnemyName.GhostGirl, 5, 1, SpawnLocation.Inside),
                CreateEnemyEntry(EnemyName.SporeLizard, 15, 3, SpawnLocation.Inside),
                CreateEnemyEntry(EnemyName.NutCracker, 15, 3, SpawnLocation.Inside),
                CreateEnemyEntry(EnemyName.Masked, 10, 3, SpawnLocation.Inside),
                CreateEnemyEntry(EnemyName.Butler, 20, 3, SpawnLocation.Inside),
                CreateEnemyEntry(EnemyName.Lasso, 5, 1, SpawnLocation.Inside),
                CreateEnemyEntry(kamikazieBug.name, 30, 5, SpawnLocation.Inside),
                CreateEnemyEntry(antiCoilHead.name, 10, 2, SpawnLocation.Inside),
                CreateEnemyEntry(nutSlayer.name, 3, 1, SpawnLocation.Inside),
                CreateEnemyEntry(EnemyName.EyelessDog, 10, 5, SpawnLocation.Inside),
                CreateEnemyEntry(EnemyName.ForestKeeper, 6, 3, SpawnLocation.Inside),
                CreateEnemyEntry(EnemyName.EarthLeviathan, 8, 3, SpawnLocation.Inside),
                CreateEnemyEntry(EnemyName.BaboonHawk, 20, 10, SpawnLocation.Inside),
                CreateEnemyEntry(EnemyName.OldBird, 6, 3, SpawnLocation.Inside),
                // Outside
                CreateEnemyEntry(EnemyName.Bracken, 4, 1, SpawnLocation.Outside),
                CreateEnemyEntry(EnemyName.HoardingBug, 30, 10, SpawnLocation.Outside),
                CreateEnemyEntry(EnemyName.CoilHead, 10, 5, SpawnLocation.Outside),
                CreateEnemyEntry(EnemyName.Thumper, 13, 5, SpawnLocation.Outside),
                CreateEnemyEntry(EnemyName.BunkerSpider, 18, 5, SpawnLocation.Outside),
                CreateEnemyEntry(EnemyName.Jester, 3, 1, SpawnLocation.Outside),
                CreateEnemyEntry(EnemyName.SnareFlea, 10, 5, SpawnLocation.Outside),
                CreateEnemyEntry(EnemyName.Hygrodere, 5, 3, SpawnLocation.Outside),
                CreateEnemyEntry(EnemyName.GhostGirl, 3, 1, SpawnLocation.Outside),
                CreateEnemyEntry(EnemyName.SporeLizard, 7, 3, SpawnLocation.Outside),
                CreateEnemyEntry(EnemyName.NutCracker, 8, 3, SpawnLocation.Outside),
                CreateEnemyEntry(EnemyName.Masked, 5, 3, SpawnLocation.Outside),
                CreateEnemyEntry(EnemyName.Butler, 10, 3, SpawnLocation.Outside),
                CreateEnemyEntry(EnemyName.Lasso, 3, 1, SpawnLocation.Outside),
                CreateEnemyEntry(kamikazieBug.name, 15, 5, SpawnLocation.Outside),
                CreateEnemyEntry(antiCoilHead.name, 5, 2, SpawnLocation.Outside),
                CreateEnemyEntry(nutSlayer.name, 2, 1, SpawnLocation.Outside),
                CreateEnemyEntry(EnemyName.EyelessDog, 15, 5, SpawnLocation.Outside),
                CreateEnemyEntry(EnemyName.ForestKeeper, 10, 3, SpawnLocation.Outside),
                CreateEnemyEntry(EnemyName.EarthLeviathan, 12, 3, SpawnLocation.Outside),
                CreateEnemyEntry(EnemyName.BaboonHawk, 35, 10, SpawnLocation.Outside),
                CreateEnemyEntry(EnemyName.OldBird, 10, 3, SpawnLocation.Outside)
            };

            foreach (EnemyType enemy in EnemyList.Values)
            {
                if (enemy == null || enemy.enemyPrefab == null || allSpawnInfos.Exists(x => x.enemy.name == enemy.name)) continue;

                CreateEnemyEntry(enemy.name, 5, 1, SpawnLocation.Inside);
                CreateEnemyEntry(enemy.name, 5, 1, SpawnLocation.Outside);
            }

            allAllEnemiesCycle = new SpawnCycle()
            {
                enemies = allAllSpawnInfos,
                nothingWeight = allEnemiesConfig.Bind("_All All Enemies", "All enemies nothing weight", 400.0f, "This is the weight chance for a spawn to not occur.").Value,
                spawnAttemptInterval = allEnemiesConfig.Bind("_All All Enemies", "Spawn interval", 86.0f, "How often will this cycle attempt to spawn enemies? in seconds").Value,
                spawnCycleDuration = 0.0f
            };
        }

        private static string header = "All Enemies";
        private static EnemySpawnInfo CreateEnemyEntry(string enemy, float defaultWeight, int spawnCap, SpawnLocation spawnLocation)
        {
            return new EnemySpawnInfo()
            {
                enemy = GetEnemyOrDefault(enemy).enemyPrefab,
                enemyWeight = allEnemiesConfig.Bind(header, $"{spawnLocation} {enemy} Weight", defaultWeight, "weight").Value,
                spawnCap = allEnemiesConfig.Bind(header, $"{spawnLocation} {enemy} Spawn Cap", spawnCap, "weight").Value,
                spawnLocation = spawnLocation
            };
        }

        private static EnemySpawnInfo CreateEnemyEntry(EnemyName name, float defaultWeight, int spawnCap, SpawnLocation spawnLocation) => CreateEnemyEntry(EnemyNameList[name], defaultWeight, spawnCap, spawnLocation);

        [HarmonyPrefix]
        [HarmonyPatch(typeof(TimeOfDay), "Awake")]
        private static void OnTimeDayStart(ref TimeOfDay __instance)
        {
            enableQuotaChanges = difficultyConfig.Bind("Quota Settings", "_Enable Quota Changes", false, "Once set to true, load up a save to generate the rest of this config, this will take values from the game as default.");
            if (enableQuotaChanges.Value)
            {
                __instance.quotaVariables.deadlineDaysAmount = difficultyConfig.Bind("Quota Settings", "Deadline Days Amount", __instance.quotaVariables.deadlineDaysAmount).Value;
                __instance.quotaVariables.startingCredits = difficultyConfig.Bind("Quota Settings", "Starting Credits", __instance.quotaVariables.startingCredits).Value;
                __instance.quotaVariables.startingQuota = difficultyConfig.Bind("Quota Settings", "Starting Quota", __instance.quotaVariables.startingQuota).Value;
                __instance.quotaVariables.baseIncrease = difficultyConfig.Bind("Quota Settings", "Base Increase", __instance.quotaVariables.baseIncrease).Value;
                __instance.quotaVariables.increaseSteepness = difficultyConfig.Bind("Quota Settings", "Increase Steepness", __instance.quotaVariables.increaseSteepness).Value;
            }
        }

        [HarmonyPrefix]
        [HarmonyPatch(typeof(Terminal), "Awake")]
        private static void OnTerminalAwake()
        {
            Manager.currentTerminal = GameObject.FindObjectOfType<Terminal>();
        }
    }
}