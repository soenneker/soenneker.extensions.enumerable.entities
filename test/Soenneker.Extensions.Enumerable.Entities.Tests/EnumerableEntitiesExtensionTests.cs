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
}
