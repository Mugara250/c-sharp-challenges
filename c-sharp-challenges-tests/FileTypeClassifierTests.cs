using c_sharp_challenges._27_11_2026;

namespace c_sharp_challenges_tests;

public class FileTypeClassifierTests
{
    [Theory]
    [InlineData("holiday.jpg")]
    [InlineData("report.pdf")]
    [InlineData("recording.wav")]
    [InlineData("PHOTO.PNG")]
    [InlineData("archive.zip")]
    [InlineData("README")]
    public void Return_The_File_Type_For_Valid_File_Names(string fileName)
    {
        if (fileName.Equals("holiday.jpg"))
        {
            Assert.Equal(FileCategory.Image, FileTypeClassifier.GetCategory(fileName));
        }
        if (fileName.Equals("report.pdf"))
        {
            Assert.Equal(FileCategory.Document, FileTypeClassifier.GetCategory(fileName));
        }
        if (fileName.Equals("recording.wav"))
        {
            Assert.Equal(FileCategory.Audio, FileTypeClassifier.GetCategory(fileName));
        }

        if (fileName.Equals("PHOTO.PNG"))
        {
            Assert.Equal(FileCategory.Image, FileTypeClassifier.GetCategory(fileName));
        }

        if (fileName.Equals("archive.zip"))
        {
            Assert.Equal(FileCategory.Other, FileTypeClassifier.GetCategory(fileName));
        }

        if (fileName.Equals("README"))
        {
            Assert.Equal(FileCategory.Other, FileTypeClassifier.GetCategory(fileName));
        }
    }
    
    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public void Invalid_File_Names_Are_Rejected(string? fileName)
    {
        Assert.Throws<ArgumentException>(() => FileTypeClassifier.GetCategory(fileName));
    }
}