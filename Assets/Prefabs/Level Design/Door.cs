using System.Collections;
using System.Collections.Generic;
using System.Text;
using ExitGames.Client.Photon;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace SSPot
{
    /// <summary>
    /// Sliding door. Doors only ever open: opening an open door does nothing, so two triggers for the same
    /// door (e.g. the narration and a teleporter) can't close it again by accident.
    /// In multiplayer a door opened on one client is opened on every client (late joiners included), so
    /// both players always see the same doors — the level is shared, even if each player triggers its own
    /// teleporters.
    /// </summary>
    public class Door : MonoBehaviour
    {
        private const byte OpenDoorEventCode = 41;

        // Doors of the current scene, by their hierarchy path (the same on every client).
        private static readonly Dictionary<string, Door> Doors = new();
        // Doors opened over the network before this client had them (event received during scene load).
        private static readonly HashSet<string> PendingOpens = new();

        private bool isOpen;

        [SerializeField] private AudioClip sound;
        [SerializeField] private Transform doorRight;
        [SerializeField] private Transform doorLeft;

        [SerializeField] private float openDistance = 6f;
        [SerializeField] private float openDuration = 1f;

        private Vector3 rightClosedPosition;
        private Vector3 leftClosedPosition;
        private string _key;

        public bool IsOpen => isOpen;

        #region Network

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void RegisterNetworkListener()
        {
            Doors.Clear();
            PendingOpens.Clear();
            PhotonNetwork.NetworkingClient.EventReceived -= OnNetworkEvent;
            PhotonNetwork.NetworkingClient.EventReceived += OnNetworkEvent;
        }

        private static void OnNetworkEvent(EventData photonEvent)
        {
            if (photonEvent.Code != OpenDoorEventCode || photonEvent.CustomData is not string key) return;

            if (Doors.TryGetValue(key, out var door) && door) door.OpenLocal();
            else PendingOpens.Add(key);
        }

        private static string BuildKey(Transform t)
        {
            // Scene + full hierarchy path with sibling indices: unique and identical on every client,
            // and the scene part keeps a cached event from another level from opening a door here.
            var sb = new StringBuilder();
            for (var current = t; current; current = current.parent)
                sb.Insert(0, "/" + current.GetSiblingIndex() + ":" + current.name);
            return t.gameObject.scene.path + sb;
        }

        #endregion

#if UNITY_EDITOR
        // Debug shortcut (editor only): opens every door in the scene at once, which would break
        // the level's sequence if it shipped in a build.
        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Space))
                Open();
        }
#endif

        /// <summary>Opens the door for every player. Kept for the existing callers and UnityEvents.</summary>
        public void Operate() => Open();

        public void Operate(float time)
        {
            StartCoroutine(Delay(time));
        }

        private IEnumerator Delay(float time)
        {
            yield return new WaitForSeconds(time);
            Open();
        }

        /// <summary>Opens the door on this client and on every other player's.</summary>
        public void Open()
        {
            if (isOpen) return;

            OpenLocal();

            if (PhotonNetwork.InRoom && !PhotonNetwork.OfflineMode)
            {
                PhotonNetwork.RaiseEvent(OpenDoorEventCode, _key,
                    new RaiseEventOptions { Receivers = ReceiverGroup.Others, CachingOption = EventCaching.AddToRoomCache },
                    SendOptions.SendReliable);
            }
        }

        private void Awake()
        {
            // Same leaves the door used before they became serialized fields: first two children.
            if (doorRight == null && transform.childCount > 0) doorRight = transform.GetChild(0);
            if (doorLeft == null && transform.childCount > 1) doorLeft = transform.GetChild(1);

            if ((doorRight && !doorRight.IsChildOf(transform)) || (doorLeft && !doorLeft.IsChildOf(transform)))
                Debug.LogWarning($"Door '{name}' moves leaves that belong to another object.", this);

            if (doorRight != null)
                rightClosedPosition = doorRight.localPosition;

            if (doorLeft != null)
                leftClosedPosition = doorLeft.localPosition;

            _key = BuildKey(transform);
            Doors[_key] = this;
        }

        private void Start()
        {
            if (PendingOpens.Remove(_key)) OpenLocal();
        }

        private void OnDestroy()
        {
            if (_key != null && Doors.TryGetValue(_key, out var door) && door == this)
                Doors.Remove(_key);
        }

        private void OpenLocal()
        {
            if (isOpen) return;

            if (doorRight == null || doorLeft == null)
            {
                Debug.LogError("Assign Door Right and Door Left in the Inspector.", this);
                return;
            }

            isOpen = true;
            // Debug.Log($"Door '{name}' opening.", this);

            if (isActiveAndEnabled) StartCoroutine(MoveDoors());
            else SetLeaves(1f);
        }

        private IEnumerator MoveDoors()
        {
            float elapsed = 0f;
            while (elapsed < openDuration)
            {
                elapsed += Time.deltaTime;
                SetLeaves(Mathf.Clamp01(elapsed / openDuration));
                yield return null;
            }

            SetLeaves(1f);
        }

        private void SetLeaves(float progress)
        {
            doorRight.localPosition = Vector3.Lerp(rightClosedPosition,
                rightClosedPosition + Vector3.left * openDistance, progress);
            doorLeft.localPosition = Vector3.Lerp(leftClosedPosition,
                leftClosedPosition + Vector3.right * openDistance, progress);
        }
    }
}
