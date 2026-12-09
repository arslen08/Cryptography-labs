namespace CryptoLab
{
    public enum CipherMode
    {
        ECB,
        CBC,
        PCBC,
        CFB,
        OFB,
        CTR,
        RandomDelta
    }

    public enum PaddingMode
    {
        Zeros,
        ANSIX923,
        PKCS7,
        ISO10126
    }

    public interface IKeyExpander
    {
        byte[][] ExpandKey(byte[] key);
    }

    public interface IRoundTransform
    {
        byte[] Transform(byte[] block, byte[] roundKey);
    }

    public interface ISymmetricCipher
    {
        void SetRoundKeys(byte[] key);

        byte[] EncryptBlock(byte[] block);

        byte[] DecryptBlock(byte[] block);

        int BlockSize { get; }
    }
}