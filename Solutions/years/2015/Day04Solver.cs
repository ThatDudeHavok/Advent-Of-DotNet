using System.Net.Security;
using System.Security.Cryptography;
using System.Text;
using Solutions;

public class Day04Solver
{
    public int SolvePart01(string key)
    {
        return firstHashWithSpecifiedLeadingZeros(key, 5);
    }

    public int SolvePart02(string key)
    {
        return firstHashWithSpecifiedLeadingZeros(key, 6);
    }

    private int firstHashWithSpecifiedLeadingZeros(string key, int leadingZeroCount)
    {
        if(!shouldSearchContinue(HashInput(key, 0), leadingZeroCount)) return 0;

        int attemptNumber = 1;
        bool findingAnswer = true;

        while(findingAnswer)
        {
            string hash = HashInput(key, attemptNumber);
            findingAnswer = shouldSearchContinue(hash, leadingZeroCount);
            if(!findingAnswer) break;
            attemptNumber = attemptNumber + 1;
        }

        return attemptNumber;
    }

    private bool shouldSearchContinue(string encryptedKey, int leadZeroRequired)
    {
        for(var i = 0; i < leadZeroRequired; i++)
        {
            if(encryptedKey[i] != '0') return true;
        }
        return false;
    }

    private string HashInput(string key, int attemptNumber)
    {
        string fullInput = key + attemptNumber;
        return Convert.ToHexString(MD5.HashData(Encoding.UTF8.GetBytes(fullInput)));

    }
}