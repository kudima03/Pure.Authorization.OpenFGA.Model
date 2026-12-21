using Pure.Authorization.OpenFGA.Model.Abstractions.SubjectForm;
using Pure.Authorization.OpenFGA.Model.SubjectForm;
using Pure.Primitives.Abstractions.String;
using Pure.Primitives.Random.String;

namespace Pure.Authorization.OpenFGA.Model.Tests.SubjectForm;

public sealed record WildcardFormTests
{
    [Fact]
    public void InitializeType()
    {
        IString type = new RandomString();

        IWildcardForm form = new WildcardForm(type);

        Assert.Same(type, form.Type);
    }

    [Fact]
    public void ThrowsExceptionOnEquals()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new WildcardForm(new RandomString()).Equals(
                new WildcardForm(new RandomString())
            )
        );
    }

    [Fact]
    public void ThrowsExceptionOnEqualsWithAnotherType()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new WildcardForm(new RandomString()).Equals(new object())
        );
    }

    [Fact]
    public void ThrowsExceptionOnGetHashCode()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new WildcardForm(new RandomString()).GetHashCode()
        );
    }

    [Fact]
    public void ThrowsExceptionOnToString()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new WildcardForm(new RandomString()).ToString()
        );
    }
}
