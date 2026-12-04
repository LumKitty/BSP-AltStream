using AltStreamLib.Api.Models.Chat;
using AltStreamLib.Api.Models.Stickers;
using AltStreamLib.Api.Models.User_Settings;
using AltStreamLib.Api.Models.v1;
using BSP_AltStream.Interfaces;
using CP_SDK.Chat.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Threading.Tasks;

namespace BSP_AltStream {
    internal static class Functions {
        internal static Dictionary<String, AltStreamChatUser> Users = new();

        internal static async Task<AltStreamChatUser> GetUser(AltStreamLib.EventSub.Chat.Models.Author User) {
            AltStreamChatUser Result;
            if (!Users.TryGetValue(User.ChannelName, out Result)) {
                Result = new AltStreamChatUser(User);
                UserSettingsResponse UserDetails = await AltStream.AltApiClient.GetUserSettingsInfoAsync(User.ChannelName);
                Result.IsStaff = UserDetails.IsSiteAdmin;
                Users.Add(User.ChannelName, Result);
            }

            // Update things that may have changed since last time we saw this user
            Result.IsModerator = User.Roles.Moderator;
            Result.IsSubscriber = User.Roles.ChannelSubscriber;
            if (PluginConfig.Instance.TreatAltStreamSupporterAsSubscriber) {
                if (User.Roles.AltstreamSubscriber) { Result.IsSubscriber = true; }
            } else if (PluginConfig.Instance.TreatAltStreamSupporterAsVIP) {
                if (User.Roles.AltstreamSubscriber) { Result.IsVip = true; }
            }

            // Create user badge list (Badges are displayed in reverse order of when they are added to list)
            List<IChatBadge> UserBadges = new();
            if (Result.IsStaff) {               UserBadges.Add(AltStreamBadges.AltStreamStaff); }
            foreach (string badge in User.Badges) {
                switch (badge) {
                    case "broadcaster":         UserBadges.Add(AltStreamBadges.Broadcaster);         break;
                    case "bot":                 UserBadges.Add(AltStreamBadges.Bot);                 break;
                    case "moderator":           UserBadges.Add(AltStreamBadges.Moderator);           break;
                    case "channelSubscriber":   UserBadges.Add(AltStreamBadges.ChannelSubscriber);   break;  // Thanks Ashe :3
                    case "altstreamSubscriber": UserBadges.Add(AltStreamBadges.AltStreamSubscriber); break;
                }
            }
            Result.Badges = UserBadges.ToArray();

            return Result;
        }

        internal static void Log(string Message) {
            Plugin.Log.Debug(Message);
        }
        internal static void ErrorHandler(Exception ex) {
            Plugin.Log.Error(ex.ToString());
        }

        internal static AltStreamChatEmote[] GetEmotes(String message, ref Dictionary<string, Sticker> Stickers) {
            List<AltStreamChatEmote> Emotes = new List<AltStreamChatEmote>();
            int i;
            int j;
            int len = message.Length - 1;
            string temp;
            Sticker tempsticker;

            i = message.IndexOf(':');
             
            while (i >= 0 && i < len) {
                j = message.IndexOf(':', i + 1);
                if (j >= 0) {
                    temp = message.Substring(i, j - i + 1);
                    //Plugin.Log.Debug($"Found potential emote: {temp}");
                    if (Stickers.TryGetValue(temp, out tempsticker)) {
                        //Plugin.Log.Debug($"Added emote: {temp}");
                        Emotes.Add(new AltStreamChatEmote(tempsticker, i, j));
                        i = message.IndexOf(':', j + 1);
                    } else {
                        i++;
                    }
                    
                } else {
                    i = len;
                }
            }
            Emotes.Sort((a, b) => b.StartIndex - a.StartIndex);
            return Emotes.ToArray();
        }
    }
}
