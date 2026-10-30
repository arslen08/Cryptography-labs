namespace CryptoLab
{
    public static class DesTables
    {
        public static readonly int[] IP =
        {
            58, 50, 42, 34, 26, 18, 10,  2,
            60, 52, 44, 36, 28, 20, 12,  4,
            62, 54, 46, 38, 30, 22, 14,  6,
            64, 56, 48, 40, 32, 24, 16,  8,
            57, 49, 41, 33, 25, 17,  9,  1,
            59, 51, 43, 35, 27, 19, 11,  3,
            61, 53, 45, 37, 29, 21, 13,  5,
            63, 55, 47, 39, 31, 23, 15,  7
        };

        public static readonly int[] FP =
        {
            40,  8, 48, 16, 56, 24, 64, 32,
            39,  7, 47, 15, 55, 23, 63, 31,
            38,  6, 46, 14, 54, 22, 62, 30,
            37,  5, 45, 13, 53, 21, 61, 29,
            36,  4, 44, 12, 52, 20, 60, 28,
            35,  3, 43, 11, 51, 19, 59, 27,
            34,  2, 42, 10, 50, 18, 58, 26,
            33,  1, 41,  9, 49, 17, 57, 25
        };

        public static readonly int[] E =
        {
            32,  1,  2,  3,  4,  5,
             4,  5,  6,  7,  8,  9,
             8,  9, 10, 11, 12, 13,
            12, 13, 14, 15, 16, 17,
            16, 17, 18, 19, 20, 21,
            20, 21, 22, 23, 24, 25,
            24, 25, 26, 27, 28, 29,
            28, 29, 30, 31, 32,  1
        };

        public static readonly int[] P =
        {
            16,  7, 20, 21, 29, 12, 28, 17,
             1, 15, 23, 26,  5, 18, 31, 10,
             2,  8, 24, 14, 32, 27,  3,  9,
            19, 13, 30,  6, 22, 11,  4, 25
        };

        public static readonly int[] PC1 =
        {
            57, 49, 41, 33, 25, 17,  9,
             1, 58, 50, 42, 34, 26, 18,
            10,  2, 59, 51, 43, 35, 27,
            19, 11,  3, 60, 52, 44, 36,
            63, 55, 47, 39, 31, 23, 15,
             7, 62, 54, 46, 38, 30, 22,
            14,  6, 61, 53, 45, 37, 29,
            21, 13,  5, 28, 20, 12,  4
        };

        public static readonly int[] PC2 =
        {
            14, 17, 11, 24,  1,  5,
             3, 28, 15,  6, 21, 10,
            23, 19, 12,  4, 26,  8,
            16,  7, 27, 20, 13,  2,
            41, 52, 31, 37, 47, 55,
            30, 40, 51, 45, 33, 48,
            44, 49, 39, 56, 34, 53,
            46, 42, 50, 36, 29, 32
        };

        public static readonly int[] Shifts =
        {
            1, 1, 2, 2, 2, 2, 2, 2,
            1, 2, 2, 2, 2, 2, 2, 1
        };

        public static readonly byte[][] SBoxes =
        {
            new byte[]
            {
                14,  4, 13,  1,  2, 15, 11,  8,  3, 10,  6, 12,  5,  9,  0,  7,
                 0, 15,  7,  4, 14,  2, 13,  1, 10,  6, 12, 11,  9,  5,  3,  8,
                 4,  1, 14,  8, 13,  6,  2, 11, 15, 12,  9,  7,  3, 10,  5,  0,
                15, 12,  8,  2,  4,  9,  1,  7,  5, 11,  3, 14, 10,  0,  6, 13
            },
            new byte[]
            {
                15,  1,  8, 14,  6, 11,  3,  4,  9,  7,  2, 13, 12,  0,  5, 10,
                 3, 13,  4,  7, 15,  2,  8, 14, 12,  0,  1, 10,  6,  9, 11,  5,
                 0, 14,  7, 11, 10,  4, 13,  1,  5,  8, 12,  6,  9,  3,  2, 15,
                13,  8, 10,  1,  3, 15,  4,  2, 11,  6,  7, 12,  0,  5, 14,  9
            },
            new byte[]
            {
                10,  0,  9, 14,  6,  3, 15,  5,  1, 13, 12,  7, 11,  4,  2,  8,
                13,  7,  0,  9,  3,  4,  6, 10,  2,  8,  5, 14, 12, 11, 15,  1,
                13,  6,  4,  9,  8, 15,  3,  0, 11,  1,  2, 12,  5, 10, 14,  7,
                 1, 10, 13,  0,  6,  9,  8,  7,  4, 15, 14,  3, 11,  5,  2, 12
            },
            new byte[]
            {
                 7, 13, 14,  3,  0,  6,  9, 10,  1,  2,  8,  5, 11, 12,  4, 15,
                13,  8, 11,  5,  6, 15,  0,  3,  4,  7,  2, 12,  1, 10, 14,  9,
                10,  6,  9,  0, 12, 11,  7, 13, 15,  1,  3, 14,  5,  2,  8,  4,
                 3, 15,  0,  6, 10,  1, 13,  8,  9,  4,  5, 11, 12,  7,  2, 14
            },
            new byte[]
            {
                 2, 12,  4,  1,  7, 10, 11,  6,  8,  5,  3, 15, 13,  0, 14,  9,
                14, 11,  2, 12,  4,  7, 13,  1,  5,  0, 15, 10,  3,  9,  8,  6,
                 4,  2,  1, 11, 10, 13,  7,  8, 15,  9, 12,  5,  6,  3,  0, 14,
                11,  8, 12,  7,  1, 14,  2, 13,  6, 15,  0,  9, 10,  4,  5,  3
            },
            new byte[]
            {
                12,  1, 10, 15,  9,  2,  6,  8,  0, 13,  3,  4, 14,  7,  5, 11,
                10, 15,  4,  2,  7, 12,  9,  5,  6,  1, 13, 14,  0, 11,  3,  8,
                 9, 14, 15,  5,  2,  8, 12,  3,  7,  0,  4, 10,  1, 13, 11,  6,
                 4,  3,  2, 12,  9,  5, 15, 10, 11, 14,  1,  7,  6,  0,  8, 13
            },
            new byte[]
            {
                 4, 11,  2, 14, 15,  0,  8, 13,  3, 12,  9,  7,  5, 10,  6,  1,
                13,  0, 11,  7,  4,  9,  1, 10, 14,  3,  5, 12,  2, 15,  8,  6,
                 1,  4, 11, 13, 12,  3,  7, 14, 10, 15,  6,  8,  0,  5,  9,  2,
                 6, 11, 13,  8,  1,  4, 10,  7,  9,  5,  0, 15, 14,  2,  3, 12
            },
            new byte[]
            {
                13,  2,  8,  4,  6, 15, 11,  1, 10,  9,  3, 14,  5,  0, 12,  7,
                 1, 15, 13,  8, 10,  3,  7,  4, 12,  5,  6, 11,  0, 14,  9,  2,
                 7, 11,  4,  1,  9, 12, 14,  2,  0,  6, 10, 13, 15,  3,  5,  8,
                 2,  1, 14,  7,  4, 10,  8, 13, 15, 12,  9,  0,  3,  5,  6, 11
            }
        };
    }

    public class DesKeyExpander : IKeyExpander
    {
        public byte[][] ExpandKey(byte[] key)
        {
            if (key == null || key.Length != 8)
                throw new ArgumentException("Ключ DES должен быть длиной 8 байт.", nameof(key));

            byte[] permKey = BitPermutation.Permute(key, DesTables.PC1, BitOrder.MsbToLsb, 1);

            uint c = GetBits(permKey, 0, 28);
            uint d = GetBits(permKey, 28, 28);

            byte[][] roundKeys = new byte[16][];

            for (int i = 0; i < 16; i++)
            {
                c = LeftShift28(c, DesTables.Shifts[i]);
                d = LeftShift28(d, DesTables.Shifts[i]);
 
                byte[] cd = new byte[7];
                SetBits(cd, 0, 28, c);
                SetBits(cd, 28, 28, d);

                roundKeys[i] = BitPermutation.Permute(cd, DesTables.PC2, BitOrder.MsbToLsb, 1);
            }

            return roundKeys;
        }

        private static uint LeftShift28(uint value, int shift)
        {
            return ((value << shift) | (value >> (28 - shift))) & 0x0FFFFFFF;
        }

        private static uint GetBits(byte[] data, int startBit, int count)
        {
            uint result = 0;
            for (int i = 0; i < count; i++)
            {
                int byteIndex = (startBit + i) / 8;
                int bitIndex = 7 - ((startBit + i) % 8); // MsbToLsb
                if ((data[byteIndex] & (1 << bitIndex)) != 0)
                    result |= (1u << (count - 1 - i));
            }
            return result;
        }

        private static void SetBits(byte[] data, int startBit, int count, uint value)
        {
            for (int i = 0; i < count; i++)
            {
                int byteIndex = (startBit + i) / 8;
                int bitIndex = 7 - ((startBit + i) % 8);
                if ((value & (1u << (count - 1 - i))) != 0)
                    data[byteIndex] |= (byte)(1 << bitIndex);
                else
                    data[byteIndex] &= (byte)~(1 << bitIndex);
            }
        }
    }

    public class DesRoundFunction : IRoundTransform
    {
        public byte[] Transform(byte[] block, byte[] roundKey)
        {
            if (block == null || block.Length != 4)
                throw new ArgumentException("Входной блок для F должен быть 32 бита (4 байта).", nameof(block));
            if (roundKey == null || roundKey.Length != 6)
                throw new ArgumentException("Раундовый ключ DES должен быть 48 бит (6 байт).", nameof(roundKey));

            byte[] expanded = BitPermutation.Permute(block, DesTables.E, BitOrder.MsbToLsb, 1);

            for (int i = 0; i < 6; i++)
                expanded[i] ^= roundKey[i];

            byte[] sboxOutput = new byte[4];
            for (int i = 0; i < 8; i++)
            {
                int bitPos = i * 6;
                int b0 = GetBit(expanded, bitPos);
                int b1 = GetBit(expanded, bitPos + 1);
                int b2 = GetBit(expanded, bitPos + 2);
                int b3 = GetBit(expanded, bitPos + 3);
                int b4 = GetBit(expanded, bitPos + 4);
                int b5 = GetBit(expanded, bitPos + 5);

                int row = (b0 << 1) | b5;
                int col = (b1 << 3) | (b2 << 2) | (b3 << 1) | b4;

                byte val = DesTables.SBoxes[i][row * 16 + col];

                int outBitPos = i * 4;
                SetBit(sboxOutput, outBitPos,     (val >> 3) & 1);
                SetBit(sboxOutput, outBitPos + 1, (val >> 2) & 1);
                SetBit(sboxOutput, outBitPos + 2, (val >> 1) & 1);
                SetBit(sboxOutput, outBitPos + 3,  val       & 1);
            }

            return BitPermutation.Permute(sboxOutput, DesTables.P, BitOrder.MsbToLsb, 1);
        }

        private static int GetBit(byte[] data, int bitIndex)
        {
            int byteIndex = bitIndex / 8;
            int bitInByte = 7 - (bitIndex % 8);
            return (data[byteIndex] >> bitInByte) & 1;
        }

        private static void SetBit(byte[] data, int bitIndex, int value)
        {
            int byteIndex = bitIndex / 8;
            int bitInByte = 7 - (bitIndex % 8);
            if (value != 0)
                data[byteIndex] |= (byte)(1 << bitInByte);
            else
                data[byteIndex] &= (byte)~(1 << bitInByte);
        }
    }

    public class Des : ISymmetricCipher
    {
        private readonly FeistelNetwork _feistel;

        public Des()
        {
            var keyExpander = new DesKeyExpander();
            var roundFunc = new DesRoundFunction();

            _feistel = new FeistelNetwork(keyExpander, roundFunc, blockSize: 8, rounds: 16, finalSwap: true);
        }

        public int BlockSize => 8;

        public void SetRoundKeys(byte[] key)
        {
            _feistel.SetRoundKeys(key);
        }

        public byte[] EncryptBlock(byte[] block)
        {
            if (block == null || block.Length != 8)
                throw new ArgumentException("Блок DES должен быть 8 байт.");

            byte[] permuted = BitPermutation.Permute(block, DesTables.IP, BitOrder.MsbToLsb, 1);

            byte[] encrypted = _feistel.EncryptBlock(permuted);

            return BitPermutation.Permute(encrypted, DesTables.FP, BitOrder.MsbToLsb, 1);
        }

        public byte[] DecryptBlock(byte[] block)
        {
            if (block == null || block.Length != 8)
                throw new ArgumentException("Блок DES должен быть 8 байт.");

            byte[] permuted = BitPermutation.Permute(block, DesTables.IP, BitOrder.MsbToLsb, 1);

            byte[] decrypted = _feistel.DecryptBlock(permuted);

            return BitPermutation.Permute(decrypted, DesTables.FP, BitOrder.MsbToLsb, 1);
        }
    }
}