using System.Reflection;

namespace WebAPi.ClearingEntity;

public static class ClearEntityExtension
{
	/// <summary>
	/// Clear entity with `updated_at` property
	/// </summary>
	/// <param name="entity"><see cref="TEntity"/></param>
	/// <param name="algorithm">Algorithm</param>
	/// <typeparam name="TEntity"><see cref="TEntity"/></typeparam>
	/// <returns>true - the entity was cleared</returns>
	public static bool ClearDbEntity<TEntity>(this TEntity entity, string algorithm)
		where TEntity : IDbEntity
	{
		if (!entity.ClearEntityObject(algorithm, typeof(TEntity)))
		{
			return false;
		}

		entity.UpdatedAt = DateTime.UtcNow;

		return true;
	}

	/// <summary>
	/// Clear entity object
	/// </summary>
	/// <param name="obj"><see cref="IEntityObject"/></param>
	/// <param name="algorithm">clearing code</param>
	/// <param name="entityType">A Type from where get public properties, set null if value the same as obj</param>
	/// <returns>true - object was anonymized</returns>
	public static bool ClearEntityObject(this IEntityObject obj, string algorithm, Type entityType = null)
	{
		entityType ??= obj.GetType();
		var props = entityType.GetProperties();

		var updated = false;
		foreach (var prop in props)
		{
			var attr = prop.GetCustomAttribute<ClearAlgorithmAttribute>(true);
			if (attr == null)
			{
				continue;
			}

			if (!string.IsNullOrEmpty(algorithm) && !attr.Algorithms.Contains(algorithm))
			{
				continue;
			}

			var value = prop.GetValue(obj);
			if (value == null || (value is string s && string.IsNullOrEmpty(s)))
			{
				continue;
			}

			var newValue = attr.FieldValue;
			if (newValue == null)
			{
				if (attr.ValueAction == null)
				{
					throw new MissingMethodException(
						$"Cannot find ValueAction delegate for {entityType.FullName}.{prop.Name}, algorithm {algorithm}");
				}

				newValue = attr.ValueAction(value);
			}

			prop.SetValue(obj, newValue);
			updated = true;
		}

		return updated;
	}
}