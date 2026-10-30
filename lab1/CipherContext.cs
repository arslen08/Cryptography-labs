using System.Security.Cryptography;

namespace CryptoLab
{
    public class CipherContext
    {
        private readonly ISymmetricCipher _cipher;
        private readonly CipherMode _mode;
        private readonly PaddingMode _padding;
        private readonly byte[]? _iv;
        private readonly byte[]? _delta;

        public byte[]? Delta => _delta != null ? (byte[])_delta.Clone() : null;

        public CipherContext(
            ISymmetricCipher cipher,
            byte[] key,
            CipherMode mode,
            PaddingMode padding,
            byte[]? iv = null,
            params object[] additionalParams)
        {
            if (cipher == null) throw new ArgumentNullException(nameof(cipher));
            if (key == null) throw new ArgumentNullException(nameof(key));

            _cipher = cipher;
            _mode = mode;
            _padding = padding;

            _cipher.SetRoundKeys(key);

            int blockSize = _cipher.BlockSize;

            if (mode != CipherMode.ECB)
            {
                if (iv == null || iv.Length != blockSize)
                    throw new ArgumentException(
                        $"Для режима {mode} требуется IV длиной {blockSize} байт.", nameof(iv));
                _iv = (byte[])iv.Clone();
            }
            else
            {
                _iv = null;
            }

            if (mode == CipherMode.RandomDelta)
            {
                if (additionalParams != null && additionalParams.Length > 0 && additionalParams[0] is byte[] delta)
                {
                    if (delta.Length != blockSize)
                        throw new ArgumentException(
                            $"Дельта для RandomDelta должна иметь длину {blockSize} байт.");
                    _delta = (byte[])delta.Clone();
                }
                else
                {
                    _delta = new byte[blockSize];
                    RandomNumberGenerator.Fill(_delta);
                }
            }
            else
            {
                _delta = null;
            }
        }

        public void Encrypt(byte[] data, out byte[] result)
        {
            if (data == null) throw new ArgumentNullException(nameof(data));
            result = EncryptInternal(data);
        }

        public void Decrypt(byte[] data, out byte[] result)
        {
            if (data == null) throw new ArgumentNullException(nameof(data));
            result = DecryptInternal(data);
        }

        public byte[] Encrypt(byte[] data)
        {
            if (data == null) throw new ArgumentNullException(nameof(data));
            return EncryptInternal(data);
        }

        public byte[] Decrypt(byte[] data)
        {
            if (data == null) throw new ArgumentNullException(nameof(data));
            return DecryptInternal(data);
        }

        public async Task EncryptAsync(byte[] data, Action<byte[]> result)
        {
            if (data == null) throw new ArgumentNullException(nameof(data));
            if (result == null) throw new ArgumentNullException(nameof(result));
            byte[] encrypted = await Task.Run(() => EncryptInternal(data));
            result(encrypted);
        }

        public async Task DecryptAsync(byte[] data, Action<byte[]> result)
        {
            if (data == null) throw new ArgumentNullException(nameof(data));
            if (result == null) throw new ArgumentNullException(nameof(result));
            byte[] decrypted = await Task.Run(() => DecryptInternal(data));
            result(decrypted);
        }

        public void EncryptFile(string inputPath, string outputPath)
        {
            if (string.IsNullOrEmpty(inputPath)) throw new ArgumentNullException(nameof(inputPath));
            if (string.IsNullOrEmpty(outputPath)) throw new ArgumentNullException(nameof(outputPath));
            EncryptFileInternal(inputPath, outputPath);
        }

        public void DecryptFile(string inputPath, string outputPath)
        {
            if (string.IsNullOrEmpty(inputPath)) throw new ArgumentNullException(nameof(inputPath));
            if (string.IsNullOrEmpty(outputPath)) throw new ArgumentNullException(nameof(outputPath));
            DecryptFileInternal(inputPath, outputPath);
        }

        public async Task EncryptFileAsync(string inputPath, string outputPath)
        {
            if (string.IsNullOrEmpty(inputPath)) throw new ArgumentNullException(nameof(inputPath));
            if (string.IsNullOrEmpty(outputPath)) throw new ArgumentNullException(nameof(outputPath));
            await Task.Run(() => EncryptFileInternal(inputPath, outputPath));
        }

        public async Task DecryptFileAsync(string inputPath, string outputPath)
        {
            if (string.IsNullOrEmpty(inputPath)) throw new ArgumentNullException(nameof(inputPath));
            if (string.IsNullOrEmpty(outputPath)) throw new ArgumentNullException(nameof(outputPath));
            await Task.Run(() => DecryptFileInternal(inputPath, outputPath));
        }

        private static bool NeedsPadding(CipherMode mode)
        {
            return mode == CipherMode.ECB
                || mode == CipherMode.CBC
                || mode == CipherMode.PCBC
                || mode == CipherMode.RandomDelta;
        }

        private ModeState CreateState()
        {
            return new ModeState
            {
                Prev = _iv != null ? (byte[])_iv.Clone() : Array.Empty<byte>(),
                PrevPlain = _iv != null ? (byte[])_iv.Clone() : Array.Empty<byte>(),
                PrevCipher = _iv != null ? (byte[])_iv.Clone() : Array.Empty<byte>(),
                ShiftRegister = _iv != null ? (byte[])_iv.Clone() : Array.Empty<byte>(),
                Counter = _iv != null ? (byte[])_iv.Clone() : Array.Empty<byte>(),
                DeltaIv = _iv != null ? (byte[])_iv.Clone() : Array.Empty<byte>()
            };
        }

        private byte[] EncryptInternal(byte[] data)
        {
            int blockSize = _cipher.BlockSize;
            byte[] input = NeedsPadding(_mode)
                ? Padding.Pad(data, blockSize, _padding)
                : data;

            var state = CreateState();
            return ProcessChunk(input, encrypt: true, state);
        }

        private byte[] DecryptInternal(byte[] data)
        {
            int blockSize = _cipher.BlockSize;

            if (data.Length == 0)
                return Array.Empty<byte>();

            if (NeedsPadding(_mode) && data.Length % blockSize != 0)
                throw new ArgumentException(
                    $"Длина данных ({data.Length}) не кратна размеру блока ({blockSize}).");

            var state = CreateState();
            byte[] decrypted = ProcessChunk(data, encrypt: false, state);

            if (NeedsPadding(_mode))
                return Padding.Unpad(decrypted, blockSize, _padding);

            return decrypted;
        }

        private void EncryptFileInternal(string inputPath, string outputPath)
        {
            int blockSize = _cipher.BlockSize;
            const int blocksPerChunk = 4096;
            int chunkSize = blockSize * blocksPerChunk;
            var state = CreateState();

            using (var input = new FileStream(inputPath, FileMode.Open, FileAccess.Read, FileShare.Read, chunkSize))
            using (var output = new FileStream(outputPath, FileMode.Create, FileAccess.Write, FileShare.None, chunkSize))
            {
                byte[] buffer = new byte[chunkSize];
                byte[] leftover = Array.Empty<byte>();

                int bytesRead;
                while ((bytesRead = input.Read(buffer, 0, chunkSize)) > 0)
                {
                    byte[] data = Concat(leftover, buffer, bytesRead);
                    bool isLast = input.Position >= input.Length;

                    if (NeedsPadding(_mode))
                    {
                        int fullLen = (data.Length / blockSize) * blockSize;

                        if (!isLast)
                        {
                            if (fullLen > 0)
                            {
                                byte[] toProcess = Slice(data, 0, fullLen);
                                byte[] encrypted = ProcessChunk(toProcess, encrypt: true, state);
                                output.Write(encrypted, 0, encrypted.Length);
                            }
                            leftover = Slice(data, fullLen, data.Length - fullLen);
                        }
                        else
                        {
                            byte[] padded = Padding.Pad(data, blockSize, _padding);
                            byte[] encrypted = ProcessChunk(padded, encrypt: true, state);
                            output.Write(encrypted, 0, encrypted.Length);
                            leftover = Array.Empty<byte>();
                        }
                    }
                    else
                    {
                        byte[] encrypted = ProcessChunk(data, encrypt: true, state);
                        output.Write(encrypted, 0, encrypted.Length);
                        leftover = Array.Empty<byte>();
                    }
                }

                if (NeedsPadding(_mode) && leftover.Length > 0)
                {
                    byte[] padded = Padding.Pad(leftover, blockSize, _padding);
                    byte[] encrypted = ProcessChunk(padded, encrypt: true, state);
                    output.Write(encrypted, 0, encrypted.Length);
                }
                else if (NeedsPadding(_mode) && input.Length == 0)
                {
                    byte[] padded = Padding.Pad(Array.Empty<byte>(), blockSize, _padding);
                    byte[] encrypted = ProcessChunk(padded, encrypt: true, state);
                    output.Write(encrypted, 0, encrypted.Length);
                }
            }
        }

        private void DecryptFileInternal(string inputPath, string outputPath)
        {
            int blockSize = _cipher.BlockSize;
            const int blocksPerChunk = 4096;
            int chunkSize = blockSize * blocksPerChunk;
            var state = CreateState();

            using (var input = new FileStream(inputPath, FileMode.Open, FileAccess.Read, FileShare.Read, chunkSize))
            using (var output = new FileStream(outputPath, FileMode.Create, FileAccess.Write, FileShare.None, chunkSize))
            {
                byte[] buffer = new byte[chunkSize];
                byte[] leftover = Array.Empty<byte>();
                byte[]? pendingBlock = null;

                int bytesRead;
                while ((bytesRead = input.Read(buffer, 0, chunkSize)) > 0)
                {
                    byte[] data = Concat(leftover, buffer, bytesRead);
                    bool isLast = input.Position >= input.Length;

                    if (NeedsPadding(_mode))
                    {
                        if (isLast && data.Length % blockSize != 0)
                            throw new ArgumentException(
                                $"Длина шифртекста не кратна размеру блока ({blockSize}).");

                        int fullLen = (data.Length / blockSize) * blockSize;
                        leftover = Slice(data, fullLen, data.Length - fullLen);

                        if (fullLen == 0)
                            continue;

                        byte[] toDecrypt = Slice(data, 0, fullLen);
                        byte[] decrypted = ProcessChunk(toDecrypt, encrypt: false, state);

                        if (isLast)
                        {
                            if (pendingBlock != null)
                            {
                                byte[] combined = new byte[pendingBlock.Length + decrypted.Length];
                                Buffer.BlockCopy(pendingBlock, 0, combined, 0, pendingBlock.Length);
                                Buffer.BlockCopy(decrypted, 0, combined, pendingBlock.Length, decrypted.Length);
                                byte[] unpadded = Padding.Unpad(combined, blockSize, _padding);
                                output.Write(unpadded, 0, unpadded.Length);
                            }
                            else
                            {
                                byte[] unpadded = Padding.Unpad(decrypted, blockSize, _padding);
                                output.Write(unpadded, 0, unpadded.Length);
                            }
                            pendingBlock = null;
                        }
                        else
                        {
                            if (pendingBlock != null)
                                output.Write(pendingBlock, 0, pendingBlock.Length);

                            int keep = blockSize;
                            int writeLen = decrypted.Length - keep;
                            if (writeLen > 0)
                                output.Write(decrypted, 0, writeLen);

                            pendingBlock = Slice(decrypted, writeLen, keep);
                        }
                    }
                    else
                    {
                        byte[] decrypted = ProcessChunk(data, encrypt: false, state);
                        output.Write(decrypted, 0, decrypted.Length);
                        leftover = Array.Empty<byte>();
                    }
                }

                if (NeedsPadding(_mode) && leftover.Length > 0)
                    throw new ArgumentException(
                        $"Длина шифртекста не кратна размеру блока ({blockSize}).");

                if (NeedsPadding(_mode) && pendingBlock != null)
                {
                    byte[] unpadded = Padding.Unpad(pendingBlock, blockSize, _padding);
                    output.Write(unpadded, 0, unpadded.Length);
                }
            }
        }

        private sealed class ModeState
        {
            public byte[] Prev = Array.Empty<byte>();
            public byte[] PrevPlain = Array.Empty<byte>();
            public byte[] PrevCipher = Array.Empty<byte>();
            public byte[] ShiftRegister = Array.Empty<byte>();
            public byte[] Counter = Array.Empty<byte>();
            public byte[] DeltaIv = Array.Empty<byte>();
        }

        private byte[] ProcessChunk(byte[] data, bool encrypt, ModeState state)
        {
            int blockSize = _cipher.BlockSize;

            switch (_mode)
            {
                case CipherMode.ECB:
                    return ProcessEcb(data, encrypt);

                case CipherMode.CBC:
                    return encrypt
                        ? ProcessCbcEncrypt(data, state)
                        : ProcessCbcDecrypt(data, state);

                case CipherMode.PCBC:
                    return encrypt
                        ? ProcessPcbcEncrypt(data, state)
                        : ProcessPcbcDecrypt(data, state);

                case CipherMode.CFB:
                    return ProcessCfb(data, encrypt, state);

                case CipherMode.OFB:
                    return ProcessOfb(data, state);

                case CipherMode.CTR:
                    return ProcessCtr(data, state);

                case CipherMode.RandomDelta:
                    return encrypt
                        ? ProcessRandomDeltaEncrypt(data, state)
                        : ProcessRandomDeltaDecrypt(data, state);

                default:
                    throw new NotSupportedException($"Режим {_mode} не поддерживается.");
            }
        }

        private byte[] ProcessEcb(byte[] data, bool encrypt)
        {
            int blockSize = _cipher.BlockSize;
            int blockCount = data.Length / blockSize;
            byte[] result = new byte[data.Length];

            Parallel.For(0, blockCount, i =>
            {
                byte[] block = new byte[blockSize];
                Buffer.BlockCopy(data, i * blockSize, block, 0, blockSize);
                byte[] processed = encrypt
                    ? _cipher.EncryptBlock(block)
                    : _cipher.DecryptBlock(block);
                Buffer.BlockCopy(processed, 0, result, i * blockSize, blockSize);
            });

            return result;
        }

        private byte[] ProcessCbcEncrypt(byte[] data, ModeState state)
        {
            int blockSize = _cipher.BlockSize;
            int blockCount = data.Length / blockSize;
            byte[] result = new byte[data.Length];

            for (int i = 0; i < blockCount; i++)
            {
                byte[] block = Slice(data, i * blockSize, blockSize);
                byte[] xored = Xor(block, state.Prev);
                byte[] encrypted = _cipher.EncryptBlock(xored);
                Buffer.BlockCopy(encrypted, 0, result, i * blockSize, blockSize);
                state.Prev = encrypted;
            }
            return result;
        }

        private byte[] ProcessCbcDecrypt(byte[] data, ModeState state)
        {
            int blockSize = _cipher.BlockSize;
            int blockCount = data.Length / blockSize;
            byte[] result = new byte[data.Length];

            byte[][] cipherBlocks = new byte[blockCount][];
            for (int i = 0; i < blockCount; i++)
                cipherBlocks[i] = Slice(data, i * blockSize, blockSize);

            byte[] localPrev = state.Prev;
            byte[][] decryptedBlocks = new byte[blockCount][];
            Parallel.For(0, blockCount, i =>
            {
                decryptedBlocks[i] = _cipher.DecryptBlock(cipherBlocks[i]);
            });

            for (int i = 0; i < blockCount; i++)
            {
                byte[] plain = Xor(decryptedBlocks[i], i == 0 ? localPrev : cipherBlocks[i - 1]);
                Buffer.BlockCopy(plain, 0, result, i * blockSize, blockSize);
            }
            state.Prev = cipherBlocks[blockCount - 1];
            return result;
        }

        private byte[] ProcessPcbcEncrypt(byte[] data, ModeState state)
        {
            int blockSize = _cipher.BlockSize;
            int blockCount = data.Length / blockSize;
            byte[] result = new byte[data.Length];

            for (int i = 0; i < blockCount; i++)
            {
                byte[] block = Slice(data, i * blockSize, blockSize);
                byte[] xored = Xor(Xor(block, state.PrevPlain), state.PrevCipher);
                byte[] encrypted = _cipher.EncryptBlock(xored);
                Buffer.BlockCopy(encrypted, 0, result, i * blockSize, blockSize);
                state.PrevPlain = block;
                state.PrevCipher = encrypted;
            }
            return result;
        }

        private byte[] ProcessPcbcDecrypt(byte[] data, ModeState state)
        {
            int blockSize = _cipher.BlockSize;
            int blockCount = data.Length / blockSize;
            byte[] result = new byte[data.Length];

            for (int i = 0; i < blockCount; i++)
            {
                byte[] cipherBlock = Slice(data, i * blockSize, blockSize);
                byte[] decrypted = _cipher.DecryptBlock(cipherBlock);
                byte[] plain = Xor(Xor(decrypted, state.PrevPlain), state.PrevCipher);
                Buffer.BlockCopy(plain, 0, result, i * blockSize, blockSize);
                state.PrevPlain = plain;
                state.PrevCipher = cipherBlock;
            }
            return result;
        }

        private byte[] ProcessCfb(byte[] data, bool encrypt, ModeState state)
        {
            int blockSize = _cipher.BlockSize;
            byte[] result = new byte[data.Length];
            int offset = 0;

            while (offset < data.Length)
            {
                byte[] keystream = _cipher.EncryptBlock(state.ShiftRegister);
                int toProcess = Math.Min(blockSize, data.Length - offset);

                for (int i = 0; i < toProcess; i++)
                    result[offset + i] = (byte)(data[offset + i] ^ keystream[i]);

                byte[] feedback = encrypt ? result : data;

                if (toProcess == blockSize)
                {
                    Buffer.BlockCopy(feedback, offset, state.ShiftRegister, 0, blockSize);
                }
                else
                {
                    byte[] newReg = new byte[blockSize];
                    Buffer.BlockCopy(state.ShiftRegister, toProcess, newReg, 0, blockSize - toProcess);
                    Buffer.BlockCopy(feedback, offset, newReg, blockSize - toProcess, toProcess);
                    state.ShiftRegister = newReg;
                }

                offset += toProcess;
            }
            return result;
        }

        private byte[] ProcessOfb(byte[] data, ModeState state)
        {
            int blockSize = _cipher.BlockSize;
            byte[] result = new byte[data.Length];
            int offset = 0;

            while (offset < data.Length)
            {
                byte[] keystream = _cipher.EncryptBlock(state.ShiftRegister);
                Buffer.BlockCopy(keystream, 0, state.ShiftRegister, 0, blockSize);

                int toProcess = Math.Min(blockSize, data.Length - offset);
                for (int i = 0; i < toProcess; i++)
                    result[offset + i] = (byte)(data[offset + i] ^ keystream[i]);

                offset += toProcess;
            }
            return result;
        }

        private byte[] ProcessCtr(byte[] data, ModeState state)
        {
            int blockSize = _cipher.BlockSize;
            int fullBlocks = data.Length / blockSize;
            int remainder = data.Length % blockSize;
            byte[] result = new byte[data.Length];

            int totalBlocks = fullBlocks + (remainder > 0 ? 1 : 0);
            byte[][] counters = new byte[totalBlocks][];
            for (int i = 0; i < totalBlocks; i++)
            {
                counters[i] = (byte[])state.Counter.Clone();
                IncrementCounter(state.Counter);
            }

            Parallel.For(0, fullBlocks, i =>
            {
                byte[] keystream = _cipher.EncryptBlock(counters[i]);
                for (int j = 0; j < blockSize; j++)
                    result[i * blockSize + j] = (byte)(data[i * blockSize + j] ^ keystream[j]);
            });

            if (remainder > 0)
            {
                byte[] keystream = _cipher.EncryptBlock(counters[fullBlocks]);
                for (int j = 0; j < remainder; j++)
                    result[fullBlocks * blockSize + j] =
                        (byte)(data[fullBlocks * blockSize + j] ^ keystream[j]);
            }

            return result;
        }

        private byte[] ProcessRandomDeltaEncrypt(byte[] data, ModeState state)
        {
            int blockSize = _cipher.BlockSize;
            int blockCount = data.Length / blockSize;
            byte[] result = new byte[data.Length];
            byte[] delta = _delta ?? throw new InvalidOperationException("RandomDelta дельта не настроена.");

            byte[][] ivs = new byte[blockCount][];
            for (int i = 0; i < blockCount; i++)
            {
                ivs[i] = (byte[])state.DeltaIv.Clone();
                AddBytes(state.DeltaIv, delta);
            }

            Parallel.For(0, blockCount, i =>
            {
                byte[] block = Slice(data, i * blockSize, blockSize);
                byte[] xored = Xor(block, ivs[i]);
                byte[] encrypted = _cipher.EncryptBlock(xored);
                Buffer.BlockCopy(encrypted, 0, result, i * blockSize, blockSize);
            });

            return result;
        }

        private byte[] ProcessRandomDeltaDecrypt(byte[] data, ModeState state)
        {
            int blockSize = _cipher.BlockSize;
            int blockCount = data.Length / blockSize;
            byte[] result = new byte[data.Length];
            byte[] delta = _delta ?? throw new InvalidOperationException("RandomDelta дельта не настроена.");

            byte[][] ivs = new byte[blockCount][];
            for (int i = 0; i < blockCount; i++)
            {
                ivs[i] = (byte[])state.DeltaIv.Clone();
                AddBytes(state.DeltaIv, delta);
            }

            Parallel.For(0, blockCount, i =>
            {
                byte[] cipherBlock = Slice(data, i * blockSize, blockSize);
                byte[] decrypted = _cipher.DecryptBlock(cipherBlock);
                byte[] plain = Xor(decrypted, ivs[i]);
                Buffer.BlockCopy(plain, 0, result, i * blockSize, blockSize);
            });

            return result;
        }

        private static byte[] Xor(byte[] a, byte[] b)
        {
            int len = Math.Min(a.Length, b.Length);
            byte[] result = new byte[len];
            for (int i = 0; i < len; i++)
                result[i] = (byte)(a[i] ^ b[i]);
            return result;
        }

        private static void IncrementCounter(byte[] counter)
        {
            for (int i = counter.Length - 1; i >= 0; i--)
            {
                if (++counter[i] != 0)
                    break;
            }
        }

        private static void AddBytes(byte[] a, byte[] b)
        {
            int carry = 0;
            for (int i = a.Length - 1; i >= 0; i--)
            {
                int sum = a[i] + b[i] + carry;
                a[i] = (byte)(sum & 0xFF);
                carry = sum >> 8;
            }
        }

        private static byte[] Slice(byte[] src, int offset, int count)
        {
            if (count <= 0) return Array.Empty<byte>();
            byte[] result = new byte[count];
            Buffer.BlockCopy(src, offset, result, 0, count);
            return result;
        }

        private static byte[] Concat(byte[] left, byte[] right, int rightCount)
        {
            if (left.Length == 0)
            {
                byte[] r = new byte[rightCount];
                Buffer.BlockCopy(right, 0, r, 0, rightCount);
                return r;
            }
            byte[] result = new byte[left.Length + rightCount];
            Buffer.BlockCopy(left, 0, result, 0, left.Length);
            Buffer.BlockCopy(right, 0, result, left.Length, rightCount);
            return result;
        }
    }
}