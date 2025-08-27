using Xunit;
using PasswordStrength; // this matches your library’s namespace

namespace TestProject1
{
    public class PasswordCheckTests
    {
        [Fact]
        public void EmptyPassword_ReturnsIneligible()
        {
            Assert.Equal("INELIGABLE", PasswordCheck.CheckStrength(""));
        }

        [Fact]
        public void OnlyUppercase_ReturnsWeak()
        {
            Assert.Equal("WEAK", PasswordCheck.CheckStrength("ABC"));
        }

        [Fact]
        public void OnlyLowercase_ReturnsWeak()
        {
            Assert.Equal("WEAK", PasswordCheck.CheckStrength("abc"));
        }

        [Fact]
        public void OnlyNumbers_ReturnsWeak()
        {
            Assert.Equal("WEAK", PasswordCheck.CheckStrength("123"));
        }

        [Fact]
        public void OnlySymbols_ReturnsWeak()
        {
            Assert.Equal("WEAK", PasswordCheck.CheckStrength("@#$"));
        }

        [Fact]
        public void UpperAndLower_ReturnsMedium()
        {
            Assert.Equal("MEDIUM", PasswordCheck.CheckStrength("Abc"));
        }

        [Fact]
        public void LowerAndDigit_ReturnsMedium()
        {
            Assert.Equal("MEDIUM", PasswordCheck.CheckStrength("a1"));
        }

        [Fact]
        public void LowerDigitSymbol_ReturnsMedium()
        {
            Assert.Equal("MEDIUM", PasswordCheck.CheckStrength("a1!"));
        }

        [Fact]
        public void AllCriteriaMet_ReturnsStrong()
        {
            Assert.Equal("STRONG", PasswordCheck.CheckStrength("Aa1!"));
        }
    }
}
