using UnityEngine;

namespace SensitiveWordSystem
{
    public static class SensitiveConfig
    {
        private static SensitiveSettings _settings;
        private static SensitiveSettings Settings
        {
            get
            {
                if (_settings == null)
                {
                    _settings = Resources.Load<SensitiveSettings>("SensitiveSettings");
                    if (_settings == null)
                    {
                        Debug.LogError("致命错误：在 Resources 目录下找不到 'SensitiveSettings' 配置文件！请创建该文件。");
                        _settings = ScriptableObject.CreateInstance<SensitiveSettings>();
                    }
                }
                return _settings;
            }
        }

        public static byte[] SECRET_KEY => Settings.GetKeyBytes();
        public static string RUNTIME_LOAD_PATH => Settings.RelativeLoadPath;
        public static char SEPARATOR => Settings.GetSeparatorChar();
        public static string OUTPUT_REL_PATH => "Resources/" + Settings.RelativeLoadPath + ".bytes";
    }
}