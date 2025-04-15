using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Linq;

namespace ScreenRecorder.Setting
{
    public class SettingsEx : NotifyPropertyBase
    {
        static SettingsEx()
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
        }

        public SettingsEx(Settings settings, List<RegionEx> regions)
        {
            Audio = settings.Audio;
            Video = settings.Video;
            Regions = regions;
            OutPath = settings.OutPath;
        }

        public SettingsEx(Settings settings)
        {
            Audio = settings.Audio;
            Video = settings.Video;
            OutPath = settings.OutPath;
            Regions = new List<RegionEx>();
            for (int i = 0; i < settings.Regions.Count; i++)
            {
                Region region = settings.Regions[i];
                RegionEx ex = new RegionEx(
                    region.RegionName,
                    region.Left,
                    region.Top,
                    region.Width,
                    region.Height
                );
                Regions.Add(ex);
            }
        }

        public bool Save()
        {
            try
            {
                var sortedProperties = JObject.FromObject(this).Properties().OrderBy(J => J.Name);
                var jobj = new JObject(sortedProperties.Cast<object>().ToArray());
                File.WriteAllText(Settings.GetPath(), jobj.ToString());
                return true;
            }
            catch
            {
                return false;
            }
        }

        public VideoSettings Video { get; set; }

        public AudioSettings Audio { get; set; }

        public List<RegionEx> Regions { get; set; }

        public string OutPath { get; set; }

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
                : path.Replace(Settings.CapturaPathConstant, Utils.AppDir);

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

        public string GetRegions()
        {
            var json = JsonConvert.SerializeObject(Regions, Formatting.None);
            return json;
        }
    }
}
