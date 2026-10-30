namespace CryptoLab
{
    public class DesAdapter : IRoundTransform
    {
        public byte[] Transform(byte[] block, byte[] roundKey)
        {
            if (block == null || block.Length != 8)
                throw new ArgumentException("Блок для F (DES) должен быть 8 байт.", nameof(block));
            if (roundKey == null || roundKey.Length != 8)
                throw new ArgumentException("Раундовый ключ DEAL должен быть 8 байт.", nameof(roundKey));

            var des = new Des();
            des.SetRoundKeys(roundKey);
            return des.EncryptBlock(block);
        }
    }

    public class DealKeyExpander : IKeyExpander
    {
        private static readonly byte[] ScheduleKey =
        {
            0x01, 0x23, 0x45, 0x67, 0x89, 0xAB, 0xCD, 0xEF
        };

        private static readonly byte[][] Constants =
        {
            new byte[] { 0x80, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00 },
            new byte[] { 0x40, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00 },
            new byte[] { 0x20, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00 },
            new byte[] { 0x10, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00 },
            new byte[] { 0x08, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00 },
            new byte[] { 0x04, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00 },
            new byte[] { 0x02, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00 },
            new byte[] { 0x01, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00 }
        };

        public byte[][] ExpandKey(byte[] key)
        {
            if (key == null)
                throw new ArgumentNullException(nameof(key));
            if (key.Length != 16 && key.Length != 24 && key.Length != 32)
                throw new ArgumentException("Ключ DEAL должен быть 16, 24 или 32 байта.", nameof(key));

            int keyParts = key.Length / 8;
            int rounds = keyParts == 4 ? 8 : 6;

            byte[][] K = new byte[keyParts][];
            for (int i = 0; i < keyParts; i++)
            {
                K[i] = new byte[8];
                Buffer.BlockCopy(key, i * 8, K[i], 0, 8);
            }

            var des = new Des();
            des.SetRoundKeys(ScheduleKey);

            byte[][] roundKeys = new byte[rounds][];
            byte[] prev = new byte[8];

            for (int i = 0; i < rounds; i++)
            {
                byte[] material = (byte[])K[i % keyParts].Clone();

                if (i > 0)
                    XorInPlace(material, prev);

                if (i >= keyParts)
                    XorInPlace(material, Constants[i - keyParts]);

                roundKeys[i] = des.EncryptBlock(material);
                prev = roundKeys[i];
            }

            return roundKeys;
        }

        private static void XorInPlace(byte[] a, byte[] b)
        {
            for (int i = 0; i < 8; i++)
                a[i] ^= b[i];
        }
    }

    public class Deal : ISymmetricCipher
    {
        private readonly FeistelNetwork _feistel;
        private readonly int _keyLength;

        public Deal(int keyLengthBytes = 16)
        {
            if (keyLengthBytes != 16 && keyLengthBytes != 24 && keyLengthBytes != 32)
                throw new ArgumentException("Ключ DEAL: 16, 24 или 32 байта.");

            _keyLength = keyLengthBytes;
            int rounds = keyLengthBytes == 32 ? 8 : 6;

            var keyExpander = new DealKeyExpander();
            var roundFunc = new DesAdapter();
            _feistel = new FeistelNetwork(keyExpander, roundFunc, blockSize: 16, rounds: rounds, finalSwap: true);
        }

        public int BlockSize => 16;

        public void SetRoundKeys(byte[] key)
        {
            if (key == null || key.Length != _keyLength)
                throw new ArgumentException($"Ключ DEAL должен быть {_keyLength} байт.", nameof(key));
            _feistel.SetRoundKeys(key);
        }

        public byte[] EncryptBlock(byte[] block)
        {
            if (block == null || block.Length != 16)
                throw new ArgumentException("Блок DEAL должен быть 16 байт.");
            return _feistel.EncryptBlock(block);
        }

        public byte[] DecryptBlock(byte[] block)
        {
            if (block == null || block.Length != 16)
                throw new ArgumentException("Блок DEAL должен быть 16 байт.");
            return _feistel.DecryptBlock(block);
        }
    }
}