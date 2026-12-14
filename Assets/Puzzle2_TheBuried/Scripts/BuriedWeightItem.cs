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

        private void Awake()
        {
            groundPosition = transform.position;
            _renderer = GetComponent<Renderer>();
            if (_renderer != null && _renderer.material != null)
            {
                _baseColor = _renderer.material.color;
            }
        }

        public void UpdatePlacement()
        {
            if (isPlacedOnScale && rightPanSlot != null)
            {
                transform.SetParent(rightPanSlot);
                transform.localPosition = Vector3.zero;
            }
            else
            {
                transform.SetParent(null);
                transform.position = groundPosition;
            }
        }

        private void OnMouseEnter()
        {
            if (_renderer != null && _renderer.material != null && (manager == null || !manager.isSolved))
            {
                _renderer.material.color = _baseColor * 1.45f;
            }
        }

        private void OnMouseExit()
        {
            if (_renderer != null && _renderer.material != null)
            {
                _renderer.material.color = _baseColor;
            }
        }

        private void OnMouseDown()
        {
            if (manager != null)
            {
                manager.ToggleWeight(this);
            }
        }
    }
}
