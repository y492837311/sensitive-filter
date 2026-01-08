using UnityEngine;
using UnityEditor;
using System.IO;
using System.Text;
using System.Collections.Generic;

namespace SensitiveWordSystem.Editor
{
    public class SensitivePacker
    {
        [MenuItem("Tools/敏感词系统/构建加密词库", false, 0)]
        public static void Build()
        {
            string scriptPath = AssetDatabase.GUIDToAssetPath(AssetDatabase.FindAssets("SensitivePacker")[0]);
            string packageRoot = Path.GetDirectoryName(Path.GetDirectoryName(scriptPath)); 

            string rawDataDir = Path.Combine(packageRoot, "RawData"); 
            
            if (!Directory.Exists(rawDataDir))
            {
                Debug.LogError($"找不到 RawData: {rawDataDir}");
                return;
            }
            
            string outputFile = Path.Combine(packageRoot, SensitiveConfig.OUTPUT_REL_PATH);
            string outputDir = Path.GetDirectoryName(outputFile);
            HashSet<string> uniqueWords = new HashSet<string>();
            foreach (var file in Directory.GetFiles(rawDataDir, "*.txt", SearchOption.AllDirectories))
            {
                foreach (var line in File.ReadAllLines(file))
                {
                    string w = line.Trim();
                    if (w.Length > 1) uniqueWords.Add(w);
                }
            }
            
            StringBuilder sb = new StringBuilder();
            var separator = SensitiveConfig.SEPARATOR;
            foreach (var w in uniqueWords)
            {
                sb.Append(w).Append(separator);
            }
            byte[] bytes = Encoding.UTF8.GetBytes(sb.ToString());

            byte[] key = SensitiveConfig.SECRET_KEY;
            for (int i = 0; i < bytes.Length; i++)
            {
                bytes[i] ^= key[i % key.Length];
            }

            if (!Directory.Exists(outputDir))
            {
                Directory.CreateDirectory(outputDir);
            }
            
            if (File.Exists(outputFile))
            {
                var attr = File.GetAttributes(outputFile);
                if ((attr & FileAttributes.ReadOnly) == FileAttributes.ReadOnly)
                    File.SetAttributes(outputFile, attr & ~FileAttributes.ReadOnly);
            }

            File.WriteAllBytes(outputFile, bytes);
            AssetDatabase.Refresh();
            Debug.Log($"构建成功！\n密钥来源: SensitiveSettings\n文件路径: {outputFile}");
        }
    }
}
