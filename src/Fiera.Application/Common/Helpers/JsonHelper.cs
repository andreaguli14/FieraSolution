using System.Text.Json;

namespace Fiera.Application.Common.Helpers
{
  public static class JsonHelper
  {
    public static List<string> ParseTags(string? tagsJson)
    {
      if (string.IsNullOrEmpty(tagsJson)) return new List<string>();
      try
      {
        return System.Text.Json.JsonSerializer.Deserialize<List<string>>(tagsJson) ?? new List<string>();
      }
      catch
      {
        return new List<string>();
      }
    }

    public static string? SerializeTags(List<string>? tags)
    {
      if (tags == null || !tags.Any()) return null;
      return System.Text.Json.JsonSerializer.Serialize(tags);
    }
  }
}