using System;
using System.Threading;
using CryptoLab.Mathematics;

namespace CryptoLab;

public sealed class Rijndael : ISymmetricCipher
{
    private readonly IKeyExpander _keyExpander;

    private readonly RijndaelRoundTransform _roundTransform;

    private byte[][]? _roundKeys;

    public int BlockSize { get; }

    public Rijndael(
        int blockSize,
        byte modulus = 0x1B,
        IGaloisFieldService? field = null)
    {
        if (blockSize is not (16 or 24 or 32))
        {
            throw new ArgumentException(
                "Размер блока должен быть 16, 24 или 32 байта.",
                nameof(blockSize));
        }

        field ??= new GaloisFieldService();

        if (!field.IsIrreducible(modulus))
        {
            throw new ArgumentException(
                $"Полином 0x{(0x100 | modulus):X3} приводим.",
                nameof(modulus));
        }

        BlockSize = blockSize;

        RijndaelSBox sBox = new RijndaelSBox(
            field, modulus);

        _keyExpander = new RijndaelKeyExpansion(
            blockSize,
            modulus,
            field,
            sBox);

        _roundTransform = new RijndaelRoundTransform(
            blockSize,
            modulus,
            field,
            sBox);
    }

    public void SetRoundKeys(byte[] key)
    {
        byte[][] roundKeys = _keyExpander.ExpandKey(key);

        Volatile.Write(ref _roundKeys, roundKeys);
    }

    public byte[] EncryptBlock(byte[] block)
    {
        ValidateBlock(block);

        byte[][] roundKeys = GetRoundKeys();

        int nr = roundKeys.Length - 1;

        byte[] state = (byte[])block.Clone();

        _roundTransform.AddRoundKey(
            state, roundKeys[0]);

        for (int round = 1; round < nr; round++)
        {
            state = _roundTransform.Transform(
                state, roundKeys[round]);
        }

        state = _roundTransform.TransformFinal(
            state, roundKeys[nr]);

        return state;
    }

    public byte[] DecryptBlock(byte[] block)
    {
        ValidateBlock(block);

        byte[][] roundKeys = GetRoundKeys();

        int nr = roundKeys.Length - 1;

        byte[] state = (byte[])block.Clone();

        _roundTransform.AddRoundKey(
            state, roundKeys[nr]);

        for (int round = nr - 1; round >= 1; round--)
        {
            state = _roundTransform.InverseTransform(
                state, roundKeys[round]);
        }

        state = _roundTransform.InverseTransformFinal(
            state, roundKeys[0]);

        return state;
    }

    private void ValidateBlock(byte[] block)
    {
        ArgumentNullException.ThrowIfNull(block);

        if (block.Length != BlockSize)
        {
            throw new ArgumentException(
                $"Размер блока должен быть {BlockSize} байт.",
                nameof(block));
        }
    }

    private byte[][] GetRoundKeys()
    {
        return Volatile.Read(ref _roundKeys)
            ?? throw new InvalidOperationException(
                "Раундовые ключи не настроены.");
    }
}