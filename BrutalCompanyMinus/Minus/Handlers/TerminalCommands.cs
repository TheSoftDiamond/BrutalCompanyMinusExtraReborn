using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using BepInEx;
using HarmonyLib;
using Unity.Netcode;
using UnityEngine;

namespace BrutalCompanyMinus.Minus.Handlers
{
    [HarmonyPatch]
    public class TerminalCommands
    {
        private static string response = "";
        private static bool _clearPreviousText = true;

        public static List<MCommand> mCommands = new List<MCommand>()
        {
            #region MHelp
            new MCommand()
            {
                command = "MHELP",
                shortinfo = "Provides help information for commands.",
                info = "MHELP [Command]\n   Command - displays help information on that command.",
                execute = new Action<string[]>((arguments) =>
                {
                    if(arguments.Length == 0)
                    {
                        string text = "To display extra information about a particular command use MHELP [Command]\n\n";

                        foreach(MCommand mCommand in mCommands)
                        {
                            text += $"{mCommand.command.PadRight(10)}{mCommand.shortinfo}\n\n";
                        }
                        Respond(text);
                    } else
                    {
                        bool found = false;
                        foreach(MCommand mCommand in mCommands)
                        {
                            if(mCommand.command != arguments[0].ToUpper()) continue;
                            Respond($"{mCommand.shortinfo}\n\n{mCommand.info}");
                            found = true;
                            break;
                        }
                        if(!found)
                        {
                            Respond($"{arguments[0]} is not a command.");
                        }
                    }
                })
            },
            #endregion
            
            #region MEvent
            new MCommand()
            {
                command = "MEVENT",
                tag = "SERVER",
                shortinfo = "Forces a mEvent to occur for next day.",
                info = "MEVENT [mEvent]\n    mEvent - the name of said event.\n\nMEVENT [mEvent 1] [mEvent 2] ... [mEvent n]\n    this can take multiple events.",
                execute = new Action<string[]>((arguments) =>
                {
                    if(Configuration.speedrunMode.Value)
                    {
                        Respond("MEVENT command is disabled in speedrun mode.");
                        return;
                    }

                    if(arguments.Length == 0)
                    {
                        Respond("MEVENT command is missing argument(s).");
                        return;
                    }

                    string text = "";
                    foreach(string arg in arguments)
                    {
                        if (arg.IsNullOrWhiteSpace())
                        {
                            continue;
                        }

                        bool found = false;
                        string upperArg = arg.ToUpper();
                        foreach(MEvent e in EventManager.events)
                        {
                            bool matchesName = upperArg == e.Name().ToUpper();
                            bool matchesAlias = e.Aliases != null && e.Aliases.Any(alias => alias.ToUpper() == upperArg);

                            if(matchesName || matchesAlias)
                            {
                                found = true;
                                text += $"{e.Name()} will now be forced to occur.\n";
                                EventManager.forcedEvents.Add(e);
                                break;
                            }
                        }
                        if(!found)
                        {
                            text += $"Failed to find {arg} in events.\n";
                        }
                    }
                    text += $"\nCurrent forced events = [{Helper.StringsToList(EventManager.forcedEvents.Select(n => n.Name()).ToList(), ",")}]";

                    Respond(text);
                })
            },
            #endregion

            #region MClear
            new MCommand()
            {
                command = "MCLEAR",
                tag = "SERVER",
                shortinfo = "Clears the forced event list.",
                info = "MCLEAR\n   Clears the forced event list from MEVENT.",
                execute = new Action<string[]>((arguments) =>
                {
                    if(Configuration.speedrunMode.Value)
                    {
                        Respond("MCLEAR command is disabled in speedrun mode.");
                        return;
                    }

                    EventManager.forcedEvents.Clear();
                    Respond($"Cleared forced event list\n\nCurrent forced events = [{Helper.StringsToList(EventManager.forcedEvents.Select(n => n.Name()).ToList(), ",")}]");
                })
            },
            #endregion
            
            #region MEvents
            new MCommand()
            {
                command = "MEVENTS",
                tag = "SERVER",
                shortinfo = "Displays all events.",
                info = "MEVENTS\n   This will display all events, excluding disabled ones and modded ones where said mod isn't present.\n\nMEVENTS [Name]\n   Displays properties of said event.",
                execute = new Action<string[]>((arguments) =>
                {
                    if(arguments.Length == 0)
                    {
                        foreach (MEvent e in EventManager.events)
                        {
                            if (e.isSpecialEvent)
                            {
                                EventManager.allSpecial.Add(e);
                            }
                            if (e.isBetaEvent)
                            {
                                EventManager.allBeta.Add(e);
                            }
                        }

                        string text = "To display extra information about a particular event, use\nMEVENTS [Name]\n\n";
                        text += "[Rare] events:\n";
                        text += Helper.StringsToList(EventManager.allRare.Select(n => n.Name()).ToList(), ", ");
                        text += "\n\n[Very Good] events:\n";
                        text += Helper.StringsToList(EventManager.allVeryGood.Select(n => n.Name()).ToList(), ", ");
                        text += "\n\n[Good] events:\n";
                        text += Helper.StringsToList(EventManager.allGood.Select(n => n.Name()).ToList(), ", ");
                        text += "\n\n[Neutral] events:\n";
                        text += Helper.StringsToList(EventManager.allNeutral.Select(n => n.Name()).ToList(), ", ");
                        text += "\n\n[Bad] events:\n";
                        text += Helper.StringsToList(EventManager.allBad.Select(n => n.Name()).ToList(), ", ");
                        text += "\n\n[VeryBad] events:\n";
                        text += Helper.StringsToList(EventManager.allVeryBad.Select(n => n.Name()).ToList(), ", ");
                        text += "\n\n[Insane] events:\n";
                        text += Helper.StringsToList(EventManager.allInsane.Select(n => n.Name()).ToList(), ", ");
                        text += "\n\n[Remove] events:\n";
                        text += Helper.StringsToList(EventManager.allRemove.Select(n => n.Name()).ToList(), ", ");
                        text += "\n\n\n[Special] events:\n";
                        text += Helper.StringsToList(EventManager.allSpecial.Select(n => n.Name()).ToList(), ", ");
                        text += "\n\n[Beta] events:\n";
                        text += Helper.StringsToList(EventManager.allBeta.Select(n => n.Name()).ToList(), ", ");

                        Respond(text);

                        EventManager.allSpecial.Clear();
                        EventManager.allBeta.Clear();
                    }
                    else
                    {
                        if (arguments[0].IsNullOrWhiteSpace()) return;

                        bool found = false;
                        foreach(MEvent mEvent in EventManager.events)
                        {
                            if(mEvent.Name().ToUpper() == arguments[0].ToUpper())
                            {
                                found = true;

                                string text = $"[{mEvent.Name()}]:\n\n";
                                text += $"[ColorHex]: {mEvent.ColorHex}\n[Weight]: {mEvent.Weight}\n[Type]: {mEvent.Type}\n\n";
                                text += $"[Descriptions]: {Helper.StringsToList(mEvent.Descriptions, "|")}\n\n";
                                text += $"[Aliases]: {Helper.StringsToList(mEvent.Aliases, ", ")}\n\n";
                                text += $"[EventsToRemove]: {Helper.StringsToList(mEvent.EventsToRemove, ", ")}\n\n";
                                text += $"[EventsToSpawnWith]: {Helper.StringsToList(mEvent.EventsToSpawnWith, ", ")}\n\n";
                                text += $"[EventEnabled]: {mEvent.Enabled.ToString()}\n\n";
                                text += $"[IsSpecialEvent]: {mEvent.isSpecialEvent.ToString()}\n\n";
                                text += $"[IsBetaEvent]: {mEvent.isBetaEvent.ToString()}\n\n";
                                text += $"[WhitelistMode]: {mEvent.MoonMode.ToString()}\n\n";
                                text += $"[Always Forced]: {mEvent.AlwaysForced.ToString()}\n\n";
                                text += $"[MoonsToNotSpawnOn]: {Helper.StringsToList(mEvent.Blacklist, ", ")}\n\n";
                                text += $"[MoonsToSpawnOn]: {Helper.StringsToList(mEvent.Whitelist, ", ")}\n\n";
                                text += $"[SpeedRunSafe]: {mEvent.SpeedRunSafe.ToString()}\n\n";

                                text += $"[ScaleList]: \n";
                                foreach(KeyValuePair<MEvent.ScaleType, MEvent.Scale> scaleType in mEvent.ScaleList)
                                {
                                    text += $"{ScaleTypePadded(scaleType.Key)} {Helper.GetStringFromScale(scaleType.Value)}\n";
                                }
                                text += "\n[MonsterEvents]:\n";
                                foreach(MEvent.MonsterEvent monsterEvent in mEvent.monstersToSpawn)
                                {
                                    text += $"\n{monsterEvent.enemy.name}\n";
                                    text += $"{ScaleTypePadded(MEvent.ScaleType.InsideEnemyRarity)}{Helper.GetStringFromScale(monsterEvent.insideSpawnRarity)}\n";
                                    text += $"{ScaleTypePadded(MEvent.ScaleType.OutsideEnemyRarity)}{Helper.GetStringFromScale(monsterEvent.outsideSpawnRarity)}\n";
                                    text += $"{ScaleTypePadded(MEvent.ScaleType.MinInsideEnemy)}{Helper.GetStringFromScale(monsterEvent.minInside)}\n";
                                    text += $"{ScaleTypePadded(MEvent.ScaleType.MaxInsideEnemy)}{Helper.GetStringFromScale(monsterEvent.maxInside)}\n";
                                    text += $"{ScaleTypePadded(MEvent.ScaleType.MinOutsideEnemy)}{Helper.GetStringFromScale(monsterEvent.minOutside)}\n";
                                    text += $"{ScaleTypePadded(MEvent.ScaleType.MaxOutsideEnemy)}{Helper.GetStringFromScale(monsterEvent.maxOutside)}\n";
                                }
                                text += "\n[TransmutationEvent]:\n";
                                foreach(SpawnableItemWithRarity item in mEvent.scrapTransmutationEvent.items)
                                {
                                    text += $"[Item]: {item.spawnableItem.name.PadRight(18)} [Rarity]: {item.rarity}\n";
                                }
                                Respond(text);
                                break;
                            }
                        }
                        if(!found)
                        {
                            Respond($"Failed to find event {arguments[0]} in events list.");
                        }
                    }
                })
            },
            #endregion

            #region MADD
            new MCommand()
            {
                command = "MADD",
                tag = "SERVER",
                shortinfo = "Adds events to a profile list.",
                info = "MADD\n   This adds events to a list, that can be used for profile creating.",
                execute = new Action<string[]>((arguments) =>
                {
                    if(arguments.Length == 0)
                    {

                        string text = "You must specify an argument.";

                        Respond(text);
                    }
                    else
                    {
                        if (arguments[0].IsNullOrWhiteSpace()) return;

                        EventManager.eventsForProfile.Add(arguments[0].Trim());

                        string text = $"Added {arguments[0]} to the list of events for the profile creator.";

                        if (EventManager.eventsForProfile.Count > 0)
                        {
                            text += "\n\n[Currently Added Events]\n";

                            foreach (string mEvent in EventManager.eventsForProfile)
                            {
                                text += $"{mEvent}\n";
                            }
                        }
                        Respond(text);
                    }
                })
            },
            #endregion

            #region MEVENTPROFILE
            new MCommand()
            {
                command = "MEVENTP",
                tag = "SERVER",
                shortinfo = "Checks what list of events you have for the profile creator",
                info = "MEVENTPROFILE\n   This shows a list of events you have in your list of events for the profile creator.",
                execute = new Action<string[]>((arguments) =>
                {
                        if (EventManager.eventsForProfile.Count > 0)
                        {
                            string text = "[Currently Added Events]\n";

                            foreach (string mEvent in EventManager.eventsForProfile)
                            {
                                text += $"{mEvent}\n";
                            }

                            Respond(text);
                        }
                        else
                        {
                            Respond("No events exist in the list as the list is empty.");
                        }
                })
            },
            #endregion

            #region MEVENTPROFILE
            new MCommand()
            {
                command = "MCLEARP",
                tag = "SERVER",
                shortinfo = "Clears list of events for the profile",
                info = "MCLEARPROFILE\n   This clears the list of events in the profile creator profile.",
                execute = new Action<string[]>((arguments) =>
                {
                        if (EventManager.eventsForProfile.Count > 0)
                        {
                            Respond("Profile creator event list has been cleared.");
                            EventManager.eventsForProfile.Clear();
                        }
                        else
                        {
                            Respond("List of events for profile creator is already empty!");
                        }
                })
            },
            #endregion

            #region MSAVE
            new MCommand()
            {
                command = "MSAVE",
                tag = "SERVER",
                shortinfo = "Save events to a profile.",
                info = "MSAVE\n   This saves the events to a file of your choosing in the events list.",
                execute = new Action<string[]>((arguments) =>
                {
                    if(arguments.Length == 0)
                    {
                        string text = "You must specify a name";
                        Respond(text);
                    }
                    else
                    {
                        if (arguments[0].IsNullOrWhiteSpace()) return;

                        string fileName = arguments[0].Trim();

                        if (EventManager.eventsForProfile.Count > 0)
                        {
                                string profileContent = string.Join(Environment.NewLine, EventManager.eventsForProfile);
                                if (!System.IO.Directory.Exists(Configuration.profileFolder))
                                {
                                    System.IO.Directory.CreateDirectory(Configuration.profileFolder);
                                }

                                try
                                {
                                    string CorrectedfileName = Regex.Replace(fileName, @"[?:\/*""<>|]", "");
                                    File.WriteAllText(Path.Combine(Configuration.profileFolder, $"{CorrectedfileName}.txt"), profileContent);
                                    Respond($"Saved profile {fileName} with {EventManager.eventsForProfile.Count} events.");
                                    profileContent = "";
                                    EventManager.eventsForProfile.Clear();
                                }
                                catch (Exception e)
                                {
                                    Respond($"Failed to save profile {fileName}: {e.Message}");
                                }

                            
                        }
                        else
                        {
                            Respond("No events were added to the list as the list is empty.");
                        }
                    }
                })
            },
            #endregion

            #region MRANDOM
            new MCommand()
            {
                command = "MRANDOM",
                tag = "SERVER",
                shortinfo = "Displays details about your run.",
                info = "MRANDOM\n   Will display data about the randomizer and your current run.",
                execute = new Action<string[]>((arguments) =>
                {
                    //if(arguments.Length == 0)
                    //{
                        int optionsSelected = 0;
                        float totalScore = 0;

                        if(Configuration.EnableRandomizer.Value)
                        {
                            string text = $"[Randomizer Run]:\n\n";

                            if (Configuration.RandomSeed?.Value != 0)
                            {
                                text += $"[Seed]: {Configuration.RandomSeed?.Value}\n\n";
                            }

                            if(Configuration.RandomizeWeight.Value)
                            {
                                float score = MEvent.CalculateEventsScore();
                                text += $"[EventWeight]: Score: {score:F2}% - {MEvent.ReturnScoreName(score, true)}\n\n";
                                //text += $"Most Favored Category: {MEvent.ReturnMostFavoredCategory()}\n\n";
                                optionsSelected++;
                                totalScore += score;
                            }

                            if(Configuration.RandomizeScrapAmount.Value)
                            {
                                float score = MEvent.CompareScoref(Configuration.RandomizeScrapAmountMin, Configuration.RandomizeScrapAmountMax, Manager.randomizerscrapamount, true);
                                text += $"[ScrapAmount]: Score: {score:F2}% - {MEvent.ReturnScoreName(score, true)} - Min:{MEvent.Scale.Compute(Configuration.RandomizeScrapAmountMin)},Max:{MEvent.Scale.Compute(Configuration.RandomizeScrapAmountMax)},Got:{Manager.randomizerscrapamount}\n\n";
                                optionsSelected++;
                                totalScore += score;
                            }

                            if(Configuration.RandomizeScrapValue.Value)
                            {
                                float score = MEvent.CompareScoref(Configuration.RandomizeScrapValueMin, Configuration.RandomizeScrapValueMax, Manager.randomizerscrapvalue, true);
                                text += $"[ScrapValue]: Score: {score:F2}% - {MEvent.ReturnScoreName(score, true)} - Min:{MEvent.Scale.Compute(Configuration.RandomizeScrapValueMin)},Max:{MEvent.Scale.Compute(Configuration.RandomizeScrapValueMax)},Got:{Manager.randomizerscrapvalue}\n\n";
                                optionsSelected++;
                                totalScore += score;
                            }

                            if(Configuration.RandomizeEnemyHP.Value)
                            {
                                float score = MEvent.CompareScore(Configuration.RandomizeEnemyHPMin, Configuration.RandomizeEnemyHPMax, Manager.randomizerbonusenemyhp, false);
                                text += $"[EnemyHP]: Score: {score:F2}% - {MEvent.ReturnScoreName(score, true)} - Min:{MEvent.Scale.Compute(Configuration.RandomizeEnemyHPMin)},Max:{MEvent.Scale.Compute(Configuration.RandomizeEnemyHPMax)},Got:{Manager.randomizerbonusenemyhp} \n\n";
                                optionsSelected++;
                                totalScore += score;
                            }

                            if(Configuration.RandomizeSpawnChance.Value)
                            {
                                float score = MEvent.CompareScoref(Configuration.RandomizeSpawnChanceMin, Configuration.RandomizeSpawnChanceMax, Manager.randomizerspawnchance, false);
                                text += $"[SpawnChance]: Score: {score:F2}% - {MEvent.ReturnScoreName(score, true)} - Min:{MEvent.Scale.Compute(Configuration.RandomizeSpawnChanceMin)},Max:{MEvent.Scale.Compute(Configuration.RandomizeSpawnChanceMax)},Got:{Manager.randomizerspawnchance} \n\n";
                                optionsSelected++;
                                totalScore += score;
                            }

                            if(Configuration.RandomizeSpawnChanceInside.Value)
                            {
                                float score = MEvent.CompareScoref(Configuration.RandomizeSpawnChanceInsideMin, Configuration.RandomizeSpawnChanceInsideMax, Manager.randomizerspawnchanceinside, false);
                                text += $"[SpawnChanceIn]: Score: {score:F2}% - {MEvent.ReturnScoreName(score, true)} - Min:{MEvent.Scale.Compute(Configuration.RandomizeSpawnChanceInsideMin)},Max:{MEvent.Scale.Compute(Configuration.RandomizeSpawnChanceInsideMax)},Got:{Manager.randomizerspawnchanceinside} \n\n";
                                optionsSelected++;
                                totalScore += score;
                            }

                            if(Configuration.RandomizeSpawnChanceOutside.Value)
                            {
                                float score = MEvent.CompareScoref(Configuration.RandomizeSpawnChanceOutsideMin, Configuration.RandomizeSpawnChanceOutsideMax, Manager.randomizerspawnchanceoutside, false);
                                text += $"[SpawnChanceOut]: Score: {score:F2}% - {MEvent.ReturnScoreName(score, true)} - Min:{MEvent.Scale.Compute(Configuration.RandomizeSpawnChanceOutsideMin)},Max:{MEvent.Scale.Compute(Configuration.RandomizeSpawnChanceOutsideMax)},Got:{Manager.randomizerspawnchanceoutside} \n\n";
                                optionsSelected++;
                                totalScore += score;
                            }

                            if(Configuration.RandomizeSpawnCap.Value)
                            {
                                float score = MEvent.CompareScoref(Configuration.RandomizeSpawnCapMin, Configuration.RandomizeSpawnCapMax, Manager.randomizerspawncap, false);
                                text += $"[SpawnCap]: Score: {score:F2}% - {MEvent.ReturnScoreName(score, true)} - Min:{MEvent.Scale.Compute(Configuration.RandomizeSpawnCapMin)},Max:{MEvent.Scale.Compute(Configuration.RandomizeSpawnCapMax)},Got:{Manager.randomizerspawncap} \n\n";
                                optionsSelected++;
                                totalScore += score;
                            }

                            if(Configuration.RandomizeInsidePower.Value)
                            {
                                float score = MEvent.CompareScore(Configuration.RandomizeInsidePowerMin, Configuration.RandomizeInsidePowerMax, (int)Manager.randomizerinsidepower, false);
                                text += $"[InsidePower]: Score: {score:F2}% - {MEvent.ReturnScoreName(score, true)} - Min:{MEvent.Scale.Compute(Configuration.RandomizeInsidePowerMin)},Max:{MEvent.Scale.Compute(Configuration.RandomizeInsidePowerMax)},Got:{(int)Manager.randomizerinsidepower} \n\n";
                                optionsSelected++;
                                totalScore += score;
                            }

                            if(Configuration.RandomizeOutsidePower.Value)
                            {
                                float score = MEvent.CompareScore(Configuration.RandomizeOutsidePowerMin, Configuration.RandomizeOutsidePowerMax, (int)Manager.randomizeroutsidepower, false);
                                text += $"[OutsidePower]: Score: {score:F2}% - {MEvent.ReturnScoreName(score, true)} - Min:{MEvent.Scale.Compute(Configuration.RandomizeOutsidePowerMin)},Max:{MEvent.Scale.Compute(Configuration.RandomizeOutsidePowerMax)},Got:{(int)Manager.randomizeroutsidepower} \n\n";
                                optionsSelected++;
                                totalScore += score;
                            }

                            if(optionsSelected == 0)
                            {
                                text += "No randomizer options are enabled.";
                            }
                            else
                            {
                                float overallScore = MEvent.ReturnScore(totalScore, optionsSelected);
                                text += $"[Overall]: Score: {overallScore:F2}% - {MEvent.ReturnScoreName(overallScore, true)}\n\n";

                                Respond(text);
                                Console.WriteLine(text);
                            }
                        }
                        else
                        {
                            Respond("Randomizer is not enabled.");
                        }
                    //}
                })
            },
            #endregion

            #region MRANDOMWEIGHT
            new MCommand()
            {
                command = "MRANDOMWEIGHT",
                tag = "SERVER",
                shortinfo = "Displays details about your run.",
                info = "MRANDOMWEIGHT\n   Will display data about the weights of events, as set by randomizer.",
                execute = new Action<string[]>((arguments) =>
                {
                    if (Configuration.EnableRandomizer.Value)
                    {
                        if (Configuration.RandomizeWeight.Value)
                        {
                            if (EventManager.events.Count == 0) return;

                            if(arguments.Length == 0)
                            {
                                string text = $"[Randomizer Weights]:\n\n";

                                List <MEvent> sortedEvents = EventManager.events.OrderByDescending(e => e.Weight).ToList();

                                if (sortedEvents.Count > 0)
                                {
                                    text += $"Highest Event: {sortedEvents.First().Name()} -  {sortedEvents.First().Weight}\n";

                                    text += $"Lowest Event: {sortedEvents.Last().Name()} -  {sortedEvents.Last().Weight}\n\n";

                                    foreach (MEvent e in sortedEvents)
                                    {
                                        text += $"{e.Name()} - {e.Weight}\n";
                                    }

                                    Respond(text);
                                    Console.WriteLine(text);
                                }
                            }
                            else
                            {
                                if (arguments[0].IsNullOrWhiteSpace()) return;

                                List <MEvent> sortedEvents = EventManager.events.OrderByDescending(e => e.Weight).ToList();

                                bool found = false;
                                foreach(MEvent mEvent in sortedEvents)
                                {
                                    if(mEvent.Name().ToUpper() == arguments[0].ToUpper())
                                    {
                                        found = true;

                                        string text = $"[{mEvent.Name()}]:\n\n";
                                        int position = sortedEvents.IndexOf(mEvent) + 1;

                                        text += $"Weight: {mEvent.Weight}\n";
                                        text += $"Position: {position} out of {sortedEvents.Count()}\n";

                                        Respond(text);
                                        break;
                                    }
                                }
                                if(!found)
                                {
                                    Respond($"Failed to find event {arguments[0]} in events list.");
                                }
                            }
                        }
                        else
                        {
                            Respond("No applicable settings were found");
                        }
                    }
                    else
                    {
                        Respond("Randomizer is not enabled.");
                    }
                })
            },


            #endregion

            #region MPay
            new MCommand()
            {
                command = "MPAY",
                tag = "SERVER",
                shortinfo = "Adds or subtracts credits.",
                info = "MPAY [Amount]\n   Amount is the quantity of credits added or subtracted.",
                execute = new Action<string[]>((arguments) =>
                {
                    if(arguments.Length == 0)
                    {
                        Respond("MPAY command is missing argument(s).");
                        return;
                    }

                    if(Configuration.speedrunMode.Value)
                    {
                        Respond("MPAY command is disabled in speedrun mode.");
                        return;
                    }

                    if(int.TryParse(arguments[0], out int amount))
                    {
                        Manager.PayCredits(amount);
                        Respond($"Added {arguments[0]} credits.");
                    } else
                    {
                        Respond($"{arguments[0]} is not an acceptable value, must be int32.");
                    }
                })
            },
            #endregion

            #region MEnemies
            new MCommand()
            {
                command = "MENEMIES",
                tag = "SERVER",
                shortinfo = "Displays all enemies.",
                info = "MENEMIES\n   Will display the names of every enemy grabbed by this mod.",
                execute = new Action<string[]>((arguments) =>
                {
                    int i = 0;
                    string text = "";
                    foreach(string enemyName in Assets.EnemyList.Keys)
                    {
                        i++;
                        if(i % 2 == 0)
                        {
                            text += $" {enemyName}\n";
                        } else
                        {
                            text += enemyName.PadRight(23);
                        }
                    }
                    Respond(text);
                })
            },
            #endregion

            #region MItems
            new MCommand()
            {
                command = "MITEMS",
                tag = "SERVER",
                shortinfo = "Displays all items.",
                info = "MITEMS\n   Will display the names of every item grabbed by this mod.",
                execute = new Action<string[]>((arguments) =>
                {
                    int i = 0;
                    string text = "";
                    foreach(string itemName in Assets.ItemList.Keys)
                    {
                        i++;
                        if(i % 2 == 0)
                        {
                            text += $" {itemName}\n";
                        } else
                        {
                            text += itemName.PadRight(23);
                        }
                    }
                    Respond(text);

                    foreach (Item item in StartOfRound.Instance.allItemsList.itemsList)
                    {
                        string itemInfo = $"Name: {item.itemName} with ID: {item.itemId}";
                        Log.LogInfo(itemInfo);
                    }
                })
            },
            #endregion

            #region MMoons
            new MCommand()
            {
                command = "MMOONS",
                tag = "SERVER",
                shortinfo = "Displays all moons.",
                info = "MMOONS\n   This will display the names of every moon\nMMOONS [name/id]\n   This will dump all information about said moon into the console.",
                execute = new Action<string[]>((arguments) =>
                {
                    if(arguments.Length == 0)
                    {
                        string text = "To display extra information about a particular moon, use\nMOONS [name/id]\n   Use moon name or ID\n\n";

                        foreach(SelectableLevel level in StartOfRound.Instance.levels)
                        {
                            text += $"{level.levelID}:{level.name}\n";
                        }

                        Respond(text);
                    } else
                    {
                        int id = -42;
                        try
                        {
                            int.TryParse(arguments[0], out id);
                        } catch
                        {
                            id = -42;
                        }
                        foreach(SelectableLevel level in StartOfRound.Instance.levels)
                        {
                            if(level != null && level.name.ToUpper() != arguments[0].ToUpper() && level.levelID != id) continue;
                            Respond($"All moon info about {level.name} has been dumped into the console.");

                            string text = "\n\n--------------------------------------------------------------------------------------";

                            text += $"\nName: {level.name}";
                            text += $"\nScene Name: {level.sceneName}";
                            text += $"\nLevel ID: {level.levelID}";
                            text += $"\nLocked For Demo: {level.lockedForDemo}";
                            text += $"\nSpawn Enemies And Scrap: {level.spawnEnemiesAndScrap}";
                            text += $"\nPlanet Name: {level.PlanetName}";
                            text += $"\nLevel Description: {level.LevelDescription}";
                            text += $"\nRisk Level: {level.riskLevel}";
                            text += $"\nTime To Arrive: {level.timeToArrive}";
                            text += $"\nOffset From Global Time: {level.OffsetFromGlobalTime}";
                            text += $"\nDay Speed Multiplier: {level.DaySpeedMultiplier}";
                            text += $"\nPlanet Has Time: {level.planetHasTime}";
                            if(level.randomWeathers != null)
                            {
                                text += "\nRandom Weather With Variables:";
                                foreach(RandomWeatherWithVariables randomWeather in level.randomWeathers)
                                {
                                    text += $"\n   WeatherType:{randomWeather.weatherType}:\n      WeatherVariable: {randomWeather.weatherVariable}\n      WeatherVariable2: {randomWeather.weatherVariable2}";
                                }
                            }
                            text += $"\nOverride Weather: {level.overrideWeather}";
                            text += $"\nOverride Weather Type: {level.overrideWeatherType}";
                            text += $"\nCurrent Weather: {level.currentWeather}";
                            text += $"\nFactory Size Multiplier: {level.factorySizeMultiplier}";
                            if(level.dungeonFlowTypes != null)
                            {
                                text += "\nDungeon Flow Types:";
                                foreach(IntWithRarity intWithRarity in level.dungeonFlowTypes)
                                {
                                    text += $"\n   ID:{intWithRarity.id}, Rarity:{intWithRarity.rarity}";
                                }
                            }
                            if(level.spawnableMapObjects != null)
                            {
                                text += "\nSpawnable Map Objects:";
                                foreach(SpawnableMapObject spawnableMapObject in level.spawnableMapObjects)
                                {
                                    text += $"\n   Prefab Name: {spawnableMapObject.prefabToSpawn.name}\n      Spawn Facing Away From Wall: {spawnableMapObject.spawnFacingAwayFromWall}, \n      Spawn Facing Wall: {spawnableMapObject.spawnFacingWall}\n      Spawn With Back To Wall: {spawnableMapObject.spawnWithBackToWall}\n      Spawn With Back Flush Against Wall: {spawnableMapObject.spawnWithBackFlushAgainstWall}\n      Require Distance Between Spawns: {spawnableMapObject.requireDistanceBetweenSpawns}\n      Disallow Spawning Near Entrances: {spawnableMapObject.disallowSpawningNearEntrances}";
                                    if(spawnableMapObject.numberToSpawn != null)
                                    {
                                        text += "\n      Number To Spawn:";
                                        foreach(Keyframe keyframe in spawnableMapObject.numberToSpawn.keys)
                                        {
                                            text += $"\n      Time: {keyframe.time}, Value: {keyframe.value}";
                                        }
                                    }
                                }
                            }
                            if(level.spawnableOutsideObjects != null)
                            {
                                text += "\nSpawnable Outside Objects:";
                                foreach(SpawnableOutsideObjectWithRarity spawnableOutsideObject in level.spawnableOutsideObjects)
                                {
                                    SpawnableOutsideObject obj = spawnableOutsideObject.spawnableObject;
                                    text += $"\n   Prefab Name: {obj.prefabToSpawn.name}\n      Spawn Facing Away from Wall: {obj.spawnFacingAwayFromWall}\n      Object Width: {obj.objectWidth}";
                                    if(obj.spawnableFloorTags != null)
                                    {
                                        text += $"\n      Spawnable Floor Tags: {Helper.StringsToList(obj.spawnableFloorTags.ToList(), ",")}";
                                    }
                                    if(spawnableOutsideObject.randomAmount != null)
                                    {
                                        text += "\n      Random Amount:";
                                        foreach(Keyframe keyframe in spawnableOutsideObject.randomAmount.keys)
                                        {
                                            text += $"\n      Time: {keyframe.time}, Value: {keyframe.value}";
                                        }
                                    }
                                }
                            }
                            if(level.spawnableScrap != null)
                            {
                                text += "\nSpawnable Scrap:";
                                foreach(SpawnableItemWithRarity item in level.spawnableScrap)
                                {
                                    if(item == null || item.spawnableItem == null) continue;
                                    text += $"\n   Name: {item.spawnableItem.name}, Rarity: {item.rarity}";
                                }
                            }
                            text += $"\nMin Scrap: {level.minScrap}";
                            text += $"\nMax Scrap: {level.maxScrap}";
                            text += $"\nMin Total Scrap Value: {level.minTotalScrapValue}";
                            text += $"\nMax Total Scrap Value: {level.maxTotalScrapValue}";
                            text += $"\nMax Enemy Power Count: {level.maxEnemyPowerCount}";
                            text += $"\nMax Outside Enemy Power Count: {level.maxOutsideEnemyPowerCount}";
                            text += $"\nMax Daytime Enemy Power Count: {level.maxDaytimeEnemyPowerCount}";
                            if(level.Enemies != null)
                            {
                                text += "\nEnemies:";
                                foreach(SpawnableEnemyWithRarity enemy in level.Enemies)
                                {
                                    if(enemy == null || enemy.enemyType == null) continue;
                                    text += $"\n   Enemy: {enemy.enemyType.name}, Rarity: {enemy.rarity}";
                                }
                            }
                            if(level.OutsideEnemies != null)
                            {
                                text += "\nOutside Enemies:";
                                foreach(SpawnableEnemyWithRarity enemy in level.OutsideEnemies)
                                {
                                    if(enemy == null || enemy.enemyType == null) continue;
                                    text += $"\n   Enemy: {enemy.enemyType.name}, Rarity: {enemy.rarity}";
                                }
                            }
                            if(level.DaytimeEnemies != null)
                            {
                                text += "\nDaytime Enemies:";
                                foreach(SpawnableEnemyWithRarity enemy in level.DaytimeEnemies)
                                {
                                    if(enemy == null || enemy.enemyType == null) continue;
                                    text += $"\n   Enemy: {enemy.enemyType.name}, Rarity: {enemy.rarity}";
                                }
                            }
                            text += "\nEnemy Spawn Chance Throughout Day:";
                            if(level.enemySpawnChanceThroughoutDay != null)
                            {
                                foreach(Keyframe key in level.enemySpawnChanceThroughoutDay.keys)
                                {
                                    text += $"\n   Time: {key.time}, Value: {key.value}";
                                }
                            }
                            text += "\nOutside Enemy Spawn Chance Throughout Day:";
                            if(level.outsideEnemySpawnChanceThroughDay != null)
                            {
                                foreach(Keyframe key in level.outsideEnemySpawnChanceThroughDay.keys)
                                {
                                    text += $"\n   Time: {key.time}, Value: {key.value}";
                                }
                            }
                            text += "\nDaytime Enemy Spawn Chance Throughout Day:";
                            if(level.daytimeEnemySpawnChanceThroughDay != null)
                            {
                                foreach(Keyframe key in level.daytimeEnemySpawnChanceThroughDay.keys)
                                {
                                    text += $"\n   Time: {key.time}, Value: {key.value}";
                                }
                            }
                            text += $"\nSpawn Probability Range: {level.spawnProbabilityRange}";
                            text += $"\nDaytime Enemies Probability Range: {level.daytimeEnemiesProbabilityRange}";
                            text += $"\nLevel Includes Snow Footprints: {level.levelIncludesSnowFootprints}";
                            text += $"\nLevel Icon String: {level.levelIconString}";
                            text += "\n--------------------------------------------------------------------------------------\n";
                            Console.WriteLine(text);
                            break;
                        }
                    }
                })
            },
            #endregion

            #region MHazards

            new MCommand()
            {
                command = "MHAZARDS",
                tag = "SERVER",
                shortinfo = "Displays all HAZARDS.",
                info = "MHAZARDS\n   Will display the names of every Hazard grabbed by this mod.",
                execute = new Action<string[]>((arguments) =>
                {
                    int i = 0;
                    string text = "";
                    foreach(SelectableLevel level in StartOfRound.Instance.levels)
                    {
                        foreach (SpawnableMapObject mapObj in level.spawnableMapObjects)
                        {
                            i++;
                            if(i % 2 == 0)
                            {
                                text += $" {mapObj.prefabToSpawn.name}\n";
                            } else
                            {
                                text += mapObj.prefabToSpawn.name.PadRight(23);
                            }
                        }
                        text += "\n";

                        foreach (SpawnableOutsideObjectWithRarity mapObj in level.spawnableOutsideObjects)
                        {
                            i++;
                            if(i % 2 == 0)
                            {
                                text += $" {mapObj.spawnableObject.prefabToSpawn.name}\n";
                            } else
                            {
                                text += mapObj.spawnableObject.prefabToSpawn.name.PadRight(23);
                            }
                        }
                    }
                    Respond(text);

                })
            },

            #endregion

            #region Client Safe Commands

            #region MScan
            new MCommand()
            {
                command = "MSCAN",
                shortinfo = "Provides a scan of all the items that are not on ship",
                info = "MSCAN [Command]\n   Command - Provides an accurate scan on all items not on ship.",
                execute = new Action<string[]>((arguments) =>
                {
                    if(arguments.Length >= 0)
                    {
                        string text = "";

                        int itemCount = 0;
                        int totalWorth = 0;
                        GrabbableObject[] allItemInOrOut = GameObject.FindObjectsOfType<GrabbableObject>();
                        foreach(GrabbableObject item in allItemInOrOut)
                        {
                            if (item != null)
                            {
                                if (!StartOfRound.Instance.inShipPhase)
                                {
                                    if (item.itemProperties.isScrap && !item.isInElevator && !item.isInShipRoom)
                                    {
                                        itemCount++;
                                        totalWorth += item.scrapValue;
                                    }
                                }
                                else
                                {   if (item.itemProperties.isScrap)
                                    {
                                        itemCount++;
                                        totalWorth += item.scrapValue;
                                    }
                                }
                            }
                        }

                        text += $"There are {itemCount} items {(StartOfRound.Instance.inShipPhase ? "inside" : "outside")} the ship, totaling a total of {totalWorth} altogether.";

                        Respond(text);
                    }
                })
            },


            #endregion

            #endregion

            #region Developer Commands

            #region MExtend
            #endregion

            #region MRevive
            #endregion

            #endregion
        };

        public static string ScaleTypePadded(MEvent.ScaleType type) => $"[{type}]:".PadRight(23);

        public static void Respond(string text, bool clearPreviousText = true)
        {
            Log.LogInfo(text);
            response = text;
            _clearPreviousText = clearPreviousText;
        }

        public class MCommand
        {
            public string command;
            public string tag;

            public string shortinfo;
            public string info;

            public Action<string[]> execute;
        }

        [HarmonyPostfix]
        [HarmonyPatch(typeof(Terminal), "ParsePlayerSentence")]
        private static void OnParsePlayerSentence(ref Terminal __instance, ref TerminalNode __result)
        {
            if (__instance == null || __instance.screenText == null)
            {
                Log.LogError("Instance is null.");
                return;
            }

            try
            {
                string[] text = __instance.screenText.text[^__instance.textAdded..].Split(" ");
                if (text.Length == 0) return;

                string command = text[0].ToUpper();
                string[] arguments = text.Length > 1 ? text[1..] : Array.Empty<string>();

                if (Configuration.ExtraLogging.Value)
                {
                    Log.LogDebug($"MCommand Detected: {command} with arguments: {string.Join(", ", arguments)}");
                }

                if (Configuration.handleScanCommand.Value && command.ToLower() == "scan") // Handle vanilla scan command  
                {
                    command = "mscan";
                }

                foreach (MCommand mCommand in mCommands)
                {
                    Log.LogDebug($"Checking command: {mCommand.command}");
                    if (!string.Equals(mCommand.command, command, StringComparison.OrdinalIgnoreCase)) continue;
                    Log.LogDebug($"Command {mCommand.command} matched a valid mCommand.");

                    if (!NetworkManager.Singleton.IsServer && string.Equals(mCommand.tag, "server", StringComparison.OrdinalIgnoreCase))
                    {
                        Log.LogDebug($"Command {mCommand.command} is a server-only command. Ignoring execution.");
                        return;
                    }

                    try
                    {
                        mCommand.execute(arguments);
                    }
                    catch (Exception e)
                    {
                        Log.LogError($"An error occurred while executing command {mCommand.command}: {e}");
                        Respond("An error occurred trying to process the command.");
                    }

                    Log.LogDebug($"Response: {response}");
                }

                if (response.IsNullOrWhiteSpace()) return;

                __result = ScriptableObject.CreateInstance<TerminalNode>();
                __result.displayText = response + "\n\n";
                __result.clearPreviousText = _clearPreviousText;

                response = "";
            }
            catch (Exception ex)
            {
                Log.LogError($"An error occurred while tryingt to process an mcommand {ex}");
                Respond("An error occurred trying to process the command.");
            }
        }
    }
}