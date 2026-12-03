using System.Collections.Generic;
using System.Runtime.Remoting.Messaging;
using AltStreamLib.EventSub.Chat.Models;
using BSP_AltStream.AltStreamEvents;
using CP_SDK.Chat.Interfaces;

namespace BSP_AltStream;

internal class AltStreamChatUser : IChatUser {
    public string Id { get; internal set; }
    public string UserName {get; internal set;}
    public string DisplayName {get; internal set;}
    public string PaintedName { get; internal set; }
    public string Color { get; internal set; }
    public bool IsBroadcaster { get; internal set; }
    public bool IsModerator { get; internal set; }
    public bool IsSubscriber { get; internal set; }
    public bool IsVip { get; internal set; } = false;
    public IChatBadge[] Badges { get; internal set; } = [];

    internal AltStreamChatUser(Author User) {
        Id = User.Id;
        UserName = User.ChannelName;
        DisplayName = User.DisplayName;
        
        if (UserName.ToLower() == DisplayName.ToLower()) {
            PaintedName = DisplayName;
        } else {
            PaintedName = $"{DisplayName} ({UserName})";
        }

        if (User.Color != null) {
            Color = User.Color;
        } else {
            Color = "#FE4904";
        }
        IsBroadcaster = User.Roles.Broadcaster;
        IsModerator = User.Roles.Moderator;
        IsSubscriber = User.Roles.ChannelSubscriber;
        if (PluginConfig.Instance.TreatAltStreamSupporterAsSubscriber) {
            if (User.Roles.AltstreamSubscriber) { IsSubscriber = true; }
        } else if (PluginConfig.Instance.TreatAltStreamSupporterAsVIP) {
            if (User.Roles.AltstreamSubscriber) { IsVip = true; }
        }
        List<IChatBadge> UserBadges = new();
        foreach (string badge in User.Badges) {
            switch (badge) {
                case "broadcaster":         UserBadges.Add(AltStreamBadges.Broadcaster);         break;
                case "altstreamSubscriber": UserBadges.Add(AltStreamBadges.AltStreamSubscriber); break;
                case "bot":                 UserBadges.Add(AltStreamBadges.Bot);                 break;
                case "moderator":           UserBadges.Add(AltStreamBadges.Moderator);           break;
                
                // Thanks Ashe :3
                case "channelSubscriber":   UserBadges.Add(AltStreamBadges.ChannelSubscriber);   break;


                // Staff info isn't in the API so this won't work, it was worth a try :D
                //case "altstreamStaff":      UserBadges.Add(AltStreamBadges.AltStreamStaff);      break;
                //case "staff":               UserBadges.Add(AltStreamBadges.AltStreamStaff);      break;
            }
        }
        Badges = UserBadges.ToArray();
    }
    internal AltStreamChatUser() { }
}