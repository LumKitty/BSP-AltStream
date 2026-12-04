using BSP_AltStream.Interfaces;
using AltStreamLib.Api.Models.Stickers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Threading.Tasks;

namespace BSP_AltStream {
    internal static class Functions {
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
