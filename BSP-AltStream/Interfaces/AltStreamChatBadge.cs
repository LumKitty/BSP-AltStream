using CP_SDK.Chat.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BSP_AltStream.Interfaces {
    internal class AltStreamChatBadge : IChatBadge {
        public string Id { get; internal set; }
        public string Name { get; internal set; }
        public EBadgeType Type { get; internal set; }
        public string Content { get; internal set; }
        internal AltStreamChatBadge(string _Id, string _Name, EBadgeType _Type, string _Content) {
            Id = _Id;
            Name = _Name;
            Type = _Type;
            Content = _Content;
        }
    }

    internal static class AltStreamBadges {
        internal static AltStreamChatBadge Broadcaster         = new("lkalts_broadcaster", "Broadcaster",          EBadgeType.Emoji, "🎥");
        internal static AltStreamChatBadge AltStreamSubscriber = new("lkalts_altsub",      "AltStream Subscriber", EBadgeType.Image, "https://altstream.online/logo_ashe_big.gif");
        internal static AltStreamChatBadge Bot                 = new("lkalts_bot",         "Bot",                  EBadgeType.Emoji, "🤖");
        internal static AltStreamChatBadge Moderator           = new("lkalts_mod",         "Moderator",            EBadgeType.Emoji, "⛊");
        internal static AltStreamChatBadge ChannelSubscriber   = new("lkalts_sub",         "Channel Subscriber",   EBadgeType.Emoji, "💲");
        internal static AltStreamChatBadge AltStreamStaff      = new("lkalts_staff",       "AltStream Staff",      EBadgeType.Emoji, "🛠");
    }

    


}
