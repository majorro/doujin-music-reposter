using DoujinMusicReposter.Telegram.Utils;
using FluentAssertions;

namespace Tests.DoujinMusicReposter.Telegram;

public class TextHelperTests
{
    [Theory]
    [InlineData(".mp3", 244)]
    [InlineData(".音", 244)]
    [InlineData("", 248)]
    public void EnsureFilenameValidity_ShouldUseFullByteBudget(string extension, int expectedStemLength)
    {
        var fileName = $"{new string('a', 260)}{extension}";

        var result = TextHelper.EnsureFilenameValidity(fileName);

        result.Should().Be($"{new string('a', expectedStemLength)}{extension}");
    }

    [Theory]
    [InlineData(241, "初", "初")]
    [InlineData(242, "初", "")]
    [InlineData(240, "🎵", "🎵")]
    [InlineData(241, "🎵", "")]
    public void EnsureFilenameValidity_ShouldKeepWholeUnicodeScalars(int prefixLength, string lastCharacter, string expectedLastCharacter)
    {
        var prefix = new string('a', prefixLength);

        var result = TextHelper.EnsureFilenameValidity($"{prefix}{lastCharacter}.mp3");

        result.Should().Be($"{prefix}{expectedLastCharacter}.mp3");
    }

    [Theory]
    [InlineData("01. 初音ミク 🎵.mp3", "01. 初音ミク 🎵.mp3")]
    [InlineData("  Disc/01\\Track:Title?.mp3...  ", "Disc_01_Track_Title_.mp3")]
    public void EnsureFilenameValidity_ShouldNormalizeFilename(string before, string expected)
    {
        var result = TextHelper.EnsureFilenameValidity(before);

        result.Should().Be(expected);
    }

    [Theory]
    [InlineData("[#alias|boosty.to/dmadmin|https://boosty.to/dmadmin]", "boosty.to/dmadmin")]
    [InlineData("[id1989564|@id1989564]", "https://vk.ru/id1989564")]
    [InlineData("[id362953542|@shometsusha]", "https://vk.ru/id362953542")]
    public void ParseVkLinks_ShouldParseCorrectly(string before, string expected)
    {
        var result = TextHelper.ParseVkMarkdownLinks(before);

        result.Should().Be(expected);
    }
}