using SmartAss.Collections;

namespace Collections.ItemCounter_specs;

public class Zeros
{
    [Test]
    public void Are_skipped()
    {
        var counter = ItemCounter.New("a", "a", "b", "c", "c", "c");
        counter["b"]--;

        counter.Should().BeEquivalentTo(
        [
            ItemCount.Create("a", 2),
            ItemCount.Create("c", 3),
        ]);
    }
}
