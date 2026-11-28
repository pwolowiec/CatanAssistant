using System;
using StructureAreas;
using UnityEngine;

namespace Board
{
    public class BoardAreaInstantiator : MonoBehaviour
    {
        public HexArea HexPrefab;
        public PathArea PathPrefab;
        public IntersectionArea IntersectionPrefab;
        
        public Transform TheParent;
        public float Scale;

        private static readonly Quaternion PositiveSlope = Quaternion.Euler(Vector3.forward * -60f);
        private static readonly Quaternion VerticalSlope = Quaternion.Euler(Vector3.forward * 0f);
        private static readonly Quaternion NegativeSlope = Quaternion.Euler(Vector3.forward * 60f);

        private static readonly float WidthStaticScale = (float) (0.25f * Math.Sqrt(3));
        private const float HeightStaticScale = 0.75f;

        private Vector3 _upVector;
        private Vector3 _dnVector;
        private ProtoBoardArea _boardArea;
        
        private void Start()
        {
            InitializePositionVectors();
        }

        private void InitializePositionVectors()
        {
            var hexRect = HexPrefab.GetComponent<RectTransform>().rect;
            
            var totalWidthScale = TheParent.lossyScale.x * WidthStaticScale * Scale;
            var totalHeightScale = TheParent.lossyScale.y * HeightStaticScale * Scale;

            var width = hexRect.width * totalWidthScale;
            var height = hexRect.height * totalHeightScale;

            var widthVector = Vector3.right * width;
            var heightVector = Vector3.up * height;

            _upVector = widthVector + heightVector;
            _dnVector = widthVector - heightVector;
        }
        
        public void Instantiate(ProtoBoardArea protoBoardArea)
        {
            _boardArea = protoBoardArea;

            InstantiateHexes();
            InstantiatePaths();
            InstantiateIntersections();
        }

        private void InstantiateHexes()
        {
            foreach (var hex in _boardArea.Hexes)
                InstantiateHex(hex);
        }

        private void InstantiatePaths()
        {
            foreach (var path in _boardArea.Paths)
                InstantiatePath(path);
        }

        private void InstantiateIntersections()
        {
            foreach (var intersection in _boardArea.Intersections)
                InstantiateIntersection(intersection);
        }

        private void InstantiateHex(ProtoHexArea area)
        {
            area.RealHexArea = Instantiate(
                HexPrefab, 
                GetHexPosition(area.Coordinates), 
                Quaternion.identity, 
                TheParent);
        }

        private void InstantiatePath(ProtoPathArea area)
        {
            area.RealPathArea = Instantiate(
                PathPrefab,
                GetPathPosition(area.Coordinates),
                GetPathRotation(area.Coordinates),
                TheParent);
        }

        private void InstantiateIntersection(ProtoIntersectionArea area)
        {
            area.RealIntersectionArea = Instantiate(
                IntersectionPrefab,
                GetIntersectionPosition(area.Coordinates),
                Quaternion.identity,
                TheParent);
        }
        
        private Vector3 GetHexPosition(BoardCoordinates coordinates)
        {
            return TheParent.position + GetPosition(coordinates);
        }
        
        private Vector3 GetPathPosition(BoardCoordinates coordinates)
        {
            return TheParent.position + GetPosition(coordinates) / 2;
        }
        
        private Vector3 GetIntersectionPosition(BoardCoordinates coordinates)
        {
            return TheParent.position + GetPosition(coordinates) / 3;
        }

        private Vector3 GetPosition(BoardCoordinates coordinates)
        {
            return coordinates.Up * _upVector + coordinates.Dn * _dnVector;
        }
        
        private static Quaternion GetPathRotation(BoardCoordinates coordinates)
        {
            var u = Math.Abs(coordinates.Up % 2);
            var d = Math.Abs(coordinates.Dn % 2);
            switch (u - d)
            {
                case -1: return PositiveSlope;
                case 0: return VerticalSlope;
                case 1: return NegativeSlope;
                default: throw new ArgumentOutOfRangeException();
            }
        }
    }
}
