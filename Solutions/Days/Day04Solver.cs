using System.Security.Cryptography;
using System.Text;

public class Day04Solver
{
    public int SolvePart01(string key)
    {
        int attemptNumber = 0;
        bool findingAnswer = true;

        while(findingAnswer)
        {
            byte[] hashBytes = MD5.HashData(
                Encoding.UTF8.GetBytes($"key{attemptNumber.ToString()}")
            );
            // string encryptedKey = Convert.tost

            // Use UTF-8 (Recommended default for web and modern apps)
            string utf8String = Encoding.UTF8.GetString(hashBytes);
            findingAnswer = shouldSearchContinue(utf8String);
        }
        // // Use ASCII (For standard 7-bit English text)
        // string asciiString = Encoding.ASCII.GetString(hashBytes);

        // // Use Unicode (UTF-16)
        // string utf16String = Encoding.Unicode.GetString(hashBytes);

        return attemptNumber;
    }

    private bool shouldSearchContinue(string encryptedKey)
    {
        for(var i = 0; i < 5; i++)
        {
            if(encryptedKey[i] != '0') return true;
        }
        return false;
    }
}