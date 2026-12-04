using AltStreamLib.Api.Models.v1;
using CP_SDK.Chat.Interfaces;
using CP_SDK.Chat.Services;
using CP_SDK.UI.Modals;
using CP_SDK_WebSocketSharp.Server;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading;
using UnityEngine;

namespace BSP_AltStream.Interfaces;

internal class AltStreamChatService : ChatServiceBase, IChatService {
    //WebSocketServer server;
    
    public string DisplayName {get;}= "AltStream";
    public Color AccentColor { get; } = new Color(254/256f, 73/265f, 4/256f);
    internal static AltStreamChatChannel channel;
    internal List<(IChatService,IChatChannel)> chans = new();
    public ReadOnlyCollection<(IChatService, IChatChannel)> Channels => chans.AsReadOnly();
    private Thread EventHandler;
    internal static AltStream objAltStream = new AltStream();

    public bool IsConnectedAndLive() {
        return AltStream.Connected && AltStream.Live;
    }
    public bool IsInTempChannel(string p_ChannelName) {
        return false;
    }

    public void JoinTempChannel(string p_GroupIdentifier, string p_ChannelName, string p_Prefix, bool p_CanSendMessage) {
        return;
    }

    public void LeaveAllTempChannel(string p_GroupIdentifier) {
        return;
    }

    public void LeaveTempChannel(string p_ChannelName) {
        return;
    }

    public string PrimaryChannelName() {
        return AltStream.ChannelName;
    }

    public void RecacheEmotes() {
        return;
    }

    public void SendTextMessage(IChatChannel p_Channel, string p_Message) {
        try {
            Functions.Log("ChatService SendTextMessage called");
            AltStream.SendChatMessage(p_Message);
        } catch (Exception Ex) {
            Functions.Log(Ex.ToString());
        }
    }

    public void Start() {
        try {
            EventHandler = new Thread(new ThreadStart(objAltStream.Connect));
            EventHandler.Name = "AltStream_ConnectBot";
            EventHandler.Start();
            
        } catch (Exception ex) {
            Plugin.Log.Error(ex.ToString());
        }
    }

    public void Stop() {
        objAltStream.Disconnect();
        //server.Stop();
    }

    public string WebPageHTML() {
        return "";
    }

    public string WebPageHTMLForm() {
        return "";
    }

    public string WebPageJS() {
        return "";
    }

    public string WebPageJSValidate() {
        return "";
    }

    public void WebPageOnPost(Dictionary<string, string> p_PostData) {
        return;
    }
}
