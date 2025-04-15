using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Text;
using System.Windows;
using System.Xml;

namespace ScreenRecorder.Config
{
    public sealed class Config
    {

        /// <summary>
        /// </summary>
        /// <param name="path"></param>
        /// <returns></returns>
        public static Dictionary<string, string> LoadFromFile(string path, bool useBackup = false)
        {
            try
            {
                if (File.Exists(path))
                {
                    var dicConfig = new Dictionary<string, string>();
                    using (var xmlReadData = new XmlTextReader(path))
                    {
                        while (xmlReadData.Read())
                        {
                            if (xmlReadData.NodeType == XmlNodeType.Element && xmlReadData.Name != "Config")
                            {
                                dicConfig.Add(xmlReadData.Name, xmlReadData.ReadString());
                            }
                        }

                        xmlReadData.Close();
                    }

                    if (useBackup)
                    {
                        try
                        {
                            File.Copy(path, path + ".backup", true);
                        }
                        catch { }
                    }

                    return dicConfig;
                }else
                {
                }
            }
            catch { }

            if (useBackup)
            {
                try
                {
                    var dicConfig = LoadFromFile(path + ".backup");
                    if (dicConfig != null)
                    {
                        File.Copy(path + ".backup", path, true);
                    }

                    return dicConfig;
                }
                catch { }
            }

            return null;
        }


        /// <summary>
        ///     사전에 해당하는 key값이 있으면 값을 리턴하고, 없으면 defaultValue를 리턴한다
        /// </summary>
        /// <param name="dicConfig">사전</param>
        /// <param name="key">키</param>
        /// <param name="defaultValue">key가 사전에 없을시 리턴하는 값</param>
        /// <returns></returns>
        public static string LoadConfigItem(Dictionary<string, string> dicConfig, string key, string defaultValue)
        {
            if (dicConfig != null && dicConfig.ContainsKey(key))
            {
                return dicConfig[key];
            }

            return defaultValue;
        }

    }
}
