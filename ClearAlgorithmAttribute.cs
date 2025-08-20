using System.Reflection;

namespace WebAPi.ClearingEntity;

/// <summary>
/// Mark a property which need to clear when call <see cref="ClearEntityExtension.ClearEntityObject"/>
/// </summary>
[AttributeUsage(AttributeTargets.Property)]
public sealed class ClearAlgorithmAttribute : Attribute
{
	/// <summary>
	/// Gets a new field value
	/// </summary>
	public object FieldValue { get; }

	/// <summary>
	/// Gets an action to change field value
	/// </summary>
	public ClearingValueSetter ValueAction { get; }

	/// <summary>
	/// Gets a list of the algorithms
	/// </summary>
	public string[] Algorithms { get; }

	/// <summary>
	/// Initializes a new instance of the <see cref="ClearAlgorithmAttribute"/> class.
	/// </summary>
	/// <param name="newValue">new field value as cleared</param>
	/// <param name="clearingCodes">Algorithm clearing codes</param>
	public ClearAlgorithmAttribute(object newValue, params string[] clearingCodes)
	{
		Algorithms = clearingCodes;
		FieldValue = newValue;
		ValueAction = null;
	}

	/// <summary>
	/// Initializes a new instance of the <see cref="ClearAlgorithmAttribute"/> class.
	/// </summary>
	/// <param name="target">A Type of the static class where has static action</param>
	/// <param name="actionName">A static function name from <see cref="target"/>
	/// Method declaration must be the same as <see cref="ClearingValueSetter"/></param>
	/// <param name="algorithms">List of the algorithms</param>
	public ClearAlgorithmAttribute(Type target, string actionName, params string[] algorithms)
	{
		if (target == null)
		{
			throw new ArgumentException("Target type for clearing field attribute is null", nameof(target));
		}

		if (string.IsNullOrWhiteSpace(actionName))
		{
			throw new ArgumentException("Target method name for clearing field attribute is null", nameof(actionName));
		}

		var method = target.GetMethod(actionName, BindingFlags.Static | BindingFlags.Public);
		if (method == null)
		{
			throw new MissingMethodException(
				$"Cannot find method (search only: public static object {actionName}(object)) in {target.FullName} class");
		}

		var action = Delegate.CreateDelegate(typeof(ClearingValueSetter), method);
		ValueAction = (ClearingValueSetter) action;
		Algorithms = algorithms;
		FieldValue = null;
	}
}