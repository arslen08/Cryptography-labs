using System.Security.Cryptography;

namespace CryptoLab
{
    public static class Padding
    {
        public static byte[] Pad(byte[] data, int blockSize, PaddingMode mode)
        {
            if (data == null) throw new ArgumentNullException(nameof(data));
            if (blockSize <= 0) throw new ArgumentOutOfRangeException(nameof(blockSize));

            int paddingLength = blockSize - (data.Length % blockSize);
            if (paddingLength == 0 && mode != PaddingMode.Zeros)
                paddingLength = blockSize;

            if (mode == PaddingMode.Zeros && data.Length % blockSize == 0)
                return (byte[])data.Clone();

            byte[] result = new byte[data.Length + paddingLength];
            Buffer.BlockCopy(data, 0, result, 0, data.Length);

            switch (mode)
            {
                case PaddingMode.Zeros:
                    break;

                case PaddingMode.ANSIX923:
                    result[result.Length - 1] = (byte)paddingLength;
                    break;

                case PaddingMode.PKCS7:
                    for (int i = data.Length; i < result.Length; i++)
                        result[i] = (byte)paddingLength;
                    break;

                case PaddingMode.ISO10126:
                    if (paddingLength > 1)
                    {
                        byte[] random = new byte[paddingLength - 1];
                        RandomNumberGenerator.Fill(random);
                        Buffer.BlockCopy(random, 0, result, data.Length, paddingLength - 1);
                    }
                    result[result.Length - 1] = (byte)paddingLength;
                    break;

                default:
                    throw new ArgumentOutOfRangeException(nameof(mode));
            }

            return result;
        }

        public static byte[] Unpad(byte[] data, int blockSize, PaddingMode mode)
        {
            if (data == null) throw new ArgumentNullException(nameof(data));
            if (data.Length == 0 || data.Length % blockSize != 0)
                throw new ArgumentException("Данные имеют некорректную длину для удаления паддинга.");

            switch (mode)
            {
                case PaddingMode.Zeros:
                    int i = data.Length - 1;
                    while (i >= 0 && data[i] == 0) i--;
                    byte[] resultZeros = new byte[i + 1];
                    Buffer.BlockCopy(data, 0, resultZeros, 0, i + 1);
                    return resultZeros;

                case PaddingMode.ANSIX923:
                case PaddingMode.PKCS7:
                case PaddingMode.ISO10126:
                    int padLen = data[data.Length - 1];
                    if (padLen < 1 || padLen > blockSize)
                        throw new CryptographicException("Некорректный паддинг.");

                    if (mode == PaddingMode.PKCS7)
                    {
                        for (int j = data.Length - padLen; j < data.Length; j++)
                            if (data[j] != padLen)
                                throw new CryptographicException("Некорректный PKCS7-паддинг.");
                    }

                    byte[] result = new byte[data.Length - padLen];
                    Buffer.BlockCopy(data, 0, result, 0, result.Length);
                    return result;

                default:
                    throw new ArgumentOutOfRangeException(nameof(mode));
            }
        }
    }
}