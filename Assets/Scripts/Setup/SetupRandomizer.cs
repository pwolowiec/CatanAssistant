using System.Collections.Generic;
using Players;
using UnityEngine;

namespace Setup
{
	// TODO: mark dev-only somehow
	public class SetupRandomizer : MonoBehaviour
	{
		public SetupCoordinator TheCoordinator;
		public List<Player> Players = new List<Player>();
		
		// TODO: sure looks random
		public void RandomizeSetup()
		{
			TheCoordinator.MarkBoardSet();
			TheCoordinator.SetPlayers(Players);
		}
	}
}
