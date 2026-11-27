using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;


namespace SSPot
{
    public class Jukebox : MonoBehaviour
    {
        [SerializeField] private Slider volumeSlider;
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
                print("playing song: " + playlist[index]);
                audioSource.PlayOneShot(playlist[index]);

                yield return new WaitWhile(() => audioSource.isPlaying);

                ++index;
                if (index >= playlist.Count) index = 0;
            }
        }

        public void ChangeVolume()
        {
            print("changed volume to " + volumeSlider.value);
            audioSource.volume = volumeSlider.value;
        }
    }
}
