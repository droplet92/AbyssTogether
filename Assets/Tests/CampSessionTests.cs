using AbyssTogether.Rules;
using NUnit.Framework;

public class CampSessionTests
{
    [Test]
    public void Rest_HealsTheLivingUpToTheirMaximum()
    {
        var camp = new CampSession(new[] { 20, 0, 28, -3 }, new[] { 30, 30, 30, 30 }, new string[0]);

        camp.Rest();

        Assert.AreEqual(new[] { 26, 0, 30, -3 }, camp.Health);
    }

    [Test]
    public void ReplaceWithCopy_PutsACopyWhereTheRemovedCardWas()
    {
        var camp = new CampSession(new int[0], new int[0], new[] { "Attack", "Shield", "Heal" });

        camp.ReplaceWithCopy(removeIndex: 0, copyIndex: 2);

        Assert.AreEqual(new[] { "Heal", "Shield", "Heal" }, camp.Deck);
    }

    [Test]
    public void ReplaceWithCopy_KeepsTheDeckWhenBothIndexesMatch()
    {
        var camp = new CampSession(new int[0], new int[0], new[] { "Attack", "Shield", "Heal" });

        camp.ReplaceWithCopy(removeIndex: 1, copyIndex: 1);

        Assert.AreEqual(new[] { "Attack", "Shield", "Heal" }, camp.Deck);
    }
}
