using StardewValley.Quests;

namespace OGJTransactions.Framework.Models.Info
{
    public class QuestInfo
    {
        public string? Name;

        public QuestInfo()
        {
        }

        public QuestInfo(IQuest quest)
        {
            this.Name = quest.GetName();
        }
    }
}
