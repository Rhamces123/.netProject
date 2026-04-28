using Microsoft.Maui.Storage;

namespace MauiAppproject.Models
{
    public class MediaItem
    {
        public string FilePath { get; set; } = string.Empty;
        public string FileName { get; set; } = string.Empty;
        public string MediaTypeIcon { get; set; } = "📄";
        public string FileSize { get; set; } = string.Empty;
        public bool IsImage { get; set; }
        public bool IsVideo { get; set; }

        public MediaItem(string filePath)
        {
            FilePath = filePath;
            FileName = System.IO.Path.GetFileName(filePath);
            
            // Determine media type and icon
            var extension = System.IO.Path.GetExtension(filePath).ToLowerInvariant();
            IsImage = extension == ".jpg" || extension == ".jpeg" || extension == ".png" || extension == ".gif" || extension == ".bmp";
            IsVideo = extension == ".mp4" || extension == ".mov" || extension == ".avi" || extension == ".3gp" || extension == ".mkv";
            
            if (IsImage)
                MediaTypeIcon = "🖼️";
            else if (IsVideo)
                MediaTypeIcon = "🎥";
            else
                MediaTypeIcon = "📄";
            
            // Get file size (simplified - in real app you'd read actual file size)
            FileSize = GetFileSizeString(filePath);
        }

        private string GetFileSizeString(string filePath)
        {
            try
            {
                if (System.IO.File.Exists(filePath))
                {
                    var fileInfo = new System.IO.FileInfo(filePath);
                    long bytes = fileInfo.Length;
                    
                    if (bytes < 1024)
                        return $"{bytes} B";
                    else if (bytes < 1024 * 1024)
                        return $"{bytes / 1024} KB";
                    else
                        return $"{bytes / (1024 * 1024)} MB";
                }
            }
            catch
            {
                // Ignore errors
            }
            
            return "Unknown size";
        }
    }
}
