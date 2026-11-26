using System.Collections;
using UnityEngine;
using System.Collections.Generic;


namespace SSPot
{
    public class Jukebox : MonoBehaviour
    {
        [SerializeField] private AudioSource audioSource;
        private readonly List<AudioClip> playlist = new();
        private int index;

        private void Start() // loads the songs and randomizes the playlist sequence
        {
            DontDestroyOnLoad(gameObject);
            
            playlist.AddRange(Resources.LoadAll<AudioClip>("Music"));

            // Fisher-Yates Shuffle Algorithm
            for (int i = playlist.Count - 1; i > 0; i--)
            {
                int j = Random.Range(0, i + 1); // Get a random index between 0 and i
                (playlist[i], playlist[j]) = (playlist[j], playlist[i]); // Swap the current item with the random item
            }

            StartCoroutine(PlaySongs());
        }

        private IEnumerator PlaySongs()
        {
            while (true)
            {
                audioSource.clip = playlist[index];
                print("playing song: " + audioSource.clip);
                audioSource.Play();

                yield return new WaitWhile(() => audioSource.isPlaying);

                ++index;
                if (index >= playlist.Count) index = 0;
            }
        }
    }
}
