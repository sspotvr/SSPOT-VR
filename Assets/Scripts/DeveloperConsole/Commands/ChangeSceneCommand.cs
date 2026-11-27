using Photon.Pun;
using SSPot.Scenes;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace SSPot.Scripts.DeveloperConsole.Commands
{
	[CreateAssetMenu(fileName = "ChangeSceneCommand", menuName = "DeveloperConsole/Commands/ChangeSceneCommand", order = 1)]

	public class ChangeSceneCommand : ConsoleCommand
	{
		public override bool Process(string[] args)
		{
			if (args.Length == 0)
			{
				Debug.LogError("No scene name provided.");
				return false;
			}

			if (!int.TryParse(args[0], out int buildIndex))
			{
				Debug.LogError($"Invalid scene name: {args[0]}");
				return false;
			}

			if (buildIndex < 0 || buildIndex >= SceneManager.sceneCountInBuildSettings)
			{
				Debug.LogError($"Scene {buildIndex} is not in the build settings.");
				return false;
			}

			Debug.Log($"Changing scene to: {buildIndex}");

			// In a multiplayer room the scene must change for everyone, through the host: a local
			// SceneManager.LoadScene would leave the other player behind, and the avatars instantiated in
			// the meantime would only exist for one of the two players.
			if (PhotonNetwork.InRoom && !PhotonNetwork.OfflineMode)
			{
				if (SceneLoader.Instance)
				{
					SceneLoader.Instance.LoadScene(buildIndex); // works from either player
					return true;
				}

				if (PhotonNetwork.IsMasterClient)
				{
					PhotonNetwork.AutomaticallySyncScene = true;
					PhotonNetwork.LoadLevel(buildIndex);
					return true;
				}

				Debug.LogError("No SceneLoader in this scene: only the host can change the scene.");
				return true;
			}

			SceneManager.LoadScene(buildIndex);
			return true;
		}
	}
}
