using System.Security.Cryptography;

namespace CryptoLab
{
    public static class Padding
    {
        private static void Validate(byte[] data, int blockSize, PaddingMode mode)
        {
            ArgumentNullException.ThrowIfNull(data);
            if (blockSize is < 1 or > 255)
                throw new ArgumentOutOfRangeException(nameof(blockSize));
            if (!Enum.IsDefined(mode))
                throw new ArgumentOutOfRangeException(nameof(mode));
        }

        public static byte[] Pad(byte[] data, int blockSize, PaddingMode mode)
        {
            Validate(data, blockSize, mode);
            int paddingLength = blockSize - data.Length % blockSize;
            if (mode == PaddingMode.Zeros && paddingLength == blockSize)
                return (byte[])data.Clone();

            byte[] result = new byte[checked(data.Length + paddingLength)];
            Buffer.BlockCopy(data, 0, result, 0, data.Length);
            switch (mode)
            {
                case PaddingMode.Zeros:
                    break;
                case PaddingMode.ANSIX923:
                    result[^1] = (byte)paddingLength;
                    break;
                case PaddingMode.PKCS7:
                    result.AsSpan(data.Length).Fill((byte)paddingLength);
                    break;
                case PaddingMode.ISO10126:
                    RandomNumberGenerator.Fill(result.AsSpan(data.Length, paddingLength - 1));
                    result[^1] = (byte)paddingLength;
                    break;
            }
            return result;
        }

        public static byte[] Unpad(byte[] data, int blockSize, PaddingMode mode)
        {
            return Unpad(data, blockSize, mode, null);
        }

        public static byte[] Unpad(byte[] data, int blockSize, PaddingMode mode,
            int? originalLength)
        {
            Validate(data, blockSize, mode);
            if (data.Length % blockSize != 0)
                throw new ArgumentException("Некорректная длина данных.", nameof(data));
            if (originalLength.HasValue && mode != PaddingMode.Zeros)
                throw new ArgumentException("Исходная длина задаётся только для Zeros.");

            if (mode == PaddingMode.Zeros)
            {
                if (originalLength.HasValue)
                {
                    int length = originalLength.Value;
                    if (length < 0 || length > data.Length || data.Length - length >= blockSize)
                        throw new ArgumentOutOfRangeException(nameof(originalLength));
                    for (int i = length; i < data.Length; i++)
                        if (data[i] != 0)
                            throw new CryptographicException("Некорректный Zeros-паддинг.");
                    return data.AsSpan(0, length).ToArray();
                }

                int end = data.Length;
                while (end > 0 && data[end - 1] == 0) end--;
                return data.AsSpan(0, end).ToArray();
            }

            if (data.Length == 0)
                throw new CryptographicException("Отсутствует блок набивки.");
            int padLen = data[^1];
            if (padLen < 1 || padLen > blockSize)
                throw new CryptographicException("Некорректная длина набивки.");

            if (mode == PaddingMode.PKCS7 || mode == PaddingMode.ANSIX923)
            {
                byte expected = mode == PaddingMode.PKCS7 ? (byte)padLen : (byte)0;
                for (int i = data.Length - padLen; i < data.Length - 1; i++)
                    if (data[i] != expected)
                        throw new CryptographicException("Некорректные байты набивки.");
            }
            return data.AsSpan(0, data.Length - padLen).ToArray();
        }
    }
}