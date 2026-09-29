using UnityEngine;

namespace FrontierRail.Runtime.Art
{
    internal sealed class FrontierValleySpinner : MonoBehaviour
    {
        public Vector3 Axis = Vector3.forward;
        public float DegreesPerSecond = 30f;

        private void Update()
        {
            transform.Rotate(Axis, DegreesPerSecond * Time.unscaledDeltaTime, Space.Self);
        }
    }

    internal sealed class FrontierValleyBob : MonoBehaviour
    {
        public float Amplitude = 0.08f;
        public float Speed = 1.2f;

        private Vector3 _localOrigin;
        private float _phase;

        private void Awake()
        {
            _localOrigin = transform.localPosition;
            _phase = transform.position.x * 0.73f + transform.position.z * 0.41f;
        }

        private void Update()
        {
            var y = Mathf.Sin(Time.unscaledTime * Speed + _phase) * Amplitude;
            transform.localPosition = _localOrigin + new Vector3(0f, y, 0f);
        }
    }
}
