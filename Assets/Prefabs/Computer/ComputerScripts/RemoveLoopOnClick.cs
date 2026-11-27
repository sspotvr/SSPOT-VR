using SSpot.Ambient.ComputerCode;
using UnityEngine;

/// <summary>
/// Clicking the "Repetir" block removes it, the same way clicking the "Se obstáculo" and "Senão" blocks
/// removes them (see <see cref="RemoveConditionOnClick"/>).
/// </summary>
public class RemoveLoopOnClick : MonoBehaviour
{
    public LoopController loopController;

    public void OnPointerClick()
    {
        if (loopController != null) loopController.ResetLoopData();
    }
}
