namespace LifeTracker.Utils;

public static class Constants
{
    // public const string ConnectionString = "Data Source=tracker.sqlite Version=3.38.0";

    public const int MaxTagNameLength = 36;
    public const int MaxDescriptionLength = 300;
    
    public const string DEFAULT_THUMBNAIL_IMAGE_PATH = "ms-appx:///Assets/picture_9068962.png";
    
    public const string ErrorNameEmpty = "Name cannot be empty";
    public const string ErrorNameTooLong = "Name cannot be more than 36 characters.";
    public const string ErrorNameAlreadyExists = "Name already exists.";
}
