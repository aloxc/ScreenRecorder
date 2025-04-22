using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using MediaEncoder;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Linq;
using ScreenRecorder.Config;
using ScreenRecorder.Properties;
using ScreenRecorder.Regionor;

namespace ScreenRecorder
{
    public sealed class AppConfig : NotifyPropertyBase, IConfigFile, IDisposable
    {

        private static volatile AppConfig _instance;
        private static readonly object SyncRoot = new object();

        public static AppConfig Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (SyncRoot)
                    {
                        if (_instance == null)
                        {
                            _instance = new AppConfig();
                        }
                    }
                }

                return _instance;
            }
        }
        private static string configBaseName = "config.json";
        private readonly string _configFilePath = System.IO.Path.Combine(AppConstants.AppDataFolderPath, configBaseName);

        private readonly object _syncObject = new object();
        private ConfigFileSaveWorker _configFileSaveWorker;
        private volatile bool _isDisposed = false;

        private AppConfig()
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
            try
            {
                Load(_configFilePath);
            }
            catch { }

            _configFileSaveWorker = new ConfigFileSaveWorker(this, _configFilePath);

            this.PropertyChanged += (s, e) =>
            {
                _configFileSaveWorker?.SetModifiedConfigData();
            };

        }

        public void Save(string filePath)
        {
            lock (_syncObject)
            {
                var sortedProperties = JObject.FromObject(this).Properties().OrderBy(J => J.Name);
                var jobj = new JObject(sortedProperties.Cast<object>().ToArray());
                File.WriteAllText(filePath, jobj.ToString());
            }
        }
        public void Save()
        {
            Save(_configFilePath);
        }

        public void Load(string filePath)
        {
            lock (_syncObject)
            {
                if (!File.Exists(filePath))
                {
                    File.Copy("./" + configBaseName, filePath, true);
                }
                var json = File.ReadAllText(filePath);
                JsonConvert.PopulateObject(json, this);
                if(!Directory.Exists(RecordDirectory))
                {
                    RecordDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
                    Save(filePath);
                }
            }
        }


        private double _windowLeft;
        public double WindowLeft
        {
            get => Math.Max(0, _windowLeft);
            set => SetProperty(ref _windowLeft, value);
        }

        private double _windowTop;
        public double WindowTop
        {
            get => Math.Max(0, _windowTop);
            set => SetProperty(ref _windowTop, value);
        }

        [JsonIgnore]
        public int CurrentRegion
        {
            get => Get(1);
            set => Set(value);
        }
        public ObservableCollection<Region> Regions { get; set; }

        public ObservableCollection<string> Recents { get; set; }
        private string _selectedRecordFormat;

        public string SelectedRecordFormat
        {
            get => _selectedRecordFormat;
            set => SetProperty(ref _selectedRecordFormat, value);
        }


        private VideoCodec _selectedRecordVideoCodec;

        public VideoCodec SelectedRecordVideoCodec
        {
            get => _selectedRecordVideoCodec;
            set => SetProperty(ref _selectedRecordVideoCodec, value);
        }


        private AudioCodec _selectedRecordAudioCodec;

        public AudioCodec SelectedRecordAudioCodec
        {
            get => _selectedRecordAudioCodec;
            set => SetProperty(ref _selectedRecordAudioCodec, value);
        }


        private IEnumerable<int> _videoBitrates;
        [JsonIgnore]
        public IEnumerable<int> VideoBitrates
        {
            get
            {
                if (_videoBitrates == null)
                {
                    _videoBitrates = new int[]
                    {
                        1000000,
                        2000000,
                        3000000,
                        4000000,
                        5000000,
                        6000000,
                        7000000,
                        8000000,
                        9000000,
                        10000000,
                        15000000,
                        20000000,
                        30000000,
                    };
                }

                return _videoBitrates;
            }
        }


        private int _selectedRecordVideoBitrate;

        public int SelectedRecordVideoBitrate
        {
            get => _selectedRecordVideoBitrate;
            set => SetProperty(ref _selectedRecordVideoBitrate, value);
        }


        private IEnumerable<int> _audioBitrates;
        [JsonIgnore]
        public IEnumerable<int> AudioBitrates
        {
            get
            {
                if (_audioBitrates == null)
                {
                    _audioBitrates = new int[]
                    {
                        64000,
                        128000,
                        160000,
                        192000,
                        320000,
                    };
                }

                return _audioBitrates;
            }
        }


        private int _selectedRecordAudioBitrate;

        public int SelectedRecordAudioBitrate
        {
            get => _selectedRecordAudioBitrate;
            set => SetProperty(ref _selectedRecordAudioBitrate, value);
        }


        private IEnumerable<int> _recordFramerates;
        [JsonIgnore]
        public IEnumerable<int> RecordFramerates
        {
            get
            {
                if (_recordFramerates == null)
                {
                    _recordFramerates = new[]
                    {
                        15,
                        24,
                        25,
                        30,
                        48,
                        50,
                        60,
                        120,
                        144,
                    };
                }

                return _recordFramerates;
            }
        }


        private int _selectedRecordFrameRate;

        public int SelectedRecordFrameRate
        {
            get => _selectedRecordFrameRate;
            set => SetProperty(ref _selectedRecordFrameRate, value);
        }


        private string _recordDirectory;

        public string RecordDirectory
        {
            get => _recordDirectory;
            set => SetProperty(ref _recordDirectory, value);
        }

        private string _autoRenameDirectory;

        public string AutoRenameDirectory
        {
            get => _autoRenameDirectory;
            set => SetProperty(ref _autoRenameDirectory, value);
        }
        private string _autoRenameRemoveString;

        public string AutoRenameRemoveString
        {
            get => _autoRenameRemoveString;
            set => SetProperty(ref _autoRenameRemoveString, value);
        }
        private string _screenCaptureMonitor;

        public string ScreenCaptureMonitor
        {
            get => _screenCaptureMonitor;
            set => SetProperty(ref _screenCaptureMonitor, value);
        }


        private bool _screenCaptureCursorVisible;

        public bool ScreenCaptureCursorVisible
        {
            get => _screenCaptureCursorVisible;
            set => SetProperty(ref _screenCaptureCursorVisible, value);
        }

        private bool _autoRemoveBackgroundSound;

        public bool AutoRemoveBackgroundSound
        {
            get => _autoRemoveBackgroundSound;
            set => SetProperty(ref _autoRemoveBackgroundSound, value);
        }



        private bool _recordMicrophone;

        public bool RecordMicrophone
        {
            get => _recordMicrophone;
            set => SetProperty(ref _recordMicrophone, value);
        }
        
        public void Dispose()
        {
            try
            {
                lock (_syncObject)
                {
                    if (_isDisposed)
                        return;

                    _configFileSaveWorker?.Dispose();
                    _configFileSaveWorker = null;

                    _isDisposed = true;
                }
            }
            catch { }
        }

    }
}
