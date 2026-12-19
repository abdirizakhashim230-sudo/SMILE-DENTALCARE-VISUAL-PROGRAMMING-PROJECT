using SMILE;

namespace SMILE.Tests
{
    public class SecuriteTests
    {
        [Fact]
        public void Hash_VerifiesWithCorrectPassword()
        {
            string hash = Securite.Hacher("secret123");
            Assert.True(Securite.Verifier("secret123", hash));
        }

        [Fact]
        public void Hash_RejectsWrongPassword()
        {
            string hash = Securite.Hacher("secret123");
            Assert.False(Securite.Verifier("Secret123", hash));
        }

        [Fact]
        public void Hash_IsSalted()
        {
            Assert.NotEqual(Securite.Hacher("same"), Securite.Hacher("same"));
        }

        [Fact]
        public void MalformedStoredHash_IsRejected()
        {
            Assert.False(Securite.Verifier("x", "not-a-valid-hash"));
        }
    }
}
