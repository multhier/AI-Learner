using WebKoy.Model.Rules;

namespace WebKoy.Tests;

public class TagRulesTests
{
    [Fact]
    public void Parse_normalizes_dedupes_and_limits()
    {
        var tags = TagRules.Parse("Sanat, #kedi kedi, x, oyun, müzik, retro, fazla, <script>");
        Assert.Equal(new[] { "sanat", "kedi", "oyun", "müzik", "retro" }, tags);
    }
}
