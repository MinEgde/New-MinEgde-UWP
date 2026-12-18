using System;
using Windows.Security.Cryptography;
using Windows.Security.Cryptography.Core;
using Windows.Storage;
using Windows.Storage.Streams;

namespace New_MinEgde_UWP_RTM
{
    /// <summary>
    /// 本地账号存储：只保存「盐 + PBKDF2 哈希」，不保存明文密码。
    /// 数据放在应用自己的 LocalSettings 里，只有本应用本机可读。
    /// </summary>
    internal static class AccountStore
    {
        private const int Iterations = 100000;
        private const int SaltLength = 16;
        private const uint HashLength = 32;
        private const string KeyPrefix = "account:";

        private static ApplicationDataContainer Settings
        {
            get { return ApplicationData.Current.LocalSettings; }
        }

        private static string KeyFor(string userName)
        {
            return KeyPrefix + userName.Trim().ToLowerInvariant();
        }

        /// <summary>注册新账号。用户名已存在时返回 false。</summary>
        public static bool Register(string userName, string password)
        {
            string key = KeyFor(userName);
            if (Settings.Values.ContainsKey(key))
            {
                return false;
            }

            IBuffer salt = CryptographicBuffer.GenerateRandom(SaltLength);
            IBuffer hash = Derive(password, salt, (uint)Iterations);

            Settings.Values[key] = Iterations.ToString()
                + "$" + CryptographicBuffer.EncodeToBase64String(salt)
                + "$" + CryptographicBuffer.EncodeToBase64String(hash);
            return true;
        }

        /// <summary>校验用户名和密码是否匹配。</summary>
        public static bool Verify(string userName, string password)
        {
            try
            {
                object stored;
                if (!Settings.Values.TryGetValue(KeyFor(userName), out stored))
                {
                    return false;
                }

                string record = stored as string;
                if (record == null)
                {
                    return false;
                }

                string[] parts = record.Split('$');
                int iterations;
                if (parts.Length != 3 || !int.TryParse(parts[0], out iterations) || iterations <= 0)
                {
                    return false;
                }

                IBuffer salt = CryptographicBuffer.DecodeFromBase64String(parts[1]);
                IBuffer expected = CryptographicBuffer.DecodeFromBase64String(parts[2]);
                IBuffer actual = Derive(password, salt, (uint)iterations);
                return CryptographicBuffer.Compare(expected, actual);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("校验账号失败: " + ex.Message);
                return false;
            }
        }

        private static IBuffer Derive(string password, IBuffer salt, uint iterations)
        {
            KeyDerivationAlgorithmProvider provider =
                KeyDerivationAlgorithmProvider.OpenAlgorithm(KeyDerivationAlgorithmNames.Pbkdf2Sha256);
            KeyDerivationParameters parameters = KeyDerivationParameters.BuildForPbkdf2(salt, iterations);
            IBuffer passwordBuffer = CryptographicBuffer.ConvertStringToBinary(password, BinaryStringEncoding.Utf8);
            CryptographicKey key = provider.CreateKey(passwordBuffer);
            return CryptographicEngine.DeriveKeyMaterial(key, parameters, HashLength);
        }
    }
}
