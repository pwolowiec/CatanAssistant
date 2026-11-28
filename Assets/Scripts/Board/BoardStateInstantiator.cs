using System.Collections.Generic;
using Areas;
using UnityEngine;

namespace Board
{
    public class BoardStateInstantiator : MonoBehaviour
    {
        private const string PrefabsFolder = "SimplePrefabs";
        private const string HexTerrainFolder = "HexTerrain";
        private const string HexNumbersFolder = "HexNumbers";

        private static readonly string HexTerrainPath = $"{PrefabsFolder}/{HexTerrainFolder}/";
        private static readonly string HexNumbersPath = $"{PrefabsFolder}/{HexNumbersFolder}/";
        
        public static void Instantiate(ProtoBoardState protoBoardState, Dictionary<BoardCoordinates, Plot> plots)
        {
            foreach (var state in protoBoardState.HexStates)
                Instantiate(state, plots[state.Coordinates]);

            ActivateRobber(plots[protoBoardState.RobberCoordinates]); // TODO: maybe move somewhere
        }

        private static void ActivateRobber(Component plot)
        {
            plot.GetComponentInChildren<HexTerrainRobberController>().InitiateRobberHere();
            plot.GetComponentInChildren<HexTerrainRobberCamp>().Occupy();
        }

        private static void Instantiate(ProtoHexState protoHexStates, Plot plot)
        {
            InstantiateTerrain(protoHexStates.Terrain, plot);
            InstantiateNumber(protoHexStates.Number, plot);
        }

        private static void InstantiateTerrain(ProtoHexTerrain protoTerrain, Plot plot)
        {
            Instantiate(GetTerrainPrefab(protoTerrain), plot);
        }

        private static void InstantiateNumber(ProtoHexNumber protoNumber, Plot plot)
        {
            Instantiate(GetNumberPrefab(protoNumber), plot);
        }

        private static HexTerrain GetTerrainPrefab(ProtoHexTerrain terrain)
        {
            return Resources.Load<HexTerrain>(HexTerrainPath + terrain);
        }

        private static HexNumber GetNumberPrefab(ProtoHexNumber number)
        {
            return Resources.Load<HexNumber>(HexNumbersPath + number);
        }
    }
}
