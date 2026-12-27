using UnityEngine;

namespace PainterJourney.Core
{
    /// <summary>
    /// The picture of a character. It sits on the child Art, next to the SpriteRenderer, so the
    /// picture can turn, bob, shake, flash and blink while the collider on the parent stays still.
    /// The character's own script tells it what happens and passes the numbers from its config.
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public class CharacterArt : MonoBehaviour
    {
        [Tooltip("Draws the whole shape in one color during a flash. It reacts to light like the normal material.")]
        [SerializeField] private Material flashMaterial;

        private SpriteRenderer picture;
        private Material normalMaterial;
        private Color normalColor;
        private Vector3 home;
        private float unitsPerPixel;
        private float walkTime;
        private float shakeTime;
        private Color flashColor;
        private float flashLength;
        private float flashTime;
        private float blinkTime;

        private void Awake()
        {
            picture = GetComponent<SpriteRenderer>();
            normalMaterial = picture.sharedMaterial;
            normalColor = picture.color;
            home = transform.localPosition;
            unitsPerPixel = 1f / picture.sprite.pixelsPerUnit;
        }

        private void Update()
        {
            if (flashTime >= flashLength)
            {
                return;
            }

            flashTime += Time.deltaTime;
            ShowFlash();
        }

        /// <summary>1 = right, as the picture is drawn, and -1 = left. Children such as glowing eyes turn with it.</summary>
        public void SetFacing(int direction)
        {
            Vector3 scale = transform.localScale;
            scale.x = direction;
            transform.localScale = scale;
        }

        /// <summary>Call it every frame. While walking, the picture goes up by whole pixels and back down.</summary>
        public void Walk(bool isWalking, int pixels, float bobsPerSecond)
        {
            walkTime = isWalking ? walkTime + Time.deltaTime : 0f;
            float height = Mathf.Abs(Mathf.Sin(Mathf.PI * bobsPerSecond * walkTime));
            Move(0, Mathf.RoundToInt(pixels * height));
        }

        /// <summary>Call it every frame. While shaking, the picture jumps from side to side.</summary>
        public void Shake(bool isShaking, int pixels, float shakesPerSecond)
        {
            shakeTime = isShaking ? shakeTime + Time.deltaTime : 0f;
            int side = Mathf.Repeat(shakeTime * shakesPerSecond, 1f) < 0.5f ? -1 : 1;
            Move(isShaking ? side * pixels : 0, 0);
        }

        /// <summary>
        /// The whole shape gets one color for some seconds. A new flash replaces the old one.
        /// With a blinkTime it switches between the color and the normal picture that often.
        /// </summary>
        public void Flash(Color color, float seconds, float secondsPerBlink = 0f)
        {
            flashColor = color;
            flashLength = seconds;
            flashTime = 0f;
            blinkTime = secondsPerBlink;
            ShowFlash();
        }

        /// <summary>Shows another picture in the normal place and ends the flash.</summary>
        public void ShowStill(Sprite sprite)
        {
            flashTime = flashLength;
            ShowFlash();
            Move(0, 0);
            picture.sprite = sprite;
        }

        private void ShowFlash()
        {
            bool isOn = flashTime < flashLength && (blinkTime <= 0f || Mathf.FloorToInt(flashTime / blinkTime) % 2 == 0);
            picture.sharedMaterial = isOn ? flashMaterial : normalMaterial;
            picture.color = isOn ? flashColor : normalColor;
        }

        private void Move(int pixelsRight, int pixelsUp)
        {
            transform.localPosition = home + new Vector3(pixelsRight, pixelsUp, 0f) * unitsPerPixel;
        }
    }
}
