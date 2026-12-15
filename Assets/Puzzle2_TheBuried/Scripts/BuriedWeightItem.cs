
using UnityEngine;

namespace HorrorEscape.Puzzle2
{
    [RequireComponent(typeof(Collider))]
    public class BuriedWeightItem : MonoBehaviour
    {
        public string label = "Weight";
        public int weightValue = 1;
        public bool isPlacedOnScale;
        public Vector3 groundPosition;
        public Transform rightPanSlot;
        public BuriedScaleManager manager;

        private Renderer _renderer;
        private Color _baseColor;

        private Transform _originalParent;
        private Vector3 _originalLocalPosition;
        private Quaternion _originalLocalRotation;
        private Vector3 _originalLocalScale;

        private void Awake()
        {
            _originalParent = transform.parent;
            _originalLocalPosition = transform.localPosition;
            _originalLocalRotation = transform.localRotation;
            _originalLocalScale = transform.localScale;
            groundPosition = transform.position;

            _renderer = GetComponent<Renderer>();

            if (_renderer != null)
                _baseColor = _renderer.material.color;
        }

        public void UpdatePlacement()
        {
            if (isPlacedOnScale && rightPanSlot != null)
            {
                transform.SetParent(rightPanSlot, false);
                transform.localPosition = Vector3.zero;
                transform.localRotation = Quaternion.identity;
                transform.localScale = _originalLocalScale;
            }
            else
            {
                transform.SetParent(_originalParent, false);
                transform.localPosition = _originalLocalPosition;
                transform.localRotation = _originalLocalRotation;
                transform.localScale = _originalLocalScale;
            }
        }

        private void OnMouseEnter()
        {
            if (_renderer != null && (manager == null || !manager.isSolved))
                _renderer.material.color = _baseColor * 1.45f;
        }

        private void OnMouseExit()
        {
            if (_renderer != null)
                _renderer.material.color = _baseColor;
        }

        private void OnMouseDown()
        {
            if (manager != null)
                manager.ToggleWeight(this);
        }
    }
}
