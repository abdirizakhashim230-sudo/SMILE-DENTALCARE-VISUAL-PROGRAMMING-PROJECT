using SMILE;

namespace SMILE.Tests
{
    public class DiagnosticTests
    {
        private static DiagnosticEntree Aucun() => new DiagnosticEntree(
            Douleur: 0, Type: 0, Duree: 0, Visite: 0,
            Saigne: false, Gencives: false, Haleine: false, Gout: false, Fievre: false,
            Gonflement: false, Trou: false, Sensible: false, Mordre: false);

        [Fact]
        public void NoSymptoms_AllConditionsAreLow()
        {
            var r = Diagnostic.Calculer(Aucun());
            Assert.Equal(4, r.Count);
            Assert.All(r, x => Assert.Equal(0, x.Pct));
        }

        [Fact]
        public void Results_AreSortedFromMostToLeastLikely()
        {
            var r = Diagnostic.Calculer(Aucun() with { Trou = true, Saigne = true, Douleur = 5 });
            Assert.Equal(r.OrderByDescending(x => x.Pct).Select(x => x.Genre), r.Select(x => x.Genre));
        }

        [Fact]
        public void Percentages_NeverExceed100Total()
        {
            var tout = new DiagnosticEntree(10, 3, 3, 2, true, true, true, true, true, true, true, true, true);
            var r = Diagnostic.Calculer(tout);
            Assert.InRange(r.Sum(x => x.Pct), 0, 100);
            Assert.All(r, x => Assert.InRange(x.Pct, 0, 100));
        }

        [Fact]
        public void VisibleHole_PointsToCavity()
        {
            var r = Diagnostic.Calculer(Aucun() with { Trou = true });
            Assert.Equal(TypeMaladie.Carie, r[0].Genre);
        }

        [Fact]
        public void BleedingGums_PointToGingivitis()
        {
            var r = Diagnostic.Calculer(Aucun() with { Saigne = true, Gencives = true });
            Assert.Equal(TypeMaladie.Gingivite, r[0].Genre);
        }

        [Fact]
        public void FeverSwellingAndBadTaste_PointToAbscess()
        {
            var r = Diagnostic.Calculer(Aucun() with { Fievre = true, Gonflement = true, Gout = true });
            Assert.Equal(TypeMaladie.Abces, r[0].Genre);
        }

        [Fact]
        public void HotColdSensitivity_PointsToSensitivity()
        {
            var r = Diagnostic.Calculer(Aucun() with { Sensible = true });
            Assert.Equal(TypeMaladie.Sensibilite, r[0].Genre);
        }
    }
}
