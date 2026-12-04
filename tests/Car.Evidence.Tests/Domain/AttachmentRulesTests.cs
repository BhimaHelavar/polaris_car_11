using Car.Domain.Common;
using Car.Evidence.Domain;

namespace Car.Evidence.Tests.Domain;

public class AttachmentRulesTests
{
    private static readonly byte[] Pdf = [0x25, 0x50, 0x44, 0x46, 0x2D, 0x31];
    private static readonly string Backslash = ((char)92).ToString();

    [Theory]
    [InlineData("report.pdf")]
    [InlineData("photo.PNG")]
    [InlineData("scan.jpeg")]
    public void Allowed_types_are_accepted(string name)
    {
        var content = name.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase) ? Pdf
            : name.EndsWith(".png", StringComparison.OrdinalIgnoreCase) ? new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D }
            : [0xFF, 0xD8, 0xFF, 0xE0];

        var result = AttachmentRules.Validate(name, content);

        Assert.True(result.IsSuccess, result.Error?.Message);
    }

    [Theory]
    [InlineData("malware.exe")]
    [InlineData("script.js")]
    [InlineData("page.html")]
    [InlineData("noextension")]
    [InlineData(".pdf")]
    public void A_disallowed_type_is_refused(string name)
    {
        var result = AttachmentRules.Validate(name, Pdf);

        Assert.True(result.IsFailure);
        Assert.Equal(ErrorType.Validation, result.Error!.Type);
    }

    [Fact]
    public void A_file_over_5_MB_is_refused_and_exactly_5_MB_is_accepted()
    {
        var atLimit = new byte[AttachmentRules.MaxBytes];
        Pdf.CopyTo(atLimit, 0);
        var overLimit = new byte[AttachmentRules.MaxBytes + 1];
        Pdf.CopyTo(overLimit, 0);

        Assert.True(AttachmentRules.Validate("a.pdf", atLimit).IsSuccess);
        Assert.Equal("evidence.too_large", AttachmentRules.Validate("a.pdf", overLimit).Error!.Code);
    }

    [Fact]
    public void An_empty_file_is_refused()
    {
        Assert.Equal("evidence.empty", AttachmentRules.Validate("a.pdf", []).Error!.Code);
    }

    [Theory]
    [InlineData("../x.pdf")]
    [InlineData("../../etc/passwd.txt")]
    [InlineData("folder/x.pdf")]
    [InlineData("C:x.pdf")]
    [InlineData("..")]
    public void A_path_trick_in_the_name_is_refused(string name)
    {
        var result = AttachmentRules.Validate(name, Pdf);

        Assert.Equal("evidence.bad_name", result.Error!.Code);
    }

    [Fact]
    public void A_backslash_or_null_character_in_the_name_is_refused()
    {
        Assert.Equal("evidence.bad_name", AttachmentRules.Validate(".." + Backslash + "x.pdf", Pdf).Error!.Code);
        Assert.Equal("evidence.bad_name", AttachmentRules.Validate("dir" + Backslash + "x.pdf", Pdf).Error!.Code);
        Assert.Equal("evidence.bad_name", AttachmentRules.Validate("x.pdf" + (char)0 + ".txt", Pdf).Error!.Code);
    }

    [Fact]
    public void A_file_whose_content_does_not_match_its_extension_is_refused()
    {
        var notAPng = new byte[] { 0x4D, 0x5A, 0x90, 0x00 }; // "MZ", a Windows program

        Assert.Equal("evidence.content_mismatch", AttachmentRules.Validate("holiday.png", notAPng).Error!.Code);
    }

    [Fact]
    public void A_text_file_with_binary_content_is_refused()
    {
        Assert.Equal("evidence.content_mismatch", AttachmentRules.Validate("notes.txt", [0x41, 0x00, 0x42]).Error!.Code);
        Assert.True(AttachmentRules.Validate("notes.txt", "plain text"u8).IsSuccess);
    }

    [Theory]
    [InlineData(CarStatus.Closed, true)]
    [InlineData(CarStatus.Cancelled, true)]
    [InlineData(CarStatus.Draft, false)]
    [InlineData(CarStatus.Open, false)]
    [InlineData(CarStatus.Containment, false)]
    [InlineData(CarStatus.RootCauseAnalysis, false)]
    [InlineData(CarStatus.CorrectiveAction, false)]
    [InlineData(CarStatus.Verification, false)]
    public void Evidence_is_locked_only_for_closed_and_cancelled_cars(CarStatus status, bool locked)
    {
        Assert.Equal(locked, AttachmentRules.IsLocked(status));
    }
}
