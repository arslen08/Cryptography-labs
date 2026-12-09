using System;
using CryptoLab.Mathematics;

namespace CryptoLab;

internal sealed class RijndaelKeyExpansion : IKeyExpander
{
    private readonly int _nb;
    private readonly byte _modulus;

    private readonly IGaloisFieldService _field;
    private readonly RijndaelSBox _sBox;

    public RijndaelKeyExpansion(
        int blockSize,
        byte modulus,
        IGaloisFieldService field,
        RijndaelSBox sBox)
    {
        _nb = blockSize / 4;
        _modulus = modulus;
        _field = field;
        _sBox = sBox;
    }

    public byte[][] ExpandKey(byte[] key)
    {
        ArgumentNullException.ThrowIfNull(key);

        if (key.Length is not (16 or 24 or 32))
        {
            throw new ArgumentException(
                "Длина ключа должна быть 16, 24 или 32 байта.",
                nameof(key));
        }

        int nk = key.Length / 4;
        int nr = Math.Max(_nb, nk) + 6;

        int wordCount = _nb * (nr + 1);

        byte[] expanded = new byte[wordCount * 4];

        Array.Copy(key, expanded, key.Length);

        byte rcon = 0x01;

        Span<byte> temp = stackalloc byte[4];

        for (int i = nk; i < wordCount; i++)
        {
            expanded.AsSpan((i - 1) * 4, 4)
                .CopyTo(temp);

            if (i % nk == 0)
            {
                RotWord(temp);
                SubWord(temp);

                temp[0] = _field.Add(temp[0], rcon);

                rcon = _field.Multiply(
                    rcon, 0x02, _modulus);
            }
            else if (nk == 8 && i % nk == 4)
            {
                SubWord(temp);
            }

            for (int j = 0; j < 4; j++)
            {
                expanded[i * 4 + j] = _field.Add(
                    expanded[(i - nk) * 4 + j],
                    temp[j]);
            }
        }

        byte[][] roundKeys = new byte[nr + 1][];

        int roundKeySize = _nb * 4;

        for (int round = 0; round <= nr; round++)
        {
            roundKeys[round] = expanded
                .AsSpan(round * roundKeySize, roundKeySize)
                .ToArray();
        }

        return roundKeys;
    }

    private static void RotWord(Span<byte> word)
    {
        byte first = word[0];

        word[0] = word[1];
        word[1] = word[2];
        word[2] = word[3];
        word[3] = first;
    }

    private void SubWord(Span<byte> word)
    {
        for (int i = 0; i < word.Length; i++)
        {
            word[i] = _sBox.Substitute(word[i]);
        }
    }
}