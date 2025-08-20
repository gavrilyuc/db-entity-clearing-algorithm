#nullable disable
using System.Text.Json;

namespace WebAPi.ClearingEntity;

public static class ClearingAlgorithm
{
	private const string None = "none";

	public static object Clear(object value)
	{
		switch (value)
		{
			case DateTime date:
				return new DateTime(2000, 1, 1, 0, 0, 0, date.Kind);

			case JsonDocument: return JsonDocument.Parse("{}");

			case Guid: return Guid.Empty;

			case string stringValue:
			{
				if (string.IsNullOrEmpty(stringValue))
				{
					return string.Empty;
				}

				if (Guid.TryParse(stringValue, out _))
				{
					return Guid.Empty.ToString();
				}

				if (DateTime.TryParse(stringValue, out var dateTime))
				{
					return new DateTime(2000, 1, 1, 0, 0, 0, dateTime.Kind);
				}

				return None;
			}

			default: return null;
		}
	}
}