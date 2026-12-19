namespace SMILE
{
    // Reponses du formulaire de diagnostic
    internal record DiagnosticEntree(
        int Douleur, int Type, int Duree, int Visite,
        bool Saigne, bool Gencives, bool Haleine, bool Gout, bool Fievre,
        bool Gonflement, bool Trou, bool Sensible, bool Mordre);

    // Calcul des probabilites (sans interface, donc testable)
    internal static class Diagnostic
    {
        public static List<(TypeMaladie Genre, string Nom, string Desc, int Pct)> Calculer(DiagnosticEntree e)
        {
            double carie = 0, gingivite = 0, abces = 0, sensibilite = 0;

            if (e.Trou) carie += 4;
            if (e.Type == 1) { carie += 2; sensibilite += 3; }
            if (e.Type == 2) { abces += 4; carie += 1; }
            if (e.Type == 3) { carie += 1; abces += 1; }
            if (e.Sensible) { sensibilite += 4; carie += 1; }
            if (e.Mordre) { carie += 1; abces += 1; }

            if (e.Saigne) gingivite += 4;
            if (e.Gencives) { gingivite += 3; abces += 1; }
            if (e.Haleine) { gingivite += 2; abces += 1; carie += 1; }

            if (e.Gout) { abces += 4; gingivite += 1; }
            if (e.Fievre) abces += 3;
            if (e.Gonflement) abces += 3;

            if (e.Douleur >= 7) abces += 2;
            else if (e.Douleur >= 4) carie += 1;
            else if (e.Douleur >= 1) sensibilite += 1;

            if (!e.Trou && e.Sensible) sensibilite += 1;

            if (e.Duree >= 2) { carie += 1; gingivite += 1; abces += 1; }
            if (e.Visite == 2) { carie += 1; gingivite += 1; }

            double baseAutre = 3;
            double total = carie + gingivite + abces + sensibilite + baseAutre;

            var liste = new List<(TypeMaladie Genre, string Nom, string Desc, int Pct)>
            {
                (TypeMaladie.Carie, "Cavity (tooth decay)",
                    "A hole forms in the enamel of the tooth.",
                    (int)Math.Round(carie / total * 100)),
                (TypeMaladie.Gingivite, "Gingivitis",
                    "Gum inflammation, often from plaque build-up.",
                    (int)Math.Round(gingivite / total * 100)),
                (TypeMaladie.Abces, "Dental abscess",
                    "Infection with pus at the root or in the gum.",
                    (int)Math.Round(abces / total * 100)),
                (TypeMaladie.Sensibilite, "Tooth sensitivity",
                    "Exposed dentin reacts to hot, cold or sweet.",
                    (int)Math.Round(sensibilite / total * 100))
            };

            return liste.OrderByDescending(x => x.Pct).ToList();
        }
    }
}
