using System;

namespace Vassalia.Content
{
    [Serializable]
    public struct LocalizedTextKey
    {
        public string table;
        public string entry;

        public LocalizedTextKey(string table, string entry)
        {
            this.table = table;
            this.entry = entry;
        }

        public bool IsValid => !string.IsNullOrWhiteSpace(table) && !string.IsNullOrWhiteSpace(entry);
    }
}
