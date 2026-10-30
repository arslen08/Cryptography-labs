namespace CryptoLab
{
    public class FeistelNetwork : ISymmetricCipher
    {
        private readonly IKeyExpander _keyExpander;
        private readonly IRoundTransform _roundTransform;
        private readonly int _blockSize;          
        private readonly int _rounds;
        private readonly bool _finalSwap;         

        private byte[][] _roundKeys = Array.Empty<byte[]>();              
        private bool _keysSet;

        public FeistelNetwork(
            IKeyExpander keyExpander,
            IRoundTransform roundTransform,
            int blockSize,
            int rounds,
            bool finalSwap = true)
        {
            if (keyExpander == null)
                throw new ArgumentNullException(nameof(keyExpander));
            if (roundTransform == null)
                throw new ArgumentNullException(nameof(roundTransform));
            if (blockSize <= 0 || (blockSize & 1) != 0)
                throw new ArgumentException("Размер блока должен быть положительным чётным числом.", nameof(blockSize));
            if (rounds <= 0)
                throw new ArgumentException("Количество раундов должно быть положительным.", nameof(rounds));

            _keyExpander = keyExpander;
            _roundTransform = roundTransform;
            _blockSize = blockSize;
            _rounds = rounds;
            _finalSwap = finalSwap;
            _keysSet = false;
        }

        public int BlockSize => _blockSize;

        public void SetRoundKeys(byte[] key)
        {
            if (key == null)
                throw new ArgumentNullException(nameof(key));

            _roundKeys = _keyExpander.ExpandKey(key);

            if (_roundKeys == null || _roundKeys.Length != _rounds)
                throw new InvalidOperationException(
                    $"Ожидалось {_rounds} раундовых ключей, получено {_roundKeys?.Length ?? 0}.");

            _keysSet = true;
        }

        public byte[] EncryptBlock(byte[] block)
        {
            return ProcessBlock(block, encrypt: true);
        }

        public byte[] DecryptBlock(byte[] block)
        {
            return ProcessBlock(block, encrypt: false);
        }

        private byte[] ProcessBlock(byte[] block, bool encrypt)
        {
            if (!_keysSet)
                throw new InvalidOperationException("Ключ не установлен. Вызовите SetKey перед шифрованием/дешифрованием.");

            if (block == null)
                throw new ArgumentNullException(nameof(block));
            if (block.Length != _blockSize)
                throw new ArgumentException($"Размер блока должен быть {_blockSize} байт.", nameof(block));

            int half = _blockSize / 2;
            byte[] left = new byte[half];
            byte[] right = new byte[half];

            Buffer.BlockCopy(block, 0, left, 0, half);
            Buffer.BlockCopy(block, half, right, 0, half);

            int start = encrypt ? 0 : _rounds - 1;
            int end = encrypt ? _rounds : -1;
            int step = encrypt ? 1 : -1;

            for (int r = start; r != end; r += step)
            {
                byte[] fResult = _roundTransform.Transform(right, _roundKeys[r]);

                if (fResult.Length != half)
                    throw new InvalidOperationException(
                        $"Раундовая функция вернула блок размера {fResult.Length}, ожидалось {half}.");

                byte[] newRight = Xor(left, fResult);
                left = right;
                right = newRight;
            }

            if (_finalSwap)
            {
                (left, right) = (right, left);
            }

            byte[] result = new byte[_blockSize];
            Buffer.BlockCopy(left, 0, result, 0, half);
            Buffer.BlockCopy(right, 0, result, half, half);

            return result;
        }

        private static byte[] Xor(byte[] a, byte[] b)
        {
            byte[] result = new byte[a.Length];
            for (int i = 0; i < a.Length; i++)
                result[i] = (byte)(a[i] ^ b[i]);
            return result;
        }
    }
}