using UnityEngine.Networking;
using System.Threading.Tasks;

public static class InternetConnectionTester
{
    /// Checks if internet is really available by making a lightweight HEAD request.
    /// Optional test URL. Defaults to Google's 204 endpoint.
    public static async Task<bool> HasInternetAsync(string testUrl = "https://www.google.com/generate_204")
    {
        using (UnityWebRequest req = UnityWebRequest.Head(testUrl))
        {
            var op = req.SendWebRequest();
            while (!op.isDone)
                await Task.Yield();

            return req.result == UnityWebRequest.Result.Success;
        }
    }
}
