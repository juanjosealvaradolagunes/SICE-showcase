using Sice.Domain.ValueObjects;
using Xunit;

namespace Sice.Domain.Tests;

public sealed class NameNormalizerTests
{
    [Fact] // TEST-NORM-001
    public void Removes_accents_and_uppercases()
        => Assert.Equal("DISENO AGIL", NameNormalizer.ToSearchText("Diseño", "Ágil"));

    [Fact]
    public void Collapses_whitespace_and_skips_blanks()
        => Assert.Equal("TALLER AZUL", NameNormalizer.ToSearchText("  Taller  ", null, "Azul"));
}
