using System.Collections.Generic;
using NUnit.Framework;
using RadialPrototype.Editor.Guards;

namespace RadialPrototype.Editor.Tests
{
    /// <summary>
    /// The areas reference each other one way, all reference Shared, and only App names the container. The
    /// menus and the components' Add Component paths sit under the product's own menu.
    /// </summary>
    public sealed partial class AssemblyGuard
    {
        [Test]
        public void AreasReferenceDownwardOnly()
        {
            List<string> found = AssemblyRules.Check();
            Assert.That(found, Is.Empty, "Assembly references:\n" + string.Join("\n", found));
        }

        [Test]
        public void MenusSitUnderTheProduct()
        {
            List<string> found = MenuRules.Check();
            Assert.That(found, Is.Empty, "Menus:\n" + string.Join("\n", found));
        }
    }
}
