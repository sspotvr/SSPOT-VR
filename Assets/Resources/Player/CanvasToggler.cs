using UnityEngine;

namespace SSPot
{
    /// <summary>
    /// Key C opens/closes the local player's customization menus (suit color and emoji). All of them share
    /// one open/closed state, so they always open and close together.
    /// </summary>
    public class CanvasToggler : MonoBehaviour
    {
        [SerializeField] private GameObject[] canvasList;
        [SerializeField] private MouseController mouseController;

        private bool _open;
        private bool _mouseWasEnabled;

        private void Start()
        {
            foreach (GameObject go in canvasList)
                if (go) go.SetActive(false);
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.C)) SetOpen(!_open);
        }

        private void SetOpen(bool open)
        {
            if (_open == open) return;
            _open = open;

            foreach (GameObject go in canvasList)
                if (go) go.SetActive(open);

            // The mouse look is paused while the menus are open (the cursor is used on them) and restored
            // to what it was before (it stays off on mobile, where the gyro is used instead).
            if (!mouseController) return;
            if (open)
            {
                _mouseWasEnabled = mouseController.enabled;
                mouseController.enabled = false;
            }
            else
            {
                mouseController.enabled = _mouseWasEnabled;
            }
        }
    }
}
