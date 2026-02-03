using System;
using System.IO;
using System.Security.Cryptography;

namespace GenerateAPIKeys
{
    public static class MasterKeyProvider
    {
        private static readonly string PathOnDisk =
            Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),
                "apikeys-spike",
                "master.key");

        public static byte[] GetOrCreate()
        {
            if (File.Exists(PathOnDisk))
            {
                var protectedBytes = File.ReadAllBytes(PathOnDisk);
                return ProtectedData.Unprotect(
                    protectedBytes,
                    null,
                    DataProtectionScope.LocalMachine);
            }

            Directory.CreateDirectory(Path.GetDirectoryName(PathOnDisk)!);

            var key = RandomNumberGenerator.GetBytes(32);

            var protectedKey = ProtectedData.Protect(
                key,
                null,
                DataProtectionScope.LocalMachine);

            File.WriteAllBytes(PathOnDisk, protectedKey);
            return key;
        }
    }
}
