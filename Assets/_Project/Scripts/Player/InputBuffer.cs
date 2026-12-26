namespace VaultSignal
{
    /// <summary>
    /// Bir tuş basışını kısa süre hatırlar.
    /// MonoBehaviour değildir: sahneye konmaz, kullanan sınıf "new" ile oluşturur.
    /// </summary>
    public class InputBuffer
    {
        private readonly float window; // Basışın geçerli kaldığı süre (sn)
        private float pressTime;
        private bool hasPress;

        public InputBuffer(float window) => this.window = window;

        public void Press(float now)
        {
            pressTime = now;
            hasPress = true;
        }

        /// <summary>
        /// Süresi geçmemiş bir basış varsa true döner ve onu siler.
        /// Silmek şart: yoksa tek basış birden fazla dash üretirdi.
        /// </summary>
        public bool TryConsume(float now)
        {
            bool isValid = hasPress && now - pressTime <= window;
            hasPress = false;
            return isValid;
        }
    }
}
