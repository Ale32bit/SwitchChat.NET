using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace SwitchChatNet.Models.Events;

public class DiscordChatMessage : BaseEvent
{
    public string Text { get; set; }
    public string RawText { get; set; }
    
    [JsonConverter(typeof(SafeConverter<RenderedTextObject>))]
    public RenderedTextObject? RenderedText { get; set; }
    public string DiscordId { get; set; }
    public DiscordUser DiscordUser { get; set; }
    public bool Edited { get; set; }

}
