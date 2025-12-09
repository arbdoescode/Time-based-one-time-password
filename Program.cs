using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net;
using System.Runtime;
using System.Security.Cryptography;
using System.Text;
using Newtonsoft.Json;

class CustomTotp
{
    static async Task Main(string[] args)
    {
      
        //TOTP validation method
        string totp = GenerateCustomTotp(SECRET);
        Console.WriteLine("TOTP Code: " + totp);

    }

    private const string SECRET = "GQTGJ3QPVLWK3BCI";
    private const int TIME_STEP = 30;
    private const int CODE_LENGTH = 5;

    //generate secret key
    public static string GenerateSecretKey()
    {
        string upperLetters = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        Random rnd = new Random();

        string part1 = GetRandomChars(upperLetters, 5, rnd);
        string part2 = GetRandomChars(upperLetters, 6, rnd);
        string part3 = GetRandomChars(upperLetters, 3, rnd);

        return part1 + "3" + part2 + "3" + part3;
    }
    static string GetRandomChars(string chars, int length, Random rnd)
    {
        StringBuilder sb = new StringBuilder(length);
        for (int i = 0; i < length; i++)
        {
            sb.Append(chars[rnd.Next(chars.Length)]);
        }
        return sb.ToString();
    }

    //Totp validation
    public static string GenerateCustomTotp(string base32Secret)
    {
        byte[] key = Convert.FromBase64String(Base32ToBase64(base32Secret));
        long timeIndex = DateTimeOffset.UtcNow.ToUnixTimeSeconds() / TIME_STEP;
        long teast = DateTimeOffset.UtcNow.ToUnixTimeSeconds(); //1762258133
        byte[] data = new byte[8];
        for (int i = 7; i >= 0; i--)
        {
            data[i] = (byte)(timeIndex & 0xFF);
            timeIndex >>= 8;
        }

        byte[] hash;
        using (HMACSHA1 hmac = new HMACSHA1(key))
        {
            hash = hmac.ComputeHash(data);
        }

        int offset = hash[hash.Length - 1] & 0x0F;
        int binary =
            ((hash[offset] & 0x7F) << 24)
            | ((hash[offset + 1] & 0xFF) << 16)
            | ((hash[offset + 2] & 0xFF) << 8)
            | (hash[offset + 3] & 0xFF);

        string base36 = ToBase36((uint)binary).ToUpper();

        if (base36.Length < CODE_LENGTH)
        {
            base36 = base36.PadLeft(CODE_LENGTH, '0');
        }
        else if (base36.Length > CODE_LENGTH)
        {
            base36 = base36.Substring(0, CODE_LENGTH);
        }

        return base36;
    }

    private static string Base32ToBase64(string base32)
    {
        const string base32Chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ234567";
        StringBuilder bits = new StringBuilder();

        foreach (char c in base32.ToUpperInvariant())
        {
            int val = base32Chars.IndexOf(c);
            if (val < 0) throw new ArgumentException("Invalid Base32 character.");
            bits.Append(Convert.ToString(val, 2).PadLeft(5, '0'));
        }

        List<byte> bytes = new List<byte>();
        for (int i = 0; i + 8 <= bits.Length; i += 8)
        {
            string byteStr = bits.ToString(i, 8);
            bytes.Add(Convert.ToByte(byteStr, 2));
        }

        return Convert.ToBase64String(bytes.ToArray());
    }

    private static string ToBase36(uint value)
    {
        const string chars = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        if (value == 0) return "0";

        StringBuilder result = new StringBuilder();
        while (value > 0)
        {
            result.Insert(0, chars[(int)(value % 36)]);
            value /= 36;
        }

        return result.ToString();
    }

}
