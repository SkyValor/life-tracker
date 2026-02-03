namespace LifeTracker.Models;

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IO;
using Microsoft.UI.Xaml.Media.Imaging;
using Utils;

public class Link
{
    public int ID { get; set; }
    public string Url { get; set; } = string.Empty;
    public string Title { get; set; } =  string.Empty;
    [MaxLength(300)] public string Description { get; set; } = string.Empty;
    public string ThumbnailName { get; set; } = string.Empty;
    public IEnumerable<int> TagIDs { get; set; } = [];
    public DateOnly CreatedAt { get; set; } = DateOnly.FromDateTime(DateTime.Now);

    public BitmapImage ImageSource => string.IsNullOrEmpty(ThumbnailName) 
            ? new BitmapImage(new Uri(Constants.DEFAULT_THUMBNAIL_IMAGE_PATH))
            : new BitmapImage(new Uri(Path.Combine(App.Current.ThumbnailDirectory, ThumbnailName)));
}
