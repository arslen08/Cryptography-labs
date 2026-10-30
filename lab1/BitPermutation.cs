namespace CryptoLab
{
    public enum BitOrder
    {
        LsbToMsb,
        MsbToLsb
    }

    public static class BitPermutation
    {
        public static byte[] Permute(byte[] input, int[] pBox, BitOrder bitOrder, int startIndex)
        {
            if (input == null)
                throw new ArgumentNullException(nameof(input));
            if (pBox == null)
                throw new ArgumentNullException(nameof(pBox));
            if (startIndex != 0 && startIndex != 1)
                throw new ArgumentException("Начальный индекс бита должен быть равен 0 или 1.", nameof(startIndex));

            int totalInputBits = input.Length * 8;
            int outputBitsCount = pBox.Length;
            int outputByteLength = (outputBitsCount + 7) / 8;
            byte[] output = new byte[outputByteLength];

            for (int i = 0; i < outputBitsCount; i++)
            {
                int pBoxValue = pBox[i];
                int sourceBitIndex = pBoxValue - startIndex;

                if (sourceBitIndex < 0 || sourceBitIndex >= totalInputBits)
                {
                    throw new ArgumentOutOfRangeException(nameof(pBox), 
                        $"Индекс бита {pBoxValue} (из P-блока) выходит за рамки допустимого диапазона для входных данных размером {totalInputBits} бит.");
                }

                bool bitValue = GetBit(input, sourceBitIndex, bitOrder);

                SetBit(output, i, bitValue, bitOrder);
            }

            return output;
        }

        private static bool GetBit(byte[] data, int globalBitIndex, BitOrder bitOrder)
        {
            int byteIndex = globalBitIndex / 8;
            int bitOffset = globalBitIndex % 8;
            int bitInByteIndex;

            if (bitOrder == BitOrder.MsbToLsb)
            {
                bitInByteIndex = 7 - bitOffset;
            }
            else
            {
                bitInByteIndex = bitOffset;
            }

            return (data[byteIndex] & (1 << bitInByteIndex)) != 0;
        }

        private static void SetBit(byte[] data, int globalBitIndex, bool value, BitOrder bitOrder)
        {
            int byteIndex = globalBitIndex / 8;
            int bitOffset = globalBitIndex % 8;
            int bitInByteIndex;

            if (bitOrder == BitOrder.MsbToLsb)
            {
                bitInByteIndex = 7 - bitOffset;
            }
            else
            {
                bitInByteIndex = bitOffset;
            }

            if (byteIndex < data.Length)
            {
                if (value)
                {
                    data[byteIndex] |= (byte)(1 << bitInByteIndex);
                }
                else
                {
                    data[byteIndex] &= (byte)~(1 << bitInByteIndex);
                }
            }
        }
    }
}