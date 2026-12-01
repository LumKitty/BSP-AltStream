using System.Runtime.Remoting.Messaging;
using AltStreamLib.EventSub.Chat.Models;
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
    public IChatBadge[] Badges => [];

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
    }
}