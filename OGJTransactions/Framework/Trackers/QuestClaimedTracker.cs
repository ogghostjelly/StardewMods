using System;
using System.Collections.Generic;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;
using StardewValley.Quests;
using StardewValley.SpecialOrders;
using OGJTransactions.Framework.Utils;

namespace OGJTransactions.Framework.Trackers
{
    public class QuestClaimedEventArgs : TrackerEventArgs
    {
        public readonly Farmer Player;
        public readonly IQuest Quest;
        public readonly bool IsSpecialOrder;

        public QuestClaimedEventArgs(Farmer player, IQuest quest, bool isSpecialOrder)
        {
            this.Player = player;
            this.Quest = quest;
            this.IsSpecialOrder = isSpecialOrder;
        }

        public override string ToDebugString() => $"{(this.IsSpecialOrder ? "Special order" : "Quest")} '{this.Quest.GetName()}' claimed by '{this.Player?.displayName}'";
    }

    public class QuestClaimedTracker : Tracker<QuestClaimedEventArgs>
    {
        private HashSet<IQuest> connections = new HashSet<IQuest>();

        public QuestClaimedTracker(IModHelper Helper, IMonitor Monitor) : base(Helper, Monitor)
        {
            Helper.Events.GameLoop.SaveLoaded += GameLoop_SaveLoaded;
            FarmerInitializer.Connect(InitializeFarmer);
        }

        void GameLoop_SaveLoaded(object? sender, SaveLoadedEventArgs e)
        {
            Game1.player.team.specialOrders.OnElementChanged += (list, index, oldValue, newValue) =>
            {
                ConnectSpecialOrder(newValue);
            };

            Game1.player.team.specialOrders.OnArrayReplaced += (list, before, after) =>
            {
                foreach (var value in after)
                {
                    ConnectSpecialOrder(value);
                }
            };

            foreach (var order in Game1.player.team.specialOrders)
            {
                ConnectSpecialOrder(order);
            }
        }

        void ConnectSpecialOrder(SpecialOrder order)
        {
            if (order != null && !connections.Contains(order))
            {
                order.participants.OnValueRemoved += (key, value)
                    => OnSpecialOrderParticipantRemoved(key, order);

                connections.Add(order);
            }
        }
        
        void ConnectQuest(Farmer farmer, Quest quest)
        {
            if (quest != null && !connections.Contains(quest))
            {
                quest.destroy.fieldChangeEvent += (field, oldValue, newValue)
                    => OnQuestDestroyChanged(farmer, quest, oldValue, newValue);

                connections.Add(quest);
            }
        }

        void InitializeFarmer(Farmer farmer)
        {
            foreach (var value in farmer.questLog)
            {
                ConnectQuest(farmer, value);
            }

            farmer.questLog.OnElementChanged += (list, index, oldQuest, newQuest)
                => ConnectQuest(farmer, newQuest);

            farmer.questLog.OnArrayReplaced += (list, before, after) =>
            {
                foreach (var value in after)
                {
                    ConnectQuest(farmer, value);
                }
            };
        }

        void OnQuestDestroyChanged(Farmer player, Quest quest, bool oldValue, bool newValue)
        {
            if (!(!oldValue && newValue))
            {
                return;
            }

            if (!quest.completed.Value)
            {
                return;
            }

            OnFired(new QuestClaimedEventArgs(
                player: player,
                quest: quest,
                isSpecialOrder: false));
        }

        private void OnSpecialOrderParticipantRemoved(long playerId, SpecialOrder order)
        {
            OnFired(new QuestClaimedEventArgs(
                player: Game1.GetPlayer(playerId, onlyOnline: true) ?? Game1.MasterPlayer,
                quest: order,
                isSpecialOrder: true));
        }
    }
}
