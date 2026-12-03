using AltStreamLib;
using AltStreamLib.Api;
using AltStreamLib.Api.Models.Chat;
using AltStreamLib.Api.Models.Stickers;
using AltStreamLib.Api.Models.User_Settings;
using AltStreamLib.Api.Models.v1;
using AltStreamLib.Api.Models.v2;
using AltStreamLib.EventSub;
using AltStreamLib.EventSub.Chat.Models;
using AltStreamLib.Logging;
using BSP_AltStream.AltStreamEvents;
using CP_SDK.Chat;
using CP_SDK.UI.Modals;
using CP_SDK_WebSocketSharp;
using IPA.Config.Data;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Runtime;
using System.Runtime.Remoting.Contexts;
using System.Threading;
using static BSP_AltStream.Functions;
using static UnityEngine.UIElements.UxmlAttributeDescription;

namespace BSP_AltStream {
    internal class AltStream {
        private const int ConnectionTimeout = 120;
        internal static string ChannelName = "unknown";
        //internal static AltStreamLib.Api.ApiClient AltAPI = new(PluginConfig.Instance.BotToken);
        internal static bool Connected = false;
        internal static bool Live = false;
        internal static int Viewers = 0;
        internal static EventSubClient AltEventClient;
        internal static ApiClient AltApiClient;
        internal static AltStreamLib.Logging.Logger logger = new AltStreamLib.Logging.Logger();
        internal static System.Timers.Timer ChannelStatusPoller;

        internal static Dictionary<String, AltStreamLib.Api.Models.Stickers.Sticker> Stickers = new Dictionary<string, AltStreamLib.Api.Models.Stickers.Sticker>();

        internal static AltStreamChatChannel chan;
        //AltStreamChatEmote FakeEmote = new AltStreamChatEmote("dfdsfadsfdsafdsf", "https://altstream.online/logo_ashe_big.gif", 420, 69);
        internal static AltStreamChatUser SystemAnnouncement;

        internal async void Connect() {
            try {
                if (SystemAnnouncement == null) {
                    SystemAnnouncement = new AltStreamChatUser();
                    SystemAnnouncement.Id = "lkalts_systemannouncement";
                    SystemAnnouncement.UserName = "systemannouncement";
                    SystemAnnouncement.DisplayName = "⚠ System Announcement";
                    SystemAnnouncement.PaintedName = "⚠ System Announcement";
                    SystemAnnouncement.Color = "#EF4444";
                    SystemAnnouncement.IsBroadcaster = false;
                    SystemAnnouncement.IsModerator = false;
                    SystemAnnouncement.IsSubscriber = false;
                }
                if (AltEventClient == null) {
                    Log("Connecting to AltStream");
                    Plugin.service.m_OnSystemMessageCallbacks?.InvokeAll(Plugin.service, "Connecting to AltStream");
                    AltApiClient = new ApiClient(PluginConfig.Instance.BotToken); // cookiesJson for full auth only needed in api
                    Plugin.Log.Debug($"Getting channel info using bot token");
                    Bearer bearer = await AltApiClient.GetTokenBearerAsync(PluginConfig.Instance.BotToken);
                    ChannelName = bearer.Channel;
                    chan = new AltStreamChatChannel(ChannelName);
                    AltStreamChatService.channel = chan;
                    Plugin.service.m_OnLoginCallbacks.InvokeAll(Plugin.service);
                }

                if (ChannelStatusPoller == null) {
                    ChannelStatusPoller = new System.Timers.Timer(60000);
                    ChannelStatusPoller.Elapsed += ChannelStatusPoller_Elapsed;
                    ChannelStatusPoller.AutoReset = true;
                    ChannelStatusPoller.Start();
                }

                if (AltEventClient == null) {
                    AltEventClient = new EventSubClient(ChannelName, PluginConfig.Instance.BotToken);

                    AltEventClient.OnMessageReceived += AltEventClient_OnMessageReceived;   //working
                    AltEventClient.OnHighlightReceived += AltEventClient_OnHighlightReceived;   //working
                    AltEventClient.OnSystemMessageReceived += AltEventClient_OnSystemMessageReceived;   //untested

                    AltEventClient.OnRaidReceived += AltEventClient_OnRaidReceived;   // working
                    AltEventClient.OnFollowReceived += AltEventClient_OnFollowReceived;   // working
                    AltEventClient.OnRedemptionReceived += AltEventClient_OnRedemptionReceived;   // working
                    AltEventClient.OnUnhandledReceived += AltEventClient_OnUnhandledReceived;   // probably working
                    AltEventClient.OnSubscriptionReceived += AltEventClient_OnSubscriptionReceived;   // untested
                    AltEventClient.OnTipReceived += AltEventClient_OnTipReceived;   // untested

                    AltEventClient.OnConnected += AltEventClient_OnConnected;
                    AltEventClient.OnDisconnected += AltEventClient_OnDisconnected;
                    AltEventClient.OnTimeout += AltEventClient_OnTimeout;
                }

                await AltEventClient.ConnectAsync();
                UpdateChannelStatus();
                Plugin.service.m_OnSystemMessageCallbacks.InvokeAll(Plugin.service, "Getting AltStream sticker info");
                StickersResponse _StickersResponse = await AltApiClient.GetStickersAsync();
                foreach (AltStreamLib.Api.Models.Stickers.Sticker sticker in _StickersResponse.Stickers) {
                    if (Stickers.TryAdd($":{sticker.Name}:", sticker)) {
                        ;
                    } else {
                        Plugin.Log.Debug($"Duplicate sticker: {sticker.Name} - {sticker.Url}");
                    }
                }
                Plugin.service.m_OnSystemMessageCallbacks.InvokeAll(Plugin.service, $"Got info for {Stickers.Count} AltStream stickers");

                
            } catch (Exception e) {
                Plugin.service.m_OnSystemMessageCallbacks.InvokeAll(Plugin.service, e.ToString());
            }
        }

        private void AltEventClient_OnTimeout() {
            Plugin.service.m_OnSystemMessageCallbacks.InvokeAll(Plugin.service, "Timed out... reconnecting");
        }

        private static async void UpdateChannelStatus() {
            ChannelResponse Response = await AltStream.AltApiClient.GetChannelInfoAsync(AltStream.ChannelName);
            Live = Response.Stream.IsLive;
            Viewers = Response.Stream.Viewers;
            Plugin.service.m_OnLiveStatusUpdatedCallbacks.InvokeAll(Plugin.service, chan, Live, Viewers);
        }

        private void ChannelStatusPoller_Elapsed(object sender, System.Timers.ElapsedEventArgs e) {
            UpdateChannelStatus();
        }

        private void AltEventClient_OnTipReceived(Data obj) {
            AltStreamChatUser usr = new AltStreamChatUser(obj.Author);
            //Plugin.service.m_OnChannelBitsCallbacks?.InvokeAll(Plugin.service, chan, usr, obj.Kofi.Amount);
            Plugin.service.m_OnSystemMessageCallbacks.InvokeAll(Plugin.service, $"{obj.FollowedBy.DisplayName} donated {obj.Kofi.CurrencyCode}{obj.Kofi.Amount}");
        }

        private void AltEventClient_OnSubscriptionReceived(Data obj) {
            AltStreamChatUser usr = new AltStreamChatUser(obj.Author);
            AltStreamSubscriptionEvent sub = new AltStreamSubscriptionEvent();
            sub.DisplayName = obj.Author.DisplayName;
            sub.SubPlan = obj.Kofi.TierName;
            Plugin.service.m_OnChannelSubscriptionCallbacks.InvokeAll(Plugin.service, chan, usr, sub);
        }

        private void AltEventClient_OnFollowReceived(Data obj) {
            Log($"* {obj.FollowedBy.DisplayName} followed");
            Plugin.service.m_OnSystemMessageCallbacks.InvokeAll(Plugin.service, $"{obj.FollowedBy.DisplayName} followed");
        }

        internal void Disconnect() {
            AltEventClient.DisconnectAsync();
        }

        private void AltEventClient_OnUnhandledReceived(Data obj) {
            Log("Unrecognised Event:");
            Log(Newtonsoft.Json.JsonConvert.SerializeObject(obj));
        }

        private void AltEventClient_OnRedemptionReceived(Data obj) {
            //AltStreamLib.EventSub.Chat.Models.Events.Redemption RedeemEvent = (AltStreamLib.EventSub.Chat.Models.Events.Redemption)obj.Event;
            AltStreamLib.EventSub.Chat.Models.Redemption RedeemEvent = obj.Redemption;
            Log($"* {RedeemEvent.From.ChannelName} redeemed \"{RedeemEvent.RewardName}\" for {RedeemEvent.Cost} {RedeemEvent.PointsName}");

            if (String.IsNullOrEmpty(RedeemEvent.UserInput)) {
                Plugin.service.m_OnSystemMessageCallbacks.InvokeAll(Plugin.service, $"{RedeemEvent.From.DisplayName} redeemed {RedeemEvent.RewardName}");
            } else {
                Plugin.service.m_OnSystemMessageCallbacks.InvokeAll(Plugin.service, $"{RedeemEvent.From.DisplayName} redeemed {RedeemEvent.RewardName} ({RedeemEvent.UserInput})");
            }
        }

        private void AltEventClient_OnRaidReceived(Data obj) {
            //AltStreamLib.EventSub.Chat.Models.Events.RaidIncoming RaidEvent = (AltStreamLib.EventSub.Chat.Models.Events.RaidIncoming)obj.Event;
            Raid RaidEvent = obj.Raid;
            
            Log($"* {RaidEvent.From.DisplayName} raided with {RaidEvent.Viewers}");
            
            Plugin.service.m_OnSystemMessageCallbacks.InvokeAll(Plugin.service, $"{RaidEvent.From.DisplayName} raided with {RaidEvent.Viewers} viewers");
            //AltStreamChatUser usr = new AltStreamChatUser(obj.Raid.From);
            //Plugin.service.m_OnChannelRaidCallbacks?.InvokeAll(Plugin.service, chan, usr, RaidEvent.Viewers); // IDK why the OnChannelRaidCallback doesn't work!
        }

        private void AltMessageReceived(Data Context, bool Highlighted = false, bool SystemMessage = false) {

            try {
                // Convert to BeatSaber message object

                AltStreamChatMessage msg = new AltStreamChatMessage();

                msg.Channel = chan;
                msg.IsHighlighted = Highlighted;
                msg.IsSystemMessage = false; // Setting this true seems to make the message not appear at all
                msg.Message = Context.Message.Text;

                if (!SystemMessage) {
                    AltStreamChatUser usr = new AltStreamChatUser(Context.Author);
                    msg.Sender = usr;
                    msg.Id = Context.Message.Id;
                    if (Context.Message.Sticker != null) {
                        msg.IsGiganticEmote = true;
                        msg.Message = $":{Context.Message.Sticker.Name}:";
                        //AltStreamChatEmote Emote = new AltStreamChatEmote($":{Context.Message.Sticker.Name}:", $"https://altstream.online{Context.Message.Sticker.Url}?", 0, Context.Message.Sticker.Name.Length+1);
                        List<AltStreamChatEmote> Emotes = new List<AltStreamChatEmote>();
                        Emotes.Add(new AltStreamChatEmote($":{Context.Message.Sticker.Name}:", $"https://altstream.online{Context.Message.Sticker.Url}", 0, Context.Message.Sticker.Name.Length + 1));
                        msg.Emotes = Emotes.ToArray();
                    } else {
                        msg.Emotes = GetEmotes(Context.Message.Text, ref Stickers);
                    }
                } else {
                    Log($"Received System message: {Newtonsoft.Json.JsonConvert.SerializeObject(Context)}");
                    msg.Sender = SystemAnnouncement;
                    Log("Assigning ID");
                    msg.Id = Context.Id;
                }
                Log("Sending message");
                Plugin.service.m_OnTextMessageReceivedCallbacks?.InvokeAll(Plugin.service, msg);
            } catch (Exception ex) {
                Log(ex.ToString());
            }
        }
        private void AltEventClient_OnMessageReceived(Data message)       { AltMessageReceived(message); }
        private void AltEventClient_OnHighlightReceived(Data message)     { AltMessageReceived(message, true); }
        private void AltEventClient_OnSystemMessageReceived(Data message) { AltMessageReceived(message, true, true); }

        private void AltEventClient_OnConnected() {
            Connected = true;
            Log($"Connected to channel {ChannelName}");
            Plugin.service.m_OnJoinRoomCallbacks?.InvokeAll(Plugin.service, chan);
        }
        private void AltEventClient_OnDisconnected() {
            Connected = false;
            Log("Disconnected.");
            Plugin.service.m_OnLeaveRoomCallbacks?.InvokeAll(Plugin.service, chan);
        }

        internal static async void SendChatMessage(string Message) {
            try {
                await AltApiClient.SendChatMessageAsync(ChannelName, Message); // AltAPI depends on System.Memory.dll and Beat Sabe
            } catch (Exception Ex) {
                Log("ERROR: " + Ex.ToString());
            }
        }

        internal static void SendWhisper(string Message, string UserName) {

        }

        internal static void Logger_OnLog(LogMessage obj) {
            if (obj.Message != "PING") {
                Plugin.Log.Debug($"AltStreamLib: {obj.Message}");
            }
        }
    }
}
