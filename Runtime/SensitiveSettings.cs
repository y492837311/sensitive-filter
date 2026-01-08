using UnityEngine;
using System.Text;

namespace SensitiveWordSystem
{
    [CreateAssetMenu(fileName = "SensitiveSettings", menuName = "敏感词系统/创建配置文件")]
    public class SensitiveSettings : ScriptableObject
    {
        [Header("加密设置")]
        [Tooltip("加密混淆用的密钥")]
        public string SecretKeyString = "Flochen_Super_Secret_Key_2026";

        [Header("文件路径设置 (相对于 Resources)")]
        [Tooltip("运行时加载加密数据的路径 (不带 .bytes 后缀)")]
        public string RelativeLoadPath = "SensitiveData/lexicon";
        
        [Header("分隔符设置")]
        [Tooltip("推荐使用 '|' (竖线)。如果想用二进制0 (Null)，请留空或输入 '\\0'")]
        public string Separator = "|";
        public char GetSeparatorChar()
        {
            if (string.IsNullOrEmpty(Separator)) return '\0';

            if (Separator == "\\0") return '\0';

            return Separator[0];
        }
        
        public byte[] GetKeyBytes()
        {
            if (string.IsNullOrEmpty(SecretKeyString))
                return Encoding.UTF8.GetBytes("Default_Key");
            return Encoding.UTF8.GetBytes(SecretKeyString);
        }
    }
}