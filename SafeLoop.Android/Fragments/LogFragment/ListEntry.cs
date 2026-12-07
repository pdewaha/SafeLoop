using System;
namespace SafeLoop.Droid.Fragments.LogFragment
{
    public class ListEntry
    {

        public enum TYPE
        {
            COMMUNICATION = 1,
            LOGENTRY = 2
        };

        public long id;
        public TYPE type;

        public string tag;
        public DateTimeOffset datetime;
        public string message;
        public ViewUtils.ATTENTION_LEVEL attention;
        public object entry;

        public ListEntry()
        {
        }
    }
}
