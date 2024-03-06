using System;
using StardewValley;
using StardewValley.Quests;

namespace OGJTransactions.Framework.Events
{
    public class QuestClaimedEventArgs : EventArgs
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

        public string ToDebugString() => $"{(this.IsSpecialOrder ? "Special Order" : "Quest")} Claimed | {this.Player.Name} | {this.Quest.GetName()}";
    }
}
