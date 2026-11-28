using System.Globalization;

namespace YMH219_ChatApp
{
    public class ChatMessage
    {
        private const char Separator = '|';
        private const string TimeFormat = "HH:mm:ss";

        public string Sender { get; }
        public string Text { get; }
        public DateTime Time { get; }

        public ChatMessage(string sender, string text, DateTime time)
        {
            Sender = sender;
            Text = text;
            Time = time;
        }

        public string ToLine()
        {
            string safeText = Text.Replace("\r", " ").Replace("\n", " ");
            string time = Time.ToString(TimeFormat, CultureInfo.InvariantCulture);

            return $"{Sender}{Separator}{time}{Separator}{safeText}";
        }

        public static ChatMessage? FromLine(string? line)
        {
            if (string.IsNullOrEmpty(line))
            {
                return null;
            }

            string[] parts = line.Split(Separator, 3);
            if(parts.Length != 3)
            {
                return null;
            }

            if (!DateTime.TryParseExact(parts[1], TimeFormat, CultureInfo.InvariantCulture,
                                        DateTimeStyles.None, out DateTime time))
            {
                return null;
            }

            return new ChatMessage(parts[0], parts[2], time);
        }

        public override string ToString()
        {
            return $"[{Time:HH:mm}] {Sender}: {Text}";
        }
    }
}