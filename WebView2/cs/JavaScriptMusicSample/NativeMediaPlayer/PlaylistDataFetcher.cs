using System;
using System.Net;
using System.Threading.Tasks;
using Windows.Storage;

namespace NativeMediaPlayer
{
    internal static class PlaylistDataFetcher
    {
        public static async Task<string> GetPlaylistTracks(string playlistId)
        {
            Uri uri = new Uri($"ms-appx:///WebCode/playlistdata/{playlistId}.json");
            return await FetchStringFromUri(uri);
        } public static string GetUriFromTrackId(string trackId)
        {
            return $"ms-appx:///WebCode/music/{trackId}.mp3";
        }

        private static async Task<string> FetchStringFromUri(Uri uri)
        {
            if (uri.Scheme.Equals("ms-appx"))
            {
                StorageFile file = await StorageFile.GetFileFromApplicationUriAsync(uri);
                return await FileIO.ReadTextAsync(file);
            }
            else
            {
                using (WebClient wc = new WebClient())
                {
                    return await wc.DownloadStringTaskAsync(uri);
                }
            }
        }
    }
}
