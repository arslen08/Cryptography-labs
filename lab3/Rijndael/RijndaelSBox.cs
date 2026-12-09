using System;
using CryptoLab.Mathematics;

namespace CryptoLab;

internal sealed class RijndaelSBox
{
    private readonly IGaloisFieldService _field;
    private readonly byte _modulus;

    private readonly Lazy<byte[]> _forward;
    private readonly Lazy<byte[]> _inverse;

    public RijndaelSBox(
        IGaloisFieldService field,
        byte modulus)
    {
        _field = field;
        _modulus = modulus;

        _forward = new Lazy<byte[]>(BuildForward);
        _inverse = new Lazy<byte[]>(BuildInverse);
    }

    public byte Substitute(byte value)
    {
        return _forward.Value[value];
    }

    public byte InverseSubstitute(byte value)
    {
        return _inverse.Value[value];
    }

    private byte[] BuildForward()
    {
        byte[] table = new byte[256];

        for (int i = 0; i < 256; i++)
        {
            byte value = (byte)i;

            byte inverse = value == 0
                ? (byte)0
                : _field.Inverse(value, _modulus);

            table[i] = (byte)(
                inverse ^
                RotateLeft(inverse, 1) ^
                RotateLeft(inverse, 2) ^
                RotateLeft(inverse, 3) ^
                RotateLeft(inverse, 4) ^
                0x63);
        }

        return table;
    }

    private byte[] BuildInverse()
    {
        byte[] table = new byte[256];

        for (int i = 0; i < 256; i++)
        {
            byte value = (byte)i;

            byte transformed = (byte)(
                RotateLeft(value, 1) ^
                RotateLeft(value, 3) ^
                RotateLeft(value, 6) ^
                0x05);

            table[i] = transformed == 0
                ? (byte)0
                : _field.Inverse(transformed, _modulus);
        }

        return table;
    }

    private static byte RotateLeft(byte value, int shift)
    {
        return (byte)(
            (value << shift) |
            (value >> (8 - shift)));
    }
}