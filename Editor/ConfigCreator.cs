using UnityEngine;
using UnityEditor;
using System.IO;

namespace SensitiveWordSystem.Editor
{
    public class ConfigCreator
    {
        [MenuItem("Tools/敏感词系统/创建配置文件")]
        public static void CreateConfig()
        {
            var scriptPath = AssetDatabase.GUIDToAssetPath(AssetDatabase.FindAssets("ConfigCreator")[0]);
            var packageRoot = Path.GetDirectoryName(Path.GetDirectoryName(scriptPath)); 
            var resPath = Path.Combine(packageRoot, "Resources"); 
            if (!Directory.Exists(resPath))
            {
                resPath = "Assets/Resources";
                if (!Directory.Exists(resPath))
                {
                    Directory.CreateDirectory(resPath);
                }
            }

            var fullPath = resPath + "/SensitiveSettings.asset";
            if (File.Exists(fullPath))
            {
                EditorUtility.DisplayDialog("提示", $"配置文件已存在！\n位置: {fullPath}", "OK");
                Selection.activeObject = AssetDatabase.LoadAssetAtPath<SensitiveSettings>(fullPath);
                return;
            }

            var asset = ScriptableObject.CreateInstance<SensitiveSettings>();
            AssetDatabase.CreateAsset(asset, fullPath);
            AssetDatabase.SaveAssets();

            Selection.activeObject = asset;
            Debug.Log($"配置文件已创建: {fullPath}");
        }
    }
}
