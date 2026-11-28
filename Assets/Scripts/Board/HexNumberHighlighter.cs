using UnityEngine;
using UnityEngine.UI;
using Utilities;

namespace Board
{
    public class HexNumberHighlighter : MonoBehaviour // TODO: derive from some new Highlighter... or not
    {
        public Color HighlightColor;
        public float HighlightTime;
        
        private Image _theImage;
        private Color _originalColor;
        
        private float _highlightStartTime;
        private float DeltaTime => Time.time - _highlightStartTime;
        private float CurrentShade => DeltaTime / HighlightTime;

        private void Awake()
        {
            Util.DisableUntilGameplay(this);
        }
        
        private void Start()
        {
            Initialize();

            GetComponentInParent<HexArea>().Activated += StartHighlighting;
            FindObjectOfType<TurnCoordinator>().NewTurnStarted += StopHighlighting;
        }
        
        private void Update()
        {
            _theImage.color = Color.Lerp(HighlightColor, _originalColor, CurrentShade);
        }

        private void Initialize()
        {
            var hexNumber = GetComponentInChildren<HexNumber>();
            _theImage = hexNumber.GetComponent<Image>();
            _originalColor = _theImage.color;
            
            StopHighlighting();
        }

        private void StartHighlighting()
        {
            _highlightStartTime = Time.time;
        }
        
        private void StopHighlighting()
        {
            _highlightStartTime = Time.time - HighlightTime;
        }
    }
}
