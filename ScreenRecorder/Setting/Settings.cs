using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace ScreenRecorder.Setting
{
    public class Settings : NotifyPropertyBase
    {
        public static Settings _instance;
        public static string CFG = "Capturax.json";
        private static readonly object SyncRoot = new object();
        public const string CapturaPathConstant = "%CAPTURA_PATH%";

        public static Settings Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (SyncRoot)
                    {
                        if (_instance == null)
                        {
                            _instance = new Settings();
                        }
                    }
                }

                return _instance;
            }
        }
        private Settings()
        {
            JsonConvert.DefaultSettings = () =>
                new JsonSerializerSettings
                {
                    Formatting = Formatting.Indented,
                    NullValueHandling = NullValueHandling.Ignore,
                    Converters = new JsonConverter[]
                    {
                        new StringEnumConverter { AllowIntegerValues = false },
                    },
                };
            Load();
        }
        static string _settingsDir;

        public static string SettingsDir
        {
            get
            {
                if (_settingsDir == null)
                {
                    var localSettings = Path.Combine(Utils.AppDir, "Settings");

                    if (Directory.Exists(localSettings))
                    {
                        _settingsDir = localSettings;
                    }
                    else
                    {
                        var appDataPath = Environment.GetFolderPath(
                            Environment.SpecialFolder.ApplicationData
                        );

                        _settingsDir = Path.Combine(appDataPath, nameof(ScreenRecorder));
                    }
                }

                if (!Directory.Exists(_settingsDir))
                    Directory.CreateDirectory(_settingsDir);

                return _settingsDir;
            }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    return;

                value = value.Replace(CapturaPathConstant, Utils.AppDir);

                _settingsDir = value;

                if (!Directory.Exists(_settingsDir))
                    Directory.CreateDirectory(_settingsDir);
            }
        }
        public static string GetPath() => Path.Combine(SettingsDir, CFG);

        private bool Load()
        {
            try
            {
                string path = GetPath();
                if (!File.Exists(path))
                {
                    File.Copy("./" + CFG, path);
                }
                var json = File.ReadAllText(GetPath());
                JsonConvert.PopulateObject(json, this);
                return true;
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        public VideoSettings Video { get; } = new VideoSettings();

        public AudioSettings Audio { get; } = new AudioSettings();

        [JsonIgnore]
        public int CurrentRegion
        {
            get => Get(1);
            set => Set(value);
        }

        [JsonIgnore]
        public bool ExpandState
        {
            get => Get(false);
            set => Set(value);
        }

        public List<Region> Regions { get; } = new List<Region>();

        public string OutPath
        {
            get => Get<string>();
            set { Set(value); }
        }

        public string GetOutputPath()
        {
            var path = OutPath;
            string DefaultOutDir() =>
                Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                    nameof(ScreenRecorder)
                );

            // If Output Dircetory is not set, fallback to default
            path = string.IsNullOrWhiteSpace(path)
                ? DefaultOutDir()
                : path.Replace(CapturaPathConstant, Utils.AppDir);

            // If drive is not present, fallback to default
            if (!Directory.Exists(Path.GetPathRoot(path)))
            {
                path = DefaultOutDir();
            }

            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }

            return path;
        }

        public string GetFileName(string Extension, string FileName = null)
        {
            if (FileName != null)
                return FileName;

            if (!Extension.StartsWith("."))
                Extension = $".{Extension}";

            var outPath = GetOutputPath();
            return Path.Combine(outPath, $"{DateTime.Now:yyyy-MM-dd-HH-mm-ss}{Extension}");
        }

        public string GetRegions()
        {
            var json = JsonConvert.SerializeObject(Regions, Formatting.None);
            return json;
        }
    }
}
