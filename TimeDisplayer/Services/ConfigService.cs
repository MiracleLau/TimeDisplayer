using System;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using TimeDisplayer.Models;

namespace TimeDisplayer.Services;

public class ConfigService
{
    private readonly string _configPath;
    private ConfigModel _config;

    public ConfigService()
    {
        var exePath = System.Reflection.Assembly.GetExecutingAssembly().Location;
        var exeDirectory = Path.GetDirectoryName(exePath);
        _configPath = Path.Combine(exeDirectory, "config.json");
    }

    public ConfigModel GetConfig()
    {
        if (_config == null)
        {
            LoadConfig();
        }
        return _config;
    }

    public async Task<ConfigModel> GetConfigAsync()
    {
        if (_config == null)
        {
            await LoadConfigAsync();
        }
        return _config;
    }

    public void LoadConfig()
    {
        try
        {
            if (File.Exists(_configPath))
            {
                var json = File.ReadAllText(_configPath);
                _config = JsonSerializer.Deserialize<ConfigModel>(json);
            }
            else
            {
                _config = CreateDefaultConfig();
                SaveConfig();
            }
        }
        catch (Exception ex)
        {
            // 如果加载失败，使用默认配置
            _config = CreateDefaultConfig();
        }
    }

    public async Task LoadConfigAsync()
    {
        try
        {
            if (File.Exists(_configPath))
            {
                var json = await File.ReadAllTextAsync(_configPath);
                _config = JsonSerializer.Deserialize<ConfigModel>(json);
            }
            else
            {
                _config = CreateDefaultConfig();
                await SaveConfigAsync();
            }
        }
        catch (Exception ex)
        {
            // 如果加载失败，使用默认配置
            _config = CreateDefaultConfig();
        }
    }

    public void SaveConfig()
    {
        try
        {
            var json = JsonSerializer.Serialize(_config, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(_configPath, json);
        }
        catch (Exception ex)
        {
            // 保存失败时静默处理
        }
    }

    public async Task SaveConfigAsync()
    {
        try
        {
            var json = JsonSerializer.Serialize(_config, new JsonSerializerOptions { WriteIndented = true });
            await File.WriteAllTextAsync(_configPath, json);
        }
        catch (Exception ex)
        {
            // 保存失败时静默处理
        }
    }

    public void UpdateConfig(ConfigModel newConfig)
    {
        _config = newConfig;
        SaveConfig();
    }

    public async Task UpdateConfigAsync(ConfigModel newConfig)
    {
        _config = newConfig;
        await SaveConfigAsync();
    }

    private ConfigModel CreateDefaultConfig()
    {
        return new ConfigModel
        {
            WindowWidth = 400,
            WindowHeight = 100,
            BackgroundColor = "#000000",
            FontColor = "#FFFFFF",
            Opacity = 1.0,
            FontSize = 25,
            IsTopmost = true
        };
    }
}