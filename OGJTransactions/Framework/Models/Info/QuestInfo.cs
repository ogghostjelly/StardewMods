using Newtonsoft.Json;
using StardewValley.Quests;

namespace OGJTransactions.Framework.Models.Info
{
    public class QuestInfo
    {
        public readonly string Name;

        [JsonConstructor]
        public QuestInfo(string name)
        {
            this.Name = name;
        }

        public QuestInfo(IQuest quest)
            : this(quest.GetName()) { }
    }
}
