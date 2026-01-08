using System;
using System.Buffers;
using UnityEngine;
using System.Collections.Generic;
using System.Text;
using VContainer.Unity;

namespace SensitiveWordSystem
{
    public class SensitiveManager : IStartable, IDisposable
    {
        private TrieNode _root = new();
     
        public void Start()
        {
            BuildTree();
        }

        private void BuildTree()
        {
            var asset = Resources.Load<TextAsset>(SensitiveConfig.RUNTIME_LOAD_PATH);
            if (asset == null) return;

            var data = asset.bytes;
            var dataLen = data.Length;

            var key = SensitiveConfig.SECRET_KEY;
            var keyLen = key.Length;
            for (int i = 0; i < dataLen; i++)
            {
                data[i] ^= key[i % keyLen];
            }

            Span<char> stackBuffer = stackalloc char[512];
            char[] hugeBuffer = null;

            var lastIndex = 0;
            var separator = (byte)SensitiveConfig.SEPARATOR;

            for (int i = 0; i <= dataLen; i++)
            {
                var isEnd = i == dataLen;
                var isSeparator = !isEnd && data[i] == separator;

                if (isEnd || isSeparator)
                {
                    var byteLen = i - lastIndex;

                    if (byteLen > 0)
                    {
                        if (byteLen <= stackBuffer.Length)
                        {
                            var charCount = Encoding.UTF8.GetChars(data.AsSpan(lastIndex, byteLen), stackBuffer);
                            InsertNode(stackBuffer.Slice(0, charCount));
                        }
                        else
                        {
                            if (hugeBuffer == null || hugeBuffer.Length < byteLen)
                            {
                                hugeBuffer = new char[byteLen * 2];
                            }

                            var charCount = Encoding.UTF8.GetChars(data.AsSpan(lastIndex, byteLen), hugeBuffer);
                            InsertNode(new ReadOnlySpan<char>(hugeBuffer, 0, charCount));
                        }
                    }

                    lastIndex = i + 1;
                }
            }

            Resources.UnloadAsset(asset);
        }

        private void InsertNode(ReadOnlySpan<char> word)
        {
            var node = _root;
            foreach (var c in word)
            {
                if (!node.Children.TryGetValue(c, out var next))
                {
                    next = new TrieNode();
                    node.Children[c] = next;
                }
                node = next;
            }
            node.IsEnd = true;
        }

        public string Filter(string input, char mask = '*')
        {
            if (string.IsNullOrEmpty(input)) return input;
            var len = input.Length;
            char[] pooledArray = null;
            var buffer = len <= 1024 ? stackalloc char[len] : (pooledArray = ArrayPool<char>.Shared.Rent(len));
            try
            {
                Span<char> effectiveBuffer = buffer.Slice(0, len);
                input.AsSpan().CopyTo(effectiveBuffer);
                var hasSensitive = false;
            
                for (int i = 0; i < len; i++)
                {
                    var matchLen = Check(effectiveBuffer, i);
                    if (matchLen > 0)
                    {
                        hasSensitive = true;
                        for (int j = 0; j < matchLen; j++)
                        {
                            effectiveBuffer[i + j] = mask;
                        }

                        i += matchLen - 1;
                    }
                }

                return hasSensitive ? new string(effectiveBuffer) : input;
            }
            finally
            {
                if (pooledArray != null)
                {
                    ArrayPool<char>.Shared.Return(pooledArray);
                }
            }
        }
        
        public bool Contains(string input)
        {
            if (string.IsNullOrEmpty(input)) return false;

            var span = input.AsSpan();
            for (int i = 0; i < span.Length; i++)
            {
                if (Check(span, i) > 0)
                {
                    return true;
                }
            }

            return false;
        }

        private int Check(ReadOnlySpan<char> chars, int beginIndex)
        {
            var node = _root;
            var maxLen = 0;
            var currentLen = 0;
            for (int i = beginIndex; i < chars.Length; i++)
            {
                var c = chars[i];
                currentLen++;
                if (node.Children.TryGetValue(c, out var next))
                {
                    node = next;
                    if (node.IsEnd)
                    {
                        maxLen = currentLen;
                    }
                    continue;
                }

                if (node != _root && IsNoise(c))
                {
                    continue;
                }

                break;
            }

            return maxLen;
        }

        /// <summary>
        /// 判断是否为噪音字符
        /// </summary>
        private bool IsNoise(char c)
        {
            return char.IsWhiteSpace(c) || char.IsPunctuation(c) || char.IsSymbol(c);
        }
        
        public void Dispose()
        {
            
        }
        
        private class TrieNode
        {
            public Dictionary<char, TrieNode> Children = new();
            public bool IsEnd;
        }
    }
}