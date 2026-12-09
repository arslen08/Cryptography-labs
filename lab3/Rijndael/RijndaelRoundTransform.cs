using System;
using CryptoLab.Mathematics;

namespace CryptoLab;

internal sealed class RijndaelRoundTransform : IRoundTransform
{
    private readonly int _nb;
    private readonly byte _modulus;

    private readonly IGaloisFieldService _field;
    private readonly RijndaelSBox _sBox;

    private readonly Lazy<byte[,]> _products;

    private static readonly byte[] ForwardCoefficients =
    {
        0x02, 0x03, 0x01, 0x01
    };

    private static readonly byte[] InverseCoefficients =
    {
        0x0E, 0x0B, 0x0D, 0x09
    };

    public RijndaelRoundTransform(
        int blockSize,
        byte modulus,
        IGaloisFieldService field,
        RijndaelSBox sBox)
    {
        _nb = blockSize / 4;
        _modulus = modulus;
        _field = field;
        _sBox = sBox;

        _products = new Lazy<byte[,]>(BuildProducts);
    }

    public byte[] Transform(byte[] block, byte[] roundKey)
    {
        byte[] state = (byte[])block.Clone();

        SubBytes(state, false);
        ShiftRows(state, false);
        MixColumns(state, false);
        AddRoundKey(state, roundKey);

        return state;
    }

    public byte[] TransformFinal(
        byte[] block,
        byte[] roundKey)
    {
        byte[] state = (byte[])block.Clone();

        SubBytes(state, false);
        ShiftRows(state, false);
        AddRoundKey(state, roundKey);

        return state;
    }

    public byte[] InverseTransform(
        byte[] block,
        byte[] roundKey)
    {
        byte[] state = (byte[])block.Clone();

        ShiftRows(state, true);
        SubBytes(state, true);
        AddRoundKey(state, roundKey);
        MixColumns(state, true);

        return state;
    }

    public byte[] InverseTransformFinal(
        byte[] block,
        byte[] roundKey)
    {
        byte[] state = (byte[])block.Clone();

        ShiftRows(state, true);
        SubBytes(state, true);
        AddRoundKey(state, roundKey);

        return state;
    }

    public void AddRoundKey(
        byte[] state,
        byte[] roundKey)
    {
        for (int i = 0; i < state.Length; i++)
        {
            state[i] = _field.Add(
                state[i], roundKey[i]);
        }
    }

    private void SubBytes(byte[] state, bool inverse)
    {
        for (int i = 0; i < state.Length; i++)
        {
            state[i] = inverse
                ? _sBox.InverseSubstitute(state[i])
                : _sBox.Substitute(state[i]);
        }
    }

    private void ShiftRows(byte[] state, bool inverse)
    {
        byte[] original = (byte[])state.Clone();

        for (int row = 0; row < 4; row++)
        {
            int shift = GetShift(row);

            if (inverse)
            {
                shift = (_nb - shift) % _nb;
            }

            for (int column = 0; column < _nb; column++)
            {
                int sourceColumn = (column + shift) % _nb;

                state[4 * column + row] =
                    original[4 * sourceColumn + row];
            }
        }
    }

    private int GetShift(int row)
    {
        if (_nb == 8)
        {
            return row switch
            {
                0 => 0,
                1 => 1,
                2 => 3,
                3 => 4,
                _ => throw new ArgumentOutOfRangeException(
                    nameof(row))
            };
        }

        return row;
    }

    private void MixColumns(byte[] state, bool inverse)
    {
        byte[] coefficients = inverse
            ? InverseCoefficients
            : ForwardCoefficients;

        Span<byte> column = stackalloc byte[4];

        for (int c = 0; c < _nb; c++)
        {
            state.AsSpan(c * 4, 4).CopyTo(column);

            for (int row = 0; row < 4; row++)
            {
                byte result = 0;

                for (int k = 0; k < 4; k++)
                {
                    byte coefficient =
                        coefficients[(k - row + 4) % 4];

                    byte product = Multiply(
                        coefficient, column[k]);

                    result = _field.Add(result, product);
                }

                state[c * 4 + row] = result;
            }
        }
    }

    private byte Multiply(byte coefficient, byte value)
    {
        if (coefficient == 1)
        {
            return value;
        }

        return _products.Value[coefficient, value];
    }

    private byte[,] BuildProducts()
    {
        byte[,] products = new byte[16, 256];

        byte[] coefficients =
        {
            0x02, 0x03, 0x09,
            0x0B, 0x0D, 0x0E
        };

        foreach (byte coefficient in coefficients)
        {
            for (int value = 0; value < 256; value++)
            {
                products[coefficient, value] =
                    _field.Multiply(
                        coefficient,
                        (byte)value,
                        _modulus);
            }
        }

        return products;
    }
}