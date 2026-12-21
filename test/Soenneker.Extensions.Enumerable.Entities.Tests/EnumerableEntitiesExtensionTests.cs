using System.Collections.Generic;
using Soenneker.Tests.Unit;

namespace Soenneker.Extensions.Enumerable.Entities.Tests;

public sealed class EnumerableEntitiesExtensionTests : UnitTest
{
    [Test]
    public async System.Threading.Tasks.Task SetProjectionAndLookupPreserveIds()
    {
        var items = new HashSet<Soenneker.Entities.Entity.Entity> { new() { Id = "p:one" }, new() { Id = "p:two" } };
        await Assert.That(items.ContainsId("p:two")).IsTrue();
        await Assert.That(items.ContainsId("P:two")).IsFalse();
        await Assert.That(string.Join(",", items.ToIds())).IsEqualTo("p:one,p:two");
    }

    [Test]
    public void Queue_and_stack_preserve_enumeration_order()
    {
        var items = new[] { new Soenneker.Entities.Entity.Entity { Id = "a" }, new Soenneker.Entities.Entity.Entity { Id = "b" } };
        var queue = new Queue<Soenneker.Entities.Entity.Entity>(items);
        var stack = new Stack<Soenneker.Entities.Entity.Entity>(items);
        if (queue.ToIds()[0] != "a" || stack.ToIds()[0] != "b" || !queue.ContainsId("b") || !stack.ContainsId("a") || stack.ContainsId("B"))
            throw new System.InvalidOperationException("Unexpected order or ID comparison.");
    }
}
