using UnityEngine;
using UnityEditor;
using System.IO;
using System.Text.RegularExpressions;
using System.Collections.Generic;
using System.Text;

namespace SensitiveWordSystem.Editor
{
    public class LexiconCleaner
    {
        [MenuItem("Assets/敏感词系统 - 清洗选中文件", false, 10)]
        public static void CleanSelectedFile()
        {
            var selectedObject = Selection.activeObject;
            if (selectedObject == null) return;

            var assetPath = AssetDatabase.GetAssetPath(selectedObject);
            var fullPath = Path.GetFullPath(Path.Combine(Application.dataPath, "..", assetPath));

            if (!assetPath.EndsWith(".txt"))
            {
                EditorUtility.DisplayDialog("错误", "请选择一个 .txt 文本文件！", "OK");
                return;
            }

            if (!EditorUtility.DisplayDialog("警告", 
                $"即将清洗并【覆盖】以下文件：\n\n{assetPath}\n\n建议操作前先 Ctrl+D 备份一份！", 
                "确定覆盖", "取消"))
            {
                return;
            }

            var content = File.ReadAllText(fullPath);
            content = Regex.Replace(content, "[[]source:[^]]*[]]", " ");

            content = content.Replace(",", "\n");
            content = content.Replace("，", "\n");
            content = content.Replace("、", "\n");

            var rawLines = content.Split(new char[] { '\n', '\r' }, System.StringSplitOptions.RemoveEmptyEntries);
            
            var uniqueWords = new HashSet<string>();
            int removedCount = 0;

            foreach (var line in rawLines)
            {
                string word = line.Trim();
                if (string.IsNullOrEmpty(word) || word.Length < 2 || IsDigitsOnly(word) || word.Contains("source:"))
                {
                    removedCount++;
                    continue;
                }
                uniqueWords.Add(word);
            }

            List<string> sortedList = new List<string>(uniqueWords);
            sortedList.Sort();

            File.WriteAllLines(fullPath, sortedList.ToArray(), Encoding.UTF8);

            AssetDatabase.Refresh();
            EditorUtility.DisplayDialog("提示", $"清洗成功！\n" +
                                              $"文件: {assetPath}\n" +
                                              $"整理后词条数: {uniqueWords.Count}\n" +
                                              $"已移除垃圾数据: {removedCount}", "OK");
        }

        private static bool IsDigitsOnly(string str)
        {
            foreach (char c in str)
            {
                if (c is < '0' or > '9') return false;
            }
            return true;
        }
    }
}
