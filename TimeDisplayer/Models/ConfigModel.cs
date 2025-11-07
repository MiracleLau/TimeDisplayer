using System;
using System.Text.Json.Serialization;

namespace TimeDisplayer.Models;

public class ConfigModel
{
    [JsonPropertyName("window_width")]
    public int WindowWidth { get; set; } = 400;

    [JsonPropertyName("window_height")]
    public int WindowHeight { get; set; } = 100;

    [JsonPropertyName("background_color")]
    public string BackgroundColor { get; set; } = "#000000";

    [JsonPropertyName("font_color")]
    public string FontColor { get; set; } = "#FFFFFF";

    [JsonPropertyName("opacity")]
    public double Opacity { get; set; } = 1.0;

    [JsonPropertyName("font_size")]
    public int FontSize { get; set; } = 25;

    [JsonPropertyName("is_topmost")]
    public bool IsTopmost { get; set; } = true;

    [JsonPropertyName("window_title")]
    public string WindowTitle { get; set; } = "TimeDisplayer";
}