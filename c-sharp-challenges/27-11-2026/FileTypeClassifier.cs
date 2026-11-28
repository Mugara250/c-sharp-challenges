namespace c_sharp_challenges._27_11_2026;

public enum FileCategory
{
    Image,
    Document,
    Audio,
    Other
}

public static class FileTypeClassifier
{
    public static FileCategory GetCategory(string? fileName)
    {
        if (string.IsNullOrEmpty(fileName) || string.IsNullOrWhiteSpace(fileName)) throw new ArgumentException();
        var extension = "";
        if (fileName.Contains('.'))
        {
            extension = fileName.Split('.')[1];
        }

        switch (extension.ToLowerInvariant())
        {
            case "jpg":
                return FileCategory.Image;
            case "jpeg":
                return FileCategory.Image;
            case "png":
                return FileCategory.Image;
            case "gif":
                return FileCategory.Image;
            case "pdf":
                return FileCategory.Document;
            case "docx":
                return FileCategory.Document;
            case "txt":
                return FileCategory.Document;
            case "mp3":
                return FileCategory.Audio;
            case "wav":
                return FileCategory.Audio;
            default:
                return FileCategory.Other;
        }

    }
}

/*1. Image extensions: `.jpg`, `.jpeg`, `.png`, `.gif`.
2. Document extensions: `.pdf`, `.docx`, `.txt`.
3. Audio extensions: `.mp3`, `.wav`.
4. Extension matching must be case-insensitive. For example, `PHOTO.PNG` must be recognized as an image.
5. Return `Other` for unsupported extensions or filenames without an extension. Throw `ArgumentException` for null, empty, or whitespace-only filenames.*/