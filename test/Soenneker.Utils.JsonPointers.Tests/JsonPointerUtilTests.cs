using Soenneker.Tests.Unit;

namespace Soenneker.Utils.JsonPointers.Tests;

public sealed class JsonPointerUtilTests : UnitTest
{
    [Test]
    public async System.Threading.Tasks.Task Escapes_each_token_once()
    {
        await Assert.That(JsonPointerUtil.Append("/root/", "a~/b")).IsEqualTo("/root/a~0~1b");
        await Assert.That(JsonPointerUtil.Decode("~01~2")).IsEqualTo("~1~2");
        string token = new string('~', 512) + "/name";
        await Assert.That(JsonPointerUtil.Decode(JsonPointerUtil.Encode(token))).IsEqualTo(token);
    }
}
