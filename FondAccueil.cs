using System.Drawing;
using System.Reflection;

namespace SMILE
{
    // Image de fond de l'accueil, integree a l'assembly (Assets/background.jpg)
    internal static class FondAccueil
    {
        public static Image? Charger()
        {
            using (Stream? flux = Assembly.GetExecutingAssembly().GetManifestResourceStream("background.jpg"))
            {
                if (flux == null) return null;
                using (Image tmp = Image.FromStream(flux))
                {
                    return new Bitmap(tmp);
                }
            }
        }
    }
}
